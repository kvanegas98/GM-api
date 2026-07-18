# Prompt para Claude Code — GM-backend: Traslados entre empresas

## Contexto

Estoy agregando a esta API (**ASP.NET Core 2.1, EF Core 2.1, SQL Server, BD `db_a7ae5f_dbgema`**,
hosteada en SmarterASP.NET) una funcionalidad de traslados de inventario entre empresas:
**Gema Moda ↔ Zona Jeans**, en ambos sentidos.

**Arquitectura: conexión directa a ambas BDs desde este mismo API.**
No hay HTTP entre los dos sistemas. GM-backend tiene dos cadenas de conexión:
- `Conexion` → BD Gema (`db_a7ae5f_dbgema`) — existente
- `ConexionZona` → BD Zona Jeans (`db_a7ae5f_zonajeans`) — nueva

Ambas BDs están en el mismo hosting SmarterASP.NET; la conexión entre ellas es estable y
de baja latencia. GM-backend es el único responsable de la lógica de negocio de traslados;
Zona Jeans API solo expone endpoints de lectura de sus propias tablas de seguimiento.

Los traslados internos entre sucursales de Gema (tablas `Traslado` y `DetalleTraslado`)
ya existen y **NO se tocan bajo ninguna circunstancia**.

---

## Integración con el API existente

**PRIMERO explora el proyecto** antes de escribir una línea de código. Entiende:

- Estructura de tres proyectos: `Sistema.Entidades` (POCOs), `Sistema.Datos` (DbContext +
  mappings Fluent API), `Sistema.Web` (controllers + Startup)
- Cómo accede a datos: EF Core 2.1, `DbContextSistema` inyectado directo en controllers,
  sin capa de repositorios
- Cómo hace transacciones: `_context.Database.BeginTransaction()` manual
- Auth: JWT Bearer con roles (`Administrador`, `Almacenero`, `Vendedor`)
- Ruteo: controllers tradicionales con atributos `[Route("api/[controller]")]`
- DI y logging en `Startup.cs`

Ajústate exactamente a esas convenciones. No introduzcas patrones distintos.

### Dónde va cada cosa nueva

| Artefacto | Proyecto y carpeta |
|---|---|
| Entidades Gema nuevas | `Sistema.Entidades/Almacen/` |
| Entidades Zona (prefijo `Zona`) | `Sistema.Entidades/Zona/` |
| Mappings Gema nuevos | `Sistema.Datos/Mapping/Almacen/` |
| Mappings Zona nuevos | `Sistema.Datos/Mapping/Zona/` |
| DbContextZona | `Sistema.Datos/DbContextZona.cs` |
| DbContextSistema (solo agregar) | `Sistema.Datos/DbContextSistema.cs` |
| Controller nuevo | `Sistema.Web/Controllers/TrasladosEmpresaController.cs` |
| Worker | `Sistema.Web/Workers/RetryTrasladoWorkerService.cs` |

---

## Dos DbContexts

### DbContextSistema (existente — solo agregar, no modificar lo que ya hay)

Agregar en `OnModelCreating`:
```csharp
modelBuilder.ApplyConfiguration(new TrasladoEmpresaMap());
modelBuilder.ApplyConfiguration(new TrasladoEmpresaExcepcionMap());
modelBuilder.ApplyConfiguration(new TrasladoEmpresaLogMap());
```

Agregar DbSets:
```csharp
public DbSet<TrasladoEmpresa>           TrasladosEmpresa           { get; set; }
public DbSet<TrasladoEmpresaExcepcion>  TrasladoEmpresaExcepciones { get; set; }
public DbSet<TrasladoEmpresaLog>        TrasladoEmpresaLogs        { get; set; }
```

En la entidad `Articulo` existente agregar una sola propiedad:
```csharp
public int? zona_producto_id { get; set; }  // cachea el Id del Producto de Zona tras el primer match
```

### DbContextZona (nuevo — solo las tablas que GM-backend necesita tocar en Zona)

```csharp
// Sistema.Datos/DbContextZona.cs
public class DbContextZona : DbContext
{
    public DbContextZona(DbContextOptions<DbContextZona> options) : base(options) { }

    public DbSet<ZonaProducto>                Productos                  { get; set; }
    public DbSet<ZonaCategoria>               Categorias                 { get; set; }
    public DbSet<ZonaTrasladoEmpresa>         TrasladosEmpresa           { get; set; }
    public DbSet<ZonaTrasladoEmpresaExcepcion> TrasladoEmpresaExcepciones { get; set; }
    public DbSet<ZonaTrasladoEmpresaLog>      TrasladoEmpresaLogs        { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new ZonaProductoMap());
        modelBuilder.ApplyConfiguration(new ZonaCategoriaMap());
        modelBuilder.ApplyConfiguration(new ZonaTrasladoEmpresaMap());
        modelBuilder.ApplyConfiguration(new ZonaTrasladoEmpresaExcepcionMap());
        modelBuilder.ApplyConfiguration(new ZonaTrasladoEmpresaLogMap());
    }
}
```

Registrar en `Startup.cs` junto al DbContext existente:
```csharp
services.AddDbContext<DbContextZona>(options =>
    options.UseSqlServer(Configuration.GetConnectionString("ConexionZona")));
```

---

## Esquema de Gema (respétalo, no inventes columnas)

```
articulo(
  idarticulo     PK identity,
  idcategoria    INT NOT NULL FK→categoria,
  codigo         VARCHAR(50) NULL,
  nombre         VARCHAR(100) NOT NULL ÚNICO,   ← máx 100 chars
  precio_venta   DECIMAL(11,2) NOT NULL,
  descripcion    VARCHAR(256) NULL,             ← máx 256 chars
  condicion      BIT,
  precio_compra  DECIMAL(11,2) NOT NULL,
  zona_producto_id INT NULL                     ← COLUMNA NUEVA (ALTER TABLE)
)

categoria(idcategoria PK identity, nombre VARCHAR(50) NOT NULL ÚNICO)

sucursal(idSucursal PK identity, nombre VARCHAR(x), EsVenta BIT)

sucursalArticulo(
  Id          PK identity,
  IdSucursal  INT NOT NULL FK→sucursal,
  IdArticulo  INT NOT NULL FK→articulo,
  Stock       INT NOT NULL
)
← el stock de Gema vive aquí, separado por sucursal
```

---

## Esquema de Zona Jeans (respétalo, no inventes columnas)

### Tablas existentes que GM-backend toca

```
Productos(
  Id           PK identity,
  Nombre       NVARCHAR(400) NOT NULL ÚNICO,   ← máx 400 chars, índice único ya aplicado
  Descripcion  NVARCHAR(2000) NULL,
  Precio       DECIMAL(18,2) NOT NULL,
  CategoriaId  INT NOT NULL FK→Categorias,
  ImageUrl     NVARCHAR(4096) NULL,
  IsAvailable  BIT,
  CreatedAt    DATETIME2                        ← default fn_GetNicaraguaTime(); NO asignar desde código
  SKU          NVARCHAR único,
  Stock        INT NOT NULL DEFAULT 0           ← stock global, Zona no tiene sucursales
)

Categorias(Id PK identity, Nombre NVARCHAR(200) NOT NULL)
← Agregar índice único sobre Nombre antes de implementar el get-or-create
```

**Zona Jeans NO tiene sucursales.** `Productos.Stock` es un número único por producto;
no hay tabla de stock por sucursal.

### Entidades Zona en el proyecto (prefijo `Zona` para no chocar con entidades de Gema)

```csharp
// ZonaProducto → tabla Productos
public class ZonaProducto
{
    public int     Id          { get; set; }
    public string  Nombre      { get; set; }
    public string  Descripcion { get; set; }
    public decimal Precio      { get; set; }
    public int     CategoriaId { get; set; }
    public string  ImageUrl    { get; set; }
    public bool    IsAvailable { get; set; }
    // CreatedAt: ValueGeneratedOnAdd — NO asignar desde código
    public string  SKU         { get; set; }
    public int     Stock       { get; set; }
    public ZonaCategoria Categoria { get; set; }
}

// ZonaCategoria → tabla Categorias
public class ZonaCategoria
{
    public int    Id     { get; set; }
    public string Nombre { get; set; }
    public ICollection<ZonaProducto> Productos { get; set; }
}
```

---

## Tablas nuevas — DDL a proponer (NO ejecutar hasta revisión)

### En BD Gema (`db_a7ae5f_dbgema`)

```sql
-- 1. Columna nueva en articulo existente
ALTER TABLE articulo ADD zona_producto_id INT NULL;

-- 2. Ciclo de vida de cada traslado donde participa Gema
CREATE TABLE traslado_empresa (
    transfer_id       UNIQUEIDENTIFIER   NOT NULL  DEFAULT NEWID(),
    rol               VARCHAR(10)        NOT NULL,
    -- 'saliente' = Gema envía stock a Zona (desde una sucursal específica)
    -- 'entrante' = Zona envía stock a Gema (a una sucursal específica)
    sistema_contraparte VARCHAR(10)      NOT NULL  DEFAULT 'ZONA',
    sucursal_id       INT                NULL,
    -- sucursal de Gema involucrada: origen si saliente, destino si entrante
    sucursal_nombre   NVARCHAR(100)      NULL,
    -- snapshot del nombre de la sucursal al momento del traslado
    idarticulo        INT                NULL,
    id_producto_zona  INT                NULL,
    nombre_producto   NVARCHAR(400)      NULL,
    cantidad          INT                NOT NULL,
    precio_venta      DECIMAL(11,2)      NULL,
    descripcion       VARCHAR(256)       NULL,
    estado            VARCHAR(20)        NOT NULL,
    -- 'EnProceso' | 'Completado' | 'Error' | 'Excepcion' | 'Cancelado'
    intentos          INT                NOT NULL  DEFAULT 0,
    ultimo_error      NVARCHAR(MAX)      NULL,
    proximo_intento   DATETIME2          NULL,
    creado_en         DATETIME2          NOT NULL,
    actualizado_en    DATETIME2          NOT NULL,
    CONSTRAINT PK_traslado_empresa PRIMARY KEY (transfer_id)
);

-- 3. Excepciones que requieren resolución manual
CREATE TABLE traslado_empresa_excepcion (
    id               BIGINT         NOT NULL  IDENTITY(1,1),
    transfer_id      UNIQUEIDENTIFIER NOT NULL,
    nombre_producto  NVARCHAR(400)  NULL,
    motivo           NVARCHAR(500)  NOT NULL,
    -- 'nombre_excede_100_chars' | 'articulo_no_encontrado' | 'stock_insuficiente_zona'
    estado           VARCHAR(20)    NOT NULL  DEFAULT 'pendiente',
    -- 'pendiente' | 'resuelto'
    creado_en        DATETIME2      NOT NULL,
    resuelto_en      DATETIME2      NULL,
    CONSTRAINT PK_traslado_empresa_excepcion PRIMARY KEY (id)
);

-- 4. Auditoría permanente (no se purga)
CREATE TABLE traslado_empresa_log (
    id           BIGINT           NOT NULL  IDENTITY(1,1),
    transfer_id  UNIQUEIDENTIFIER NOT NULL,
    evento       VARCHAR(100)     NOT NULL,
    -- 'iniciado' | 'zona_ok' | 'zona_error' | 'completado' | 'compensado' | 'excepcion'
    detalle      NVARCHAR(MAX)    NULL,
    creado_en    DATETIME2        NOT NULL,
    CONSTRAINT PK_traslado_empresa_log PRIMARY KEY (id)
);
```

### Stored Procedures en BD Gema (`db_a7ae5f_dbgema`)

Todos los movimientos de stock se hacen a través de SPs, nunca con SQL inline.
El guard de stock negativo vive en la BD, no en la aplicación.

```sql
-- Resta stock de una sucursal; devuelve @Exito=1 si había suficiente, 0 si no
CREATE PROCEDURE sp_gema_restar_stock
    @IdSucursal  INT,
    @IdArticulo  INT,
    @Cantidad    INT,
    @Exito       BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE sucursalArticulo
    SET    Stock = Stock - @Cantidad
    WHERE  IdSucursal = @IdSucursal
      AND  IdArticulo = @IdArticulo
      AND  Stock      >= @Cantidad
      AND  @Cantidad  > 0;
    SET @Exito = CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END;
END;
GO

-- Suma stock a una sucursal; hace get-or-create de sucursalArticulo
CREATE PROCEDURE sp_gema_sumar_stock
    @IdSucursal  INT,
    @IdArticulo  INT,
    @Cantidad    INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 FROM sucursalArticulo
        WHERE IdSucursal = @IdSucursal AND IdArticulo = @IdArticulo
    )
        UPDATE sucursalArticulo
        SET    Stock = Stock + @Cantidad
        WHERE  IdSucursal = @IdSucursal AND IdArticulo = @IdArticulo;
    ELSE
        INSERT INTO sucursalArticulo (IdSucursal, IdArticulo, Stock)
        VALUES (@IdSucursal, @IdArticulo, @Cantidad);
END;
GO
```

### En BD Zona (`db_a7ae5f_zonajeans`)

```sql
-- 0. Stored Procedures en Zona (misma filosofía: guard en BD, no en aplicación)

CREATE PROCEDURE sp_zona_restar_stock
    @IdProducto  INT,
    @Cantidad    INT,
    @Exito       BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Productos
    SET    Stock = Stock - @Cantidad
    WHERE  Id       = @IdProducto
      AND  Stock   >= @Cantidad
      AND  @Cantidad > 0;
    SET @Exito = CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END;
END;
GO

CREATE PROCEDURE sp_zona_sumar_stock
    @IdProducto  INT,
    @Cantidad    INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Productos
    SET    Stock = Stock + @Cantidad
    WHERE  Id = @IdProducto AND @Cantidad > 0;
END;
GO

-- 1. Índice único en Categorias.Nombre (limpiar duplicados primero si los hay)
CREATE UNIQUE INDEX UX_Categorias_Nombre ON Categorias (Nombre);

-- 2. Ciclo de vida de cada traslado donde participa Zona
--    (GM-backend escribe aquí; Zona API solo lee)
CREATE TABLE traslado_empresa (
    transfer_id       UNIQUEIDENTIFIER   NOT NULL,
    rol               VARCHAR(10)        NOT NULL,
    -- 'saliente' = Zona envía stock a Gema
    -- 'entrante' = Gema envía stock a Zona
    sistema_contraparte VARCHAR(10)      NOT NULL  DEFAULT 'GEMA',
    -- Zona no tiene sucursales; no hay sucursal_id aquí
    sucursal_origen_nombre NVARCHAR(100) NULL,
    -- nombre de la sucursal de Gema de donde vino el stock (solo cuando rol='entrante')
    -- NULL cuando rol='saliente' (Zona no tiene sucursales)
    id_producto       INT                NULL,
    nombre_producto   NVARCHAR(400)      NULL,
    cantidad          INT                NOT NULL,
    precio            DECIMAL(18,2)      NULL,
    descripcion       NVARCHAR(256)      NULL,
    estado            VARCHAR(20)        NOT NULL,
    intentos          INT                NOT NULL  DEFAULT 0,
    ultimo_error      NVARCHAR(MAX)      NULL,
    proximo_intento   DATETIME2          NULL,
    creado_en         DATETIME2          NOT NULL,
    actualizado_en    DATETIME2          NOT NULL,
    CONSTRAINT PK_ze_traslado_empresa PRIMARY KEY (transfer_id)
);

-- 3. Excepciones en Zona
CREATE TABLE traslado_empresa_excepcion (
    id               BIGINT         NOT NULL  IDENTITY(1,1),
    transfer_id      UNIQUEIDENTIFIER NOT NULL,
    nombre_producto  NVARCHAR(400)  NULL,
    motivo           NVARCHAR(500)  NOT NULL,
    estado           VARCHAR(20)    NOT NULL  DEFAULT 'pendiente',
    creado_en        DATETIME2      NOT NULL,
    resuelto_en      DATETIME2      NULL,
    CONSTRAINT PK_ze_traslado_empresa_excepcion PRIMARY KEY (id)
);

-- 4. Auditoría permanente en Zona
CREATE TABLE traslado_empresa_log (
    id           BIGINT           NOT NULL  IDENTITY(1,1),
    transfer_id  UNIQUEIDENTIFIER NOT NULL,
    evento       VARCHAR(100)     NOT NULL,
    detalle      NVARCHAR(MAX)    NULL,
    creado_en    DATETIME2        NOT NULL,
    CONSTRAINT PK_ze_traslado_empresa_log PRIMARY KEY (id)
);
```

---

## Reglas de emparejamiento de productos

**Llave compartida = el NOMBRE (no el código)**

- Normalizar siempre: `TRIM` + comparación case-insensitive
  (collation `CP1_CI_AS` de SQL Server ya lo es; cuidar espacios dobles y acentos)
- `articulo.nombre` en Gema es ÚNICO → siempre 0 o 1 resultado
- `Productos.Nombre` en Zona es ÚNICO → siempre 0 o 1 resultado
- Tras el primer match exitoso, guardar el vínculo:
  - `articulo.zona_producto_id = ZonaProducto.Id` (en Gema)
  - En traslados posteriores, si `zona_producto_id` no es NULL, usarlo directamente
    y solo caer al match por nombre si es NULL
- **Gema recibe de Zona (entrante):** si `ZonaProducto.Nombre` > 100 caracteres →
  **no truncar** → mandar a `traslado_empresa_excepcion` con motivo `nombre_excede_100_chars`
- **Zona recibe de Gema (saliente):** `articulo.nombre` máx 100 chars → siempre cabe
  en `Productos.Nombre` (máx 400) → nunca hay excepción por longitud en esta dirección

### Regla de datos — "el último traslado manda"

El **destino** adopta precio y descripción del origen en cada traslado:

| Dirección | Precio | Descripción |
|---|---|---|
| Gema → Zona | `ZonaProducto.Precio = articulo.precio_venta` | `ZonaProducto.Descripcion = LEFT(articulo.descripcion, 256)` |
| Zona → Gema | `articulo.precio_venta = ZonaProducto.Precio` | `articulo.descripcion = LEFT(ZonaProducto.Descripcion, 256)` |

- `precio_compra` de Gema **no viaja**: al crear un artículo nuevo en Gema usar
  `precio_compra = precio_venta` (confirmar con el negocio)
- `Nombre` y `Categoria` **nunca se modifican al trasladar**; solo se usan al **crear**
  un producto nuevo en el destino
- Stock: siempre se **suma** en el destino

### SKU autogenerado en Zona (al crear producto nuevo)

Cuando Gema envía un producto que no existe en Zona:
```csharp
SKU = "AUTO-" + Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
// Ejemplo: "AUTO-3F7A2B1C"
```
El SKU es solo un código interno de Zona; no es la llave entre sistemas.
El personal puede renombrarlo sin romper el emparejamiento (que es por nombre).

---

## Flujos de negocio

### Dirección 1: Gema → Zona (`rol = 'saliente'`)

*Gema descuenta stock de una sucursal específica; Zona suma stock global.*

```
POST /api/trasladosempresa/saliente
Body: { sucursalOrigenId: int, idarticulo: int, cantidad: int }

PASO 1 — VALIDAR Y REGISTRAR EN GEMA (BeginTransaction):
  a. Leer articulo y sucursal.nombre para snapshot
  b. EXEC sp_gema_restar_stock @IdSucursal, @IdArticulo, @Cantidad, @Exito OUTPUT
     Si @Exito = 0 → Rollback → BadRequest "Stock insuficiente en sucursal"
  c. INSERT traslado_empresa (rol='saliente', sucursal_id, sucursal_nombre,
       estado='EnProceso', idarticulo, nombre_producto, precio_venta, descripcion)
  d. INSERT traslado_empresa_log (evento='iniciado')
  Commit
  ← punto de no retorno: el stock de Gema ya restó

PASO 2 — ESCRITURA EN ZONA:
  a. Resolver producto en Zona:
       Si articulo.zona_producto_id IS NOT NULL → cargar ZonaProducto por Id
       Si NULL → buscar WHERE Nombre = @nombre (collation CI_AS maneja mayúsculas)
         0 resultados: get-or-create ZonaCategoria por categoriaNombre
                       INSERT ZonaProducto (Nombre, Descripcion=LEFT(desc,256),
                         Precio=precio_venta, Stock=0, SKU="AUTO-"+8chars, IsAvailable=true)
                       ← NO asignar CreatedAt (default fn_GetNicaraguaTime())
         1 resultado:  UPDATE Precio y Descripcion=LEFT(desc,256)
       Si zona_producto_id era NULL → guardarlo en articulo (SaveChanges DbContextSistema)

  b. EXEC sp_zona_sumar_stock @IdProducto, @Cantidad
     -- SP: UPDATE Productos SET Stock=Stock+@Cantidad WHERE Id=@IdProducto

  c. INSERT ZonaTrasladoEmpresa (rol='entrante', id_producto, nombre_producto,
       cantidad, precio, descripcion, estado='Completado',
       sucursal_origen_nombre=sucursal.nombre)
  d. INSERT ZonaTrasladoEmpresaLog (evento='completado')
  SaveChanges() en DbContextZona

  Si PASO 2 falla:
    UPDATE traslado_empresa estado='Error', ultimo_error, proximo_intento=NOW+5min
    INSERT traslado_empresa_log (evento='zona_error')
    Return 202 { transferId, estado:'Error', mensaje:'Traslado registrado; reintento pendiente' }

PASO 3 — MARCAR COMPLETADO EN GEMA:
  UPDATE traslado_empresa estado='Completado'
  INSERT traslado_empresa_log (evento='completado')

Return 202 { transferId, estado }
```

### Dirección 2: Zona → Gema (`rol = 'entrante'`)

*Zona descuenta su stock global; Gema suma stock en la sucursal de destino indicada.*

```
POST /api/trasladosempresa/entrante
Body: { idProductoZona: int, cantidad: int, sucursalDestinoId: int }

PASO 1 — VALIDAR Y RESTAR STOCK EN ZONA:
  a. Leer ZonaProducto WHERE Id = idProductoZona (para snapshot de nombre/precio/desc)
  b. EXEC sp_zona_restar_stock @IdProducto, @Cantidad, @Exito OUTPUT
     Si @Exito = 0 → BadRequest "Stock insuficiente en Zona"
  ← punto de no retorno: el stock de Zona ya restó

PASO 2 — TRANSACCIÓN GEMA (BeginTransaction):
  a. Si ZonaProducto.Nombre.Length > 100:
       INSERT traslado_empresa_excepcion (motivo='nombre_excede_100_chars')
       INSERT ZonaTrasladoEmpresa (estado='Excepcion')
       Commit → Return 202 { transferId, estado:'Excepcion', excepcionId }

  b. Resolver artículo en Gema por nombre:
       0 resultados: get-or-create categoria por nombre de Zona
                     INSERT articulo (nombre, precio_venta, descripcion=LEFT(desc,256),
                       precio_compra=precio_venta, zona_producto_id, condicion=true)
       1 resultado:  UPDATE precio_venta y descripcion=LEFT(desc,256)
                     Si zona_producto_id era NULL → guardarlo

  c. Leer sucursal.nombre para snapshot
  d. EXEC sp_gema_sumar_stock @IdSucursal=sucursalDestinoId, @IdArticulo, @Cantidad
     -- SP hace get-or-create de sucursalArticulo y suma stock

  e. INSERT traslado_empresa (rol='entrante', sucursal_id=sucursalDestinoId,
       sucursal_nombre=sucursal.nombre, estado='Completado',
       idarticulo, id_producto_zona, nombre_producto, cantidad)
  f. INSERT traslado_empresa_log (evento='completado')
  Commit

PASO 3 — REGISTRAR EN ZONA:
  INSERT ZonaTrasladoEmpresa (rol='saliente', id_producto, nombre_producto,
    cantidad, precio, estado='Completado', sucursal_origen_nombre=NULL)
    -- Zona es el origen; no tiene sucursal
  INSERT ZonaTrasladoEmpresaLog (evento='completado')
  SaveChanges() en DbContextZona

  Si PASO 2 o 3 falla tras el PASO 1:
    El worker detecta estado='Error' con rol='entrante' y compensa:
    EXEC sp_zona_sumar_stock (devuelve el stock a Zona)

Return 202 { transferId, estado }
```

---

## Endpoints

Todos requieren `[Authorize(Roles = "Administrador,Almacenero")]`.

```
[Route("api/trasladosempresa")]

POST   /saliente                     → Gema envía stock a Zona (desde una sucursal)
POST   /entrante                     → Zona envía stock a Gema (a una sucursal)
GET    /                             → historial completo (traslado_empresa + log)
GET    /{id}                         → estado y detalle de un traslado
POST   /{id}/anular                  → anula el traslado si el stock lo permite

GET    /excepciones                  → bandeja de excepciones pendientes
POST   /excepciones/{id}/resolver
       body: { idarticulo: int }     → aplica stock al artículo elegido manualmente,
                                       guarda vínculo zona_producto_id
```

### Lógica de anulación — `POST /{id}/anular`

```
1. Leer traslado_empresa por transfer_id
2. Validar estado:
     'Cancelado'          → 400 "Ya fue anulado"
     'Excepcion'          → 400 "Está en bandeja de excepciones; resuélvelo ahí"
     'EnProceso'/'Error'  → solo restaurar el origen (el destino nunca recibió stock)
     'Completado'         → verificar que el destino tiene stock suficiente para devolver

3a. Si estado = 'Completado' y rol = 'saliente' (Gema envió a Zona):
      EXEC sp_zona_restar_stock @IdProducto=id_producto_zona, @Cantidad, @Exito OUTPUT
      Si @Exito = 0 → 400 "No se puede anular: Zona ya no tiene suficiente stock
                           (puede haberse vendido). Crea un traslado inverso manualmente."
      EXEC sp_gema_sumar_stock @IdSucursal=sucursal_id, @IdArticulo=idarticulo, @Cantidad
      UPDATE ZonaTrasladoEmpresa estado='Cancelado'
      INSERT ZonaTrasladoEmpresaLog (evento='anulado')

3b. Si estado = 'Completado' y rol = 'entrante' (Zona envió a Gema):
      EXEC sp_gema_restar_stock @IdSucursal=sucursal_id, @IdArticulo, @Cantidad, @Exito OUTPUT
      Si @Exito = 0 → 400 "No se puede anular: la sucursal de Gema ya no tiene suficiente
                           stock (puede haberse vendido). Crea un traslado inverso manualmente."
      EXEC sp_zona_sumar_stock @IdProducto=id_producto_zona, @Cantidad
      UPDATE ZonaTrasladoEmpresa estado='Cancelado'
      INSERT ZonaTrasladoEmpresaLog (evento='anulado')

3c. Si estado = 'EnProceso' y rol = 'saliente':
      -- Stock de Gema ya restó; Zona nunca recibió nada
      EXEC sp_gema_sumar_stock @IdSucursal=sucursal_id, @IdArticulo, @Cantidad

3d. Si estado = 'EnProceso' y rol = 'entrante':
      -- Stock de Zona ya restó; Gema nunca recibió nada
      EXEC sp_zona_sumar_stock @IdProducto=id_producto_zona, @Cantidad

3e. Si estado = 'Error':
      -- El destino nunca recibió el stock; según rol restaurar el origen
      Mismo que 3c o 3d según corresponda

4. UPDATE traslado_empresa estado='Cancelado', actualizado_en=NOW
5. INSERT traslado_empresa_log (evento='anulado')
6. Return 200 { transferId, estado:'Cancelado' }
```

**Regla clave:** la anulación nunca deja stock en negativo porque los SPs tienen el guard
`WHERE Stock >= @Cantidad`. Si el stock no alcanza, la operación no se ejecuta y se devuelve
un error claro al usuario para que tome la decisión.

---

## Worker de reintentos

`RetryTrasladoWorkerService` como `BackgroundService` en `Sistema.Web/Workers/`.

**Importante:** `DbContextSistema` y `DbContextZona` son Scoped; el worker es Singleton.
Usar `IServiceScopeFactory` obligatoriamente:

```csharp
public class RetryTrasladoWorkerService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<RetryTrasladoWorkerService> _logger;

    public RetryTrasladoWorkerService(IServiceScopeFactory sf,
        ILogger<RetryTrasladoWorkerService> logger)
    {
        _scopeFactory = sf;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                var gemaDb = scope.ServiceProvider.GetRequiredService<DbContextSistema>();
                var zonaDb = scope.ServiceProvider.GetRequiredService<DbContextZona>();
                await ProcesarReintentos(gemaDb, zonaDb, ct);
            }
            await Task.Delay(TimeSpan.FromSeconds(60), ct);
        }
    }
}
```

### Lógica de reintentos

```
Cada 60 segundos:
  Buscar traslados con estado='Error'
    AND proximo_intento <= NOW
    AND intentos < 5

  Por cada traslado:
    Si rol='saliente':
      → Reintentar PASO 2 del flujo saliente (resolver producto + sp_zona_sumar_stock)
      → Si OK: estado='Completado'
      → Si falla: intentos++, proximo_intento = NOW + (intentos * 5 minutos)

    Si rol='entrante':
      → Reintentar PASO 2 del flujo entrante (resolver artículo + sp_gema_sumar_stock)
      → Si OK: estado='Completado'; registrar en Zona
      → Si falla: intentos++, proximo_intento = NOW + (intentos * 5 minutos)

    Si intentos llega a 5:
      → estado='Excepcion'
      → INSERT traslado_empresa_excepcion (motivo='max_reintentos_alcanzado')
      → Si rol='entrante': EXEC sp_zona_sumar_stock (compensar — devolver stock a Zona)
        ← sumar siempre es seguro, no necesita guard de stock negativo
```

Backoff: `intentos * 5` minutos → 5, 10, 15, 20 min antes del intento 5 definitivo.

Registrar en `Startup.cs`:
```csharp
services.AddHostedService<RetryTrasladoWorkerService>();
```

---

## Requisitos no negociables

1. **Acceso a datos:** EF Core 2.1, mismo estilo que el proyecto. Para actualizaciones
   atómicas de stock usar `ExecuteSqlRawAsync` parametrizado con `WHERE Stock >= @cantidad`
   y verificar `rowsAffected`. Nunca concatenar valores en SQL. Nunca usar string
   interpolation en queries.

2. **Cadenas de conexión:** `appsettings.json` → `ConnectionStrings:Conexion` (existente)
   y `ConnectionStrings:ConexionZona` (nueva). Nunca hardcodeadas en el código ni en el repo.

3. **Seguridad OWASP:** todos los endpoints requieren JWT. Validar todos los inputs
   (cantidades positivas, IDs existentes, rangos). No exponer mensajes de excepción internos.

4. **No tocar:** `Traslado`, `DetalleTraslado`, `InsertarTraslado`, `AnularTraslado`
   ni ninguna otra lógica existente.

5. **Entrega incremental:**
   - Paso 1: proponer DDL completo (revisión humana antes de ejecutar)
   - Paso 2: entidades + mappings + DbContextZona
   - Paso 3: controller
   - Paso 4: worker
   - No mezclar pasos; esperar aprobación entre cada uno

6. **`CreatedAt` de Zona:** tiene default `fn_GetNicaraguaTime()` en la BD. Configurar
   en `ZonaProductoMap` con `.Property(p => p.CreatedAt).ValueGeneratedOnAdd()`.
   Nunca asignar desde código.

---

## Resumen de tablas nuevas

| BD | Tabla | Propósito |
|---|---|---|
| Gema | `traslado_empresa` | Ciclo de vida (con `sucursal_id`) |
| Gema | `traslado_empresa_excepcion` | Resolución manual |
| Gema | `traslado_empresa_log` | Auditoría permanente |
| Gema | `articulo.zona_producto_id` | Vínculo cacheado con Zona |
| Zona | `traslado_empresa` | Ciclo de vida (sin `sucursal_id`) |
| Zona | `traslado_empresa_excepcion` | Resolución manual |
| Zona | `traslado_empresa_log` | Auditoría permanente |
| Zona | `UX_Categorias_Nombre` | Índice único para get-or-create seguro |
