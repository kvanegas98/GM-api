-- ============================================================
-- BD: db_a7ae5f_zonajeansqa
-- Traslados entre empresas: Gema Moda <-> Zona Jeans
-- Script consolidado — ejecutar en BD limpia
-- ============================================================

-- ------------------------------------------------------------
-- 1. Indice unico en Categorias.Nombre
--    Necesario para get-or-create seguro desde GM-backend
--    VERIFICAR duplicados antes de ejecutar:
--      SELECT Nombre, COUNT(*) FROM Categorias GROUP BY Nombre HAVING COUNT(*) > 1
-- ------------------------------------------------------------
CREATE UNIQUE INDEX UX_Categorias_Nombre ON Categorias (Nombre);
GO

-- ------------------------------------------------------------
-- 2. Cabecera del traslado (sin sucursal_id, Zona no tiene sucursales)
-- ------------------------------------------------------------
CREATE TABLE traslado_empresa (
    transfer_id            UNIQUEIDENTIFIER NOT NULL,  -- mismo GUID que en Gema
    numero_traslado        NVARCHAR(20)     NULL,
    rol                    NVARCHAR(10)     NOT NULL,  -- 'saliente' | 'entrante'
    sistema_contraparte    NVARCHAR(10)     NOT NULL DEFAULT 'GEMA',
    sucursal_origen_nombre NVARCHAR(100)    NULL,      -- nombre de la sucursal de Gema (rol='entrante')
    descripcion            NVARCHAR(256)    NULL,
    estado                 NVARCHAR(20)     NOT NULL,  -- 'EnProceso' | 'Completado' | 'Error' | 'Excepcion' | 'Cancelado'
    intentos               INT              NOT NULL DEFAULT 0,
    ultimo_error           NVARCHAR(MAX)    NULL,
    proximo_intento        DATETIME         NULL,
    nombre_usuario         NVARCHAR(150)    NULL,      -- quien creo el traslado
    cancelado_por          NVARCHAR(150)    NULL,      -- quien lo anuló
    creado_en              DATETIME         NOT NULL,
    actualizado_en         DATETIME         NOT NULL,
    CONSTRAINT PK_traslado_empresa PRIMARY KEY (transfer_id),
    CONSTRAINT UQ_traslado_numero  UNIQUE (numero_traslado)
);
GO

-- ------------------------------------------------------------
-- 3. Lineas del traslado
-- ------------------------------------------------------------
CREATE TABLE traslado_empresa_detalle (
    id              BIGINT           NOT NULL IDENTITY(1,1),
    transfer_id     UNIQUEIDENTIFIER NOT NULL,
    id_producto     INT              NULL,
    nombre_producto NVARCHAR(400)    NULL,
    cantidad        INT              NOT NULL,
    precio          DECIMAL(18,2)    NULL,
    estado_linea    NVARCHAR(20)     NOT NULL DEFAULT 'Pendiente',
    CONSTRAINT PK_traslado_empresa_detalle PRIMARY KEY (id),
    CONSTRAINT FK_ted_transfer FOREIGN KEY (transfer_id)
        REFERENCES traslado_empresa (transfer_id)
);
GO

-- ------------------------------------------------------------
-- 4. Auditoria de eventos
-- ------------------------------------------------------------
CREATE TABLE traslado_empresa_log (
    id          BIGINT           NOT NULL IDENTITY(1,1),
    transfer_id UNIQUEIDENTIFIER NOT NULL,
    evento      NVARCHAR(100)    NOT NULL,  -- 'iniciado' | 'completado' | 'compensado' | 'anulado'
    detalle     NVARCHAR(MAX)    NULL,
    creado_en   DATETIME         NOT NULL,
    CONSTRAINT PK_traslado_empresa_log PRIMARY KEY (id),
    CONSTRAINT FK_tel_transfer FOREIGN KEY (transfer_id)
        REFERENCES traslado_empresa (transfer_id)
);
GO

-- ------------------------------------------------------------
-- 5. SP: Resta stock de Zona
--    @Exito = 1  -> stock restado correctamente
--    @Exito = 0  -> stock insuficiente
-- ------------------------------------------------------------
CREATE PROCEDURE sp_zona_restar_stock
    @IdProducto  INT,
    @Cantidad    INT,
    @Exito       BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Exito = 0;

    IF @IdProducto IS NULL OR @IdProducto <= 0
        THROW 50001, 'El ID de producto no es valido.', 1;
    IF @Cantidad IS NULL OR @Cantidad <= 0
        THROW 50002, 'La cantidad debe ser un numero entero positivo.', 1;

    IF NOT EXISTS (SELECT 1 FROM Productos WHERE Id = @IdProducto)
        THROW 50003, 'El producto indicado no existe en Zona Jeans.', 1;

    BEGIN TRANSACTION;
    BEGIN TRY
        UPDATE Productos
        SET    Stock = Stock - @Cantidad
        WHERE  Id     = @IdProducto
          AND  Stock >= @Cantidad;

        IF @@ROWCOUNT > 0
            SET @Exito = 1;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- ------------------------------------------------------------
-- 6. SP: Suma stock en Zona
-- ------------------------------------------------------------
CREATE PROCEDURE sp_zona_sumar_stock
    @IdProducto  INT,
    @Cantidad    INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @IdProducto IS NULL OR @IdProducto <= 0
        THROW 50001, 'El ID de producto no es valido.', 1;
    IF @Cantidad IS NULL OR @Cantidad <= 0
        THROW 50002, 'La cantidad debe ser un numero entero positivo.', 1;

    IF NOT EXISTS (SELECT 1 FROM Productos WHERE Id = @IdProducto)
        THROW 50003, 'El producto indicado no existe en Zona Jeans.', 1;

    BEGIN TRANSACTION;
    BEGIN TRY
        UPDATE Productos
        SET    Stock = Stock + @Cantidad
        WHERE  Id = @IdProducto;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO
