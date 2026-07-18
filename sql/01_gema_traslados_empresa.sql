-- ============================================================
-- BD: db_a7ae5f_gemaqa
-- Traslados entre empresas: Gema Moda <-> Zona Jeans
-- Script consolidado — ejecutar en BD limpia
-- ============================================================

-- ------------------------------------------------------------
-- 1. Columna nueva en tabla existente
-- ------------------------------------------------------------
ALTER TABLE articulo ADD zona_producto_id INT NULL;
GO

-- ------------------------------------------------------------
-- 2. Secuencia atomica para numero correlativo GZ-000001
-- ------------------------------------------------------------
CREATE SEQUENCE seq_numero_traslado
    AS INT
    START WITH 1
    INCREMENT BY 1
    NO CYCLE
    NO CACHE;
GO

-- ------------------------------------------------------------
-- 3. Cabecera del traslado
-- ------------------------------------------------------------
CREATE TABLE traslado_empresa (
    transfer_id         UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
    numero_traslado     NVARCHAR(20)     NULL,
    rol                 NVARCHAR(10)     NOT NULL,  -- 'saliente' | 'entrante'
    sistema_contraparte NVARCHAR(10)     NOT NULL DEFAULT 'ZONA',
    sucursal_id         INT              NULL,
    sucursal_nombre     NVARCHAR(100)    NULL,
    descripcion         NVARCHAR(256)    NULL,
    estado              NVARCHAR(20)     NOT NULL,  -- 'EnProceso' | 'Completado' | 'Error' | 'Excepcion' | 'Cancelado'
    intentos            INT              NOT NULL DEFAULT 0,
    ultimo_error        NVARCHAR(MAX)    NULL,
    proximo_intento     DATETIME         NULL,
    nombre_usuario      NVARCHAR(150)    NULL,      -- quien creo el traslado
    cancelado_por       NVARCHAR(150)    NULL,      -- quien lo anuló
    creado_en           DATETIME         NOT NULL,
    actualizado_en      DATETIME         NOT NULL,
    CONSTRAINT PK_traslado_empresa PRIMARY KEY (transfer_id),
    CONSTRAINT UQ_traslado_numero  UNIQUE (numero_traslado)
);
GO

-- ------------------------------------------------------------
-- 4. Lineas del traslado
-- ------------------------------------------------------------
CREATE TABLE traslado_empresa_detalle (
    id               BIGINT           NOT NULL IDENTITY(1,1),
    transfer_id      UNIQUEIDENTIFIER NOT NULL,
    idarticulo       INT              NULL,
    id_producto_zona INT              NULL,
    nombre_producto  NVARCHAR(400)    NULL,
    cantidad         INT              NOT NULL,
    precio_venta     DECIMAL(11,2)    NULL,
    estado_linea     NVARCHAR(20)     NOT NULL DEFAULT 'Pendiente',
    CONSTRAINT PK_traslado_empresa_detalle PRIMARY KEY (id),
    CONSTRAINT FK_ted_transfer FOREIGN KEY (transfer_id)
        REFERENCES traslado_empresa (transfer_id)
);
GO

-- ------------------------------------------------------------
-- 5. Excepciones que requieren resolucion manual
-- ------------------------------------------------------------
CREATE TABLE traslado_empresa_excepcion (
    id              BIGINT           NOT NULL IDENTITY(1,1),
    transfer_id     UNIQUEIDENTIFIER NOT NULL,
    nombre_producto NVARCHAR(400)    NULL,
    motivo          NVARCHAR(500)    NOT NULL,  -- 'nombre_excede_100_chars' | 'max_reintentos_alcanzado'
    estado          NVARCHAR(20)     NOT NULL DEFAULT 'pendiente',  -- 'pendiente' | 'resuelto'
    creado_en       DATETIME         NOT NULL,
    resuelto_en     DATETIME         NULL,
    CONSTRAINT PK_traslado_empresa_excepcion PRIMARY KEY (id),
    CONSTRAINT FK_tee_transfer FOREIGN KEY (transfer_id)
        REFERENCES traslado_empresa (transfer_id)
);
GO

-- ------------------------------------------------------------
-- 6. Auditoria de eventos
-- ------------------------------------------------------------
CREATE TABLE traslado_empresa_log (
    id          BIGINT           NOT NULL IDENTITY(1,1),
    transfer_id UNIQUEIDENTIFIER NOT NULL,
    evento      NVARCHAR(100)    NOT NULL,  -- 'iniciado' | 'completado' | 'zona_error' | 'compensado' | 'excepcion' | 'anulado'
    detalle     NVARCHAR(MAX)    NULL,
    creado_en   DATETIME         NOT NULL,
    CONSTRAINT PK_traslado_empresa_log PRIMARY KEY (id),
    CONSTRAINT FK_tel_transfer FOREIGN KEY (transfer_id)
        REFERENCES traslado_empresa (transfer_id)
);
GO

-- ------------------------------------------------------------
-- 7. SP: Resta stock de una sucursal
--    @Exito = 1  -> stock restado correctamente
--    @Exito = 0  -> stock insuficiente
-- ------------------------------------------------------------
CREATE PROCEDURE sp_gema_restar_stock
    @IdSucursal  INT,
    @IdArticulo  INT,
    @Cantidad    INT,
    @Exito       BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Exito = 0;

    IF @IdSucursal IS NULL OR @IdSucursal <= 0
        THROW 50001, 'El ID de sucursal no es valido.', 1;
    IF @IdArticulo IS NULL OR @IdArticulo <= 0
        THROW 50002, 'El ID de articulo no es valido.', 1;
    IF @Cantidad IS NULL OR @Cantidad <= 0
        THROW 50003, 'La cantidad debe ser un numero entero positivo.', 1;

    IF NOT EXISTS (
        SELECT 1 FROM sucursalArticulo
        WHERE IdSucursal = @IdSucursal AND IdArticulo = @IdArticulo
    )
        THROW 50004, 'El articulo no esta registrado en la sucursal indicada.', 1;

    BEGIN TRANSACTION;
    BEGIN TRY
        UPDATE sucursalArticulo
        SET    Stock = Stock - @Cantidad
        WHERE  IdSucursal = @IdSucursal
          AND  IdArticulo = @IdArticulo
          AND  Stock      >= @Cantidad;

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
-- 8. SP: Suma stock a una sucursal (get-or-create de sucursalArticulo)
-- ------------------------------------------------------------
CREATE PROCEDURE sp_gema_sumar_stock
    @IdSucursal  INT,
    @IdArticulo  INT,
    @Cantidad    INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @IdSucursal IS NULL OR @IdSucursal <= 0
        THROW 50001, 'El ID de sucursal no es valido.', 1;
    IF @IdArticulo IS NULL OR @IdArticulo <= 0
        THROW 50002, 'El ID de articulo no es valido.', 1;
    IF @Cantidad IS NULL OR @Cantidad <= 0
        THROW 50003, 'La cantidad debe ser un numero entero positivo.', 1;

    IF NOT EXISTS (SELECT 1 FROM sucursal WHERE idSucursal = @IdSucursal)
        THROW 50005, 'La sucursal indicada no existe.', 1;
    IF NOT EXISTS (SELECT 1 FROM articulo WHERE idarticulo = @IdArticulo)
        THROW 50006, 'El articulo indicado no existe.', 1;

    BEGIN TRANSACTION;
    BEGIN TRY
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

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO
