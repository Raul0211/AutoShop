/* =====================================================================
   001_mejoras_esquema.sql
   Base de datos: AutoShop (esquema dbo)

   - Re-ejecutable: cada objeto se crea solo si no existe.
   - Todo en una transacción: si algo falla se hace ROLLBACK completo.
   - Antes de cada CHECK / FK / índice único se validan los datos
     actuales; si hay violaciones se detiene con un mensaje claro.
     Para ver el detalle de esas filas ejecuta 000_validacion_previa.sql.
   - Nombres de restricciones con la convención de EF Core:
     PK_Tabla, FK_Tabla_TablaRef_Columna, IX_Tabla_Columna,
     DF_Tabla_Columna, CK_Tabla_Regla, UQ_Tabla_Columna.

   Contenido:
     0. Renombrar PK/FK existentes con nombre automático
     1. Cliente: RFC + UNIQUE filtrado en Email
     2. TipoAuto (+ datos) y FK Auto.Tipo
     3. Empleado
     4. UnidadAuto
     5. VentaAuto
     6. CotizacionAuto: Estatus, FechaVigencia, IdEmpleado
     7. VentaSeguro: póliza, vigencia, PrecioPagado, IdUnidadAuto
     8. FK nuevas en tablas existentes
     9. Defaults
    10. CHECKs
    11. Índices en columnas FK
   ===================================================================== */
USE [AutoShop];
GO

-- Opciones requeridas para índices filtrados
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @sql nvarchar(max), @msg nvarchar(2048), @n int;
DECLARE @Tabla sysname, @Columna sysname, @Nombre sysname, @Actual sysname,
        @TablaRef sysname, @ColumnaRef sysname, @Tipo char(2), @Expr nvarchar(400);

BEGIN TRY
    BEGIN TRANSACTION;

    /* =================================================================
       0. Renombrar PK y FK existentes (nombres automáticos PK__Auto__...)
       ================================================================= */
    DECLARE @Renombres TABLE (Orden int IDENTITY, Tabla sysname, Columna sysname NULL, Tipo char(2), Nombre sysname);
    INSERT @Renombres (Tabla, Columna, Tipo, Nombre) VALUES
        (N'Aseguradora',            NULL,            'PK', N'PK_Aseguradora'),
        (N'Auto',                   NULL,            'PK', N'PK_Auto'),
        (N'Autoparte',              NULL,            'PK', N'PK_Autoparte'),
        (N'Cliente',                NULL,            'PK', N'PK_Cliente'),
        (N'CotizacionAuto',         NULL,            'PK', N'PK_CotizacionAuto'),
        (N'DetalleCotizacion',      NULL,            'PK', N'PK_DetalleCotizacion'),
        (N'DetallePedidoAutoparte', NULL,            'PK', N'PK_DetallePedidoAutoparte'),
        (N'PedidoAutoparte',        NULL,            'PK', N'PK_PedidoAutoparte'),
        (N'Seguro',                 NULL,            'PK', N'PK_Seguro'),
        (N'VentaSeguro',            NULL,            'PK', N'PK_VentaSeguro'),
        (N'CotizacionAuto',         N'IdCliente',    'FK', N'FK_CotizacionAuto_Cliente_IdCliente'),
        (N'CotizacionAuto',         N'IdAuto',       'FK', N'FK_CotizacionAuto_Auto_IdAuto'),
        (N'DetalleCotizacion',      N'IdCotizacion', 'FK', N'FK_DetalleCotizacion_CotizacionAuto_IdCotizacion'),
        (N'PedidoAutoparte',        N'IdCliente',    'FK', N'FK_PedidoAutoparte_Cliente_IdCliente'),
        (N'DetallePedidoAutoparte', N'IdPedido',     'FK', N'FK_DetallePedidoAutoparte_PedidoAutoparte_IdPedido'),
        (N'DetallePedidoAutoparte', N'IdAutoparte',  'FK', N'FK_DetallePedidoAutoparte_Autoparte_IdAutoparte'),
        (N'Seguro',                 N'IdAseguradora','FK', N'FK_Seguro_Aseguradora_IdAseguradora'),
        (N'VentaSeguro',            N'IdCliente',    'FK', N'FK_VentaSeguro_Cliente_IdCliente'),
        (N'VentaSeguro',            N'IdSeguro',     'FK', N'FK_VentaSeguro_Seguro_IdSeguro'),
        (N'VentaSeguro',            N'IdAuto',       'FK', N'FK_VentaSeguro_Auto_IdAuto');

    DECLARE curRen CURSOR LOCAL FAST_FORWARD FOR SELECT Tabla, Columna, Tipo, Nombre FROM @Renombres ORDER BY Orden;
    OPEN curRen;
    FETCH NEXT FROM curRen INTO @Tabla, @Columna, @Tipo, @Nombre;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        SET @Actual = NULL;
        IF @Tipo = 'PK'
            SELECT @Actual = kc.name
            FROM sys.key_constraints kc
            WHERE kc.parent_object_id = OBJECT_ID(N'dbo.' + QUOTENAME(@Tabla)) AND kc.type = 'PK';
        ELSE
            SELECT TOP (1) @Actual = fk.name
            FROM sys.foreign_keys fk
            JOIN sys.foreign_key_columns fkc ON fkc.constraint_object_id = fk.object_id
            WHERE fk.parent_object_id = OBJECT_ID(N'dbo.' + QUOTENAME(@Tabla))
              AND COL_NAME(fkc.parent_object_id, fkc.parent_column_id) = @Columna;

        IF @Actual IS NOT NULL AND @Actual <> @Nombre AND OBJECT_ID(N'dbo.' + QUOTENAME(@Nombre)) IS NULL
        BEGIN
            SET @sql = N'dbo.' + QUOTENAME(@Actual);
            EXEC sys.sp_rename @objname = @sql, @newname = @Nombre, @objtype = N'OBJECT';
            PRINT CONCAT(N'Renombrado: ', @Actual, N' -> ', @Nombre);
        END
        FETCH NEXT FROM curRen INTO @Tabla, @Columna, @Tipo, @Nombre;
    END
    CLOSE curRen; DEALLOCATE curRen;

    /* =================================================================
       1. Cliente: RFC y UNIQUE filtrado en Email
       ================================================================= */
    IF COL_LENGTH(N'dbo.Cliente', N'RFC') IS NULL
    BEGIN
        ALTER TABLE dbo.Cliente ADD RFC varchar(13) NULL;
        PRINT N'Columna creada: Cliente.RFC';
    END

    -- Quitar el UNIQUE sin filtro actual (nombre automático UQ__Cliente__...)
    SET @Actual = NULL;
    SELECT @Actual = kc.name
    FROM sys.key_constraints kc
    JOIN sys.index_columns ic ON ic.object_id = kc.parent_object_id AND ic.index_id = kc.unique_index_id
    WHERE kc.parent_object_id = OBJECT_ID(N'dbo.Cliente') AND kc.type = 'UQ'
      AND COL_NAME(ic.object_id, ic.column_id) = N'Email';
    IF @Actual IS NOT NULL
    BEGIN
        SET @sql = N'ALTER TABLE dbo.Cliente DROP CONSTRAINT ' + QUOTENAME(@Actual) + N';';
        EXEC sys.sp_executesql @sql;
        PRINT CONCAT(N'Eliminado UNIQUE sin filtro: ', @Actual);
    END

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Cliente') AND name = N'UQ_Cliente_Email')
    BEGIN
        SELECT @n = COUNT(*) FROM (SELECT Email FROM dbo.Cliente WHERE Email IS NOT NULL GROUP BY Email HAVING COUNT(*) > 1) d;
        IF @n > 0
        BEGIN
            SET @msg = CONCAT(N'UQ_Cliente_Email: hay ', @n, N' email(s) duplicados en dbo.Cliente. Corrígelos y vuelve a ejecutar.');
            THROW 50001, @msg, 1;
        END
        EXEC (N'CREATE UNIQUE NONCLUSTERED INDEX UQ_Cliente_Email ON dbo.Cliente (Email) WHERE Email IS NOT NULL;');
        PRINT N'Índice creado: UQ_Cliente_Email (filtrado)';
    END

    /* =================================================================
       2. TipoAuto
       ================================================================= */
    IF OBJECT_ID(N'dbo.TipoAuto', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.TipoAuto (
            IdTipoAuto int IDENTITY(1,1) NOT NULL,
            Nombre     varchar(50)       NOT NULL,
            CONSTRAINT PK_TipoAuto PRIMARY KEY (IdTipoAuto),
            CONSTRAINT UQ_TipoAuto_Nombre UNIQUE (Nombre)
        );
        PRINT N'Tabla creada: TipoAuto';
    END

    -- Ids fijos para que coincidan con los valores de Auto.Tipo:
    -- 1 = Sedán, 2 = Hatchback, 3 = SUV, 4 = Pickup, 5 = Van
    EXEC (N'
        SET IDENTITY_INSERT dbo.TipoAuto ON;
        INSERT dbo.TipoAuto (IdTipoAuto, Nombre)
        SELECT v.IdTipoAuto, v.Nombre
        FROM (VALUES (1, ''Sedán''), (2, ''Hatchback''), (3, ''SUV''), (4, ''Pickup''), (5, ''Van'')) v (IdTipoAuto, Nombre)
        WHERE NOT EXISTS (SELECT 1 FROM dbo.TipoAuto t WHERE t.IdTipoAuto = v.IdTipoAuto OR t.Nombre = v.Nombre);
        SET IDENTITY_INSERT dbo.TipoAuto OFF;
    ');

    /* =================================================================
       3. Empleado
       ================================================================= */
    IF OBJECT_ID(N'dbo.Empleado', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.Empleado (
            IdEmpleado   int IDENTITY(1,1) NOT NULL,
            Nombre       varchar(100)      NOT NULL,
            Apellido     varchar(100)      NOT NULL,
            Email        varchar(150)      NULL,
            Telefono     varchar(20)       NULL,
            Puesto       varchar(50)       NOT NULL,
            FechaIngreso date              NOT NULL,
            Activo       bit               NOT NULL CONSTRAINT DF_Empleado_Activo DEFAULT (1),
            CONSTRAINT PK_Empleado PRIMARY KEY (IdEmpleado)
        );
        PRINT N'Tabla creada: Empleado';
    END

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Empleado') AND name = N'UQ_Empleado_Email')
    BEGIN
        EXEC (N'CREATE UNIQUE NONCLUSTERED INDEX UQ_Empleado_Email ON dbo.Empleado (Email) WHERE Email IS NOT NULL;');
        PRINT N'Índice creado: UQ_Empleado_Email (filtrado)';
    END

    /* =================================================================
       4. UnidadAuto (cada carro físico del inventario)
       ================================================================= */
    IF OBJECT_ID(N'dbo.UnidadAuto', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.UnidadAuto (
            IdUnidadAuto int IDENTITY(1,1) NOT NULL,
            IdAuto       int               NOT NULL,
            VIN          varchar(17)       NOT NULL,
            Color        varchar(30)       NULL,
            Estatus      varchar(20)       NOT NULL CONSTRAINT DF_UnidadAuto_Estatus DEFAULT ('Disponible'),
            FechaIngreso date              NOT NULL CONSTRAINT DF_UnidadAuto_FechaIngreso DEFAULT (GETDATE()),
            CONSTRAINT PK_UnidadAuto PRIMARY KEY (IdUnidadAuto),
            CONSTRAINT FK_UnidadAuto_Auto_IdAuto FOREIGN KEY (IdAuto) REFERENCES dbo.Auto (IdAuto),
            CONSTRAINT UQ_UnidadAuto_VIN UNIQUE (VIN),
            CONSTRAINT CK_UnidadAuto_VIN CHECK (LEN(VIN) = 17),
            CONSTRAINT CK_UnidadAuto_Estatus CHECK (Estatus IN ('Disponible', 'Apartado', 'Vendido'))
        );
        PRINT N'Tabla creada: UnidadAuto';
    END

    /* =================================================================
       5. VentaAuto
       ================================================================= */
    IF OBJECT_ID(N'dbo.VentaAuto', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.VentaAuto (
            IdVentaAuto  int IDENTITY(1,1) NOT NULL,
            Fecha        datetime          NOT NULL CONSTRAINT DF_VentaAuto_Fecha DEFAULT (GETDATE()),
            IdCliente    int               NOT NULL,
            IdUnidadAuto int               NOT NULL,
            IdEmpleado   int               NOT NULL,
            IdCotizacion int               NULL,
            PrecioFinal  decimal(10,2)     NOT NULL,
            FormaPago    varchar(30)       NOT NULL,
            CONSTRAINT PK_VentaAuto PRIMARY KEY (IdVentaAuto),
            CONSTRAINT FK_VentaAuto_Cliente_IdCliente         FOREIGN KEY (IdCliente)    REFERENCES dbo.Cliente (IdCliente),
            CONSTRAINT FK_VentaAuto_UnidadAuto_IdUnidadAuto   FOREIGN KEY (IdUnidadAuto) REFERENCES dbo.UnidadAuto (IdUnidadAuto),
            CONSTRAINT FK_VentaAuto_Empleado_IdEmpleado       FOREIGN KEY (IdEmpleado)   REFERENCES dbo.Empleado (IdEmpleado),
            CONSTRAINT FK_VentaAuto_CotizacionAuto_IdCotizacion FOREIGN KEY (IdCotizacion) REFERENCES dbo.CotizacionAuto (IdCotizacion),
            -- Una unidad solo se puede vender una vez (también funciona como índice de la FK)
            CONSTRAINT UQ_VentaAuto_IdUnidadAuto UNIQUE (IdUnidadAuto),
            CONSTRAINT CK_VentaAuto_PrecioFinal CHECK (PrecioFinal >= 0)
        );
        PRINT N'Tabla creada: VentaAuto';
    END

    /* =================================================================
       6. CotizacionAuto: Estatus, FechaVigencia, IdEmpleado
       ================================================================= */
    IF COL_LENGTH(N'dbo.CotizacionAuto', N'Estatus') IS NULL
    BEGIN
        -- Las cotizaciones existentes quedan en 'Pendiente'
        ALTER TABLE dbo.CotizacionAuto
            ADD Estatus varchar(20) NOT NULL CONSTRAINT DF_CotizacionAuto_Estatus DEFAULT ('Pendiente') WITH VALUES;
        PRINT N'Columna creada: CotizacionAuto.Estatus';
    END

    IF COL_LENGTH(N'dbo.CotizacionAuto', N'FechaVigencia') IS NULL
    BEGIN
        ALTER TABLE dbo.CotizacionAuto ADD FechaVigencia date NULL;
        PRINT N'Columna creada: CotizacionAuto.FechaVigencia';
    END

    IF COL_LENGTH(N'dbo.CotizacionAuto', N'IdEmpleado') IS NULL
    BEGIN
        ALTER TABLE dbo.CotizacionAuto ADD IdEmpleado int NULL;
        PRINT N'Columna creada: CotizacionAuto.IdEmpleado';
    END

    /* =================================================================
       7. VentaSeguro: NumeroPoliza, FechaInicio, FechaFin, PrecioPagado,
          IdUnidadAuto (IdAuto se conserva por ahora)
       ================================================================= */
    IF COL_LENGTH(N'dbo.VentaSeguro', N'NumeroPoliza') IS NULL
    BEGIN
        ALTER TABLE dbo.VentaSeguro ADD NumeroPoliza varchar(50) NULL;
        PRINT N'Columna creada: VentaSeguro.NumeroPoliza';
    END

    IF COL_LENGTH(N'dbo.VentaSeguro', N'FechaInicio') IS NULL
    BEGIN
        ALTER TABLE dbo.VentaSeguro ADD FechaInicio date NULL;
        PRINT N'Columna creada: VentaSeguro.FechaInicio';
    END

    IF COL_LENGTH(N'dbo.VentaSeguro', N'FechaFin') IS NULL
    BEGIN
        ALTER TABLE dbo.VentaSeguro ADD FechaFin date NULL;
        PRINT N'Columna creada: VentaSeguro.FechaFin';
    END

    IF COL_LENGTH(N'dbo.VentaSeguro', N'PrecioPagado') IS NULL
    BEGIN
        ALTER TABLE dbo.VentaSeguro ADD PrecioPagado decimal(10,2) NULL;
        PRINT N'Columna creada: VentaSeguro.PrecioPagado';
    END

    IF COL_LENGTH(N'dbo.VentaSeguro', N'IdUnidadAuto') IS NULL
    BEGIN
        ALTER TABLE dbo.VentaSeguro ADD IdUnidadAuto int NULL;
        PRINT N'Columna creada: VentaSeguro.IdUnidadAuto';
    END

    /* =================================================================
       8. FK nuevas en tablas existentes
          (se valida que no haya valores huérfanos antes de crearlas)
       ================================================================= */
    DECLARE @FKs TABLE (Orden int IDENTITY, Tabla sysname, Columna sysname, TablaRef sysname, ColumnaRef sysname, Nombre sysname);
    INSERT @FKs (Tabla, Columna, TablaRef, ColumnaRef, Nombre) VALUES
        (N'Auto',           N'Tipo',         N'TipoAuto',   N'IdTipoAuto',   N'FK_Auto_TipoAuto_Tipo'),
        (N'CotizacionAuto', N'IdEmpleado',   N'Empleado',   N'IdEmpleado',   N'FK_CotizacionAuto_Empleado_IdEmpleado'),
        (N'VentaSeguro',    N'IdUnidadAuto', N'UnidadAuto', N'IdUnidadAuto', N'FK_VentaSeguro_UnidadAuto_IdUnidadAuto');

    DECLARE curFK CURSOR LOCAL FAST_FORWARD FOR SELECT Tabla, Columna, TablaRef, ColumnaRef, Nombre FROM @FKs ORDER BY Orden;
    OPEN curFK;
    FETCH NEXT FROM curFK INTO @Tabla, @Columna, @TablaRef, @ColumnaRef, @Nombre;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        IF OBJECT_ID(N'dbo.' + QUOTENAME(@Nombre), N'F') IS NULL
        BEGIN
            SET @sql = N'SELECT @n = COUNT(*) FROM dbo.' + QUOTENAME(@Tabla) + N' t'
                     + N' WHERE t.' + QUOTENAME(@Columna) + N' IS NOT NULL'
                     + N' AND NOT EXISTS (SELECT 1 FROM dbo.' + QUOTENAME(@TablaRef) + N' r'
                     + N' WHERE r.' + QUOTENAME(@ColumnaRef) + N' = t.' + QUOTENAME(@Columna) + N');';
            EXEC sys.sp_executesql @sql, N'@n int OUTPUT', @n = @n OUTPUT;
            IF @n > 0
            BEGIN
                SET @msg = CONCAT(@Nombre, N': ', @n, N' fila(s) de dbo.', @Tabla, N' tienen ', @Columna,
                                  N' sin registro en dbo.', @TablaRef, N'. Revisa 000_validacion_previa.sql.');
                THROW 50002, @msg, 1;
            END

            SET @sql = N'ALTER TABLE dbo.' + QUOTENAME(@Tabla) + N' WITH CHECK ADD CONSTRAINT ' + QUOTENAME(@Nombre)
                     + N' FOREIGN KEY (' + QUOTENAME(@Columna) + N') REFERENCES dbo.' + QUOTENAME(@TablaRef)
                     + N' (' + QUOTENAME(@ColumnaRef) + N');';
            EXEC sys.sp_executesql @sql;
            PRINT CONCAT(N'FK creada: ', @Nombre);
        END
        FETCH NEXT FROM curFK INTO @Tabla, @Columna, @TablaRef, @ColumnaRef, @Nombre;
    END
    CLOSE curFK; DEALLOCATE curFK;

    /* =================================================================
       9. Defaults (se omite si la columna ya tiene cualquier default)
       ================================================================= */
    DECLARE @Defaults TABLE (Orden int IDENTITY, Tabla sysname, Columna sysname, Nombre sysname, Expr nvarchar(400));
    INSERT @Defaults (Tabla, Columna, Nombre, Expr) VALUES
        (N'Auto',           N'Stock',   N'DF_Auto_Stock',            N'(0)'),
        (N'Autoparte',      N'Stock',   N'DF_Autoparte_Stock',       N'(0)'),
        (N'CotizacionAuto', N'Fecha',   N'DF_CotizacionAuto_Fecha',  N'(GETDATE())'),
        (N'CotizacionAuto', N'Estatus', N'DF_CotizacionAuto_Estatus',N'(''Pendiente'')'),
        (N'PedidoAutoparte',N'Fecha',   N'DF_PedidoAutoparte_Fecha', N'(GETDATE())'),
        (N'VentaSeguro',    N'Fecha',   N'DF_VentaSeguro_Fecha',     N'(GETDATE())');

    DECLARE curDF CURSOR LOCAL FAST_FORWARD FOR SELECT Tabla, Columna, Nombre, Expr FROM @Defaults ORDER BY Orden;
    OPEN curDF;
    FETCH NEXT FROM curDF INTO @Tabla, @Columna, @Nombre, @Expr;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        IF NOT EXISTS (
            SELECT 1
            FROM sys.default_constraints dc
            JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
            WHERE dc.parent_object_id = OBJECT_ID(N'dbo.' + QUOTENAME(@Tabla)) AND c.name = @Columna)
        BEGIN
            SET @sql = N'ALTER TABLE dbo.' + QUOTENAME(@Tabla) + N' ADD CONSTRAINT ' + QUOTENAME(@Nombre)
                     + N' DEFAULT ' + @Expr + N' FOR ' + QUOTENAME(@Columna) + N';';
            EXEC sys.sp_executesql @sql;
            PRINT CONCAT(N'Default creado: ', @Nombre);
        END
        FETCH NEXT FROM curDF INTO @Tabla, @Columna, @Nombre, @Expr;
    END
    CLOSE curDF; DEALLOCATE curDF;

    /* =================================================================
       10. CHECKs (WITH CHECK: validan también las filas existentes)
           Antes de crear cada uno se cuentan las filas que lo violarían.
           Nota: un valor NULL no viola un CHECK.
       ================================================================= */
    DECLARE @Checks TABLE (Orden int IDENTITY, Tabla sysname, Nombre sysname, Expr nvarchar(400));
    INSERT @Checks (Tabla, Nombre, Expr) VALUES
        (N'Auto',                   N'CK_Auto_PrecioBase',                     N'PrecioBase >= 0'),
        (N'Auto',                   N'CK_Auto_Stock',                          N'Stock >= 0'),
        (N'Auto',                   N'CK_Auto_Anio',                           N'Anio >= 1990 AND Anio <= YEAR(GETDATE()) + 1'),
        (N'Autoparte',              N'CK_Autoparte_Precio',                    N'Precio >= 0'),
        (N'Autoparte',              N'CK_Autoparte_Stock',                     N'Stock >= 0'),
        (N'Seguro',                 N'CK_Seguro_Precio',                       N'Precio >= 0'),
        (N'CotizacionAuto',         N'CK_CotizacionAuto_PrecioFinal',          N'PrecioFinal >= 0'),
        (N'CotizacionAuto',         N'CK_CotizacionAuto_Estatus',              N'Estatus IN (''Pendiente'', ''Aceptada'', ''Rechazada'', ''Vencida'')'),
        (N'DetalleCotizacion',      N'CK_DetalleCotizacion_Monto',             N'Monto >= 0'),
        (N'PedidoAutoparte',        N'CK_PedidoAutoparte_Total',               N'Total >= 0'),
        (N'DetallePedidoAutoparte', N'CK_DetallePedidoAutoparte_Cantidad',     N'Cantidad > 0'),
        (N'DetallePedidoAutoparte', N'CK_DetallePedidoAutoparte_PrecioUnitario', N'PrecioUnitario >= 0'),
        (N'VentaSeguro',            N'CK_VentaSeguro_Fechas',                  N'FechaFin > FechaInicio'),
        (N'VentaSeguro',            N'CK_VentaSeguro_PrecioPagado',            N'PrecioPagado >= 0');

    DECLARE curCK CURSOR LOCAL FAST_FORWARD FOR SELECT Tabla, Nombre, Expr FROM @Checks ORDER BY Orden;
    OPEN curCK;
    FETCH NEXT FROM curCK INTO @Tabla, @Nombre, @Expr;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        IF OBJECT_ID(N'dbo.' + QUOTENAME(@Nombre), N'C') IS NULL
        BEGIN
            -- NOT (expr) solo es verdadero para las filas que violan el CHECK (los NULL quedan fuera)
            SET @sql = N'SELECT @n = COUNT(*) FROM dbo.' + QUOTENAME(@Tabla) + N' WHERE NOT (' + @Expr + N');';
            EXEC sys.sp_executesql @sql, N'@n int OUTPUT', @n = @n OUTPUT;
            IF @n > 0
            BEGIN
                SET @msg = CONCAT(@Nombre, N': ', @n, N' fila(s) de dbo.', @Tabla, N' no cumplen (', @Expr,
                                  N'). Corrígelas y vuelve a ejecutar. Detalle en 000_validacion_previa.sql.');
                THROW 50003, @msg, 1;
            END

            SET @sql = N'ALTER TABLE dbo.' + QUOTENAME(@Tabla) + N' WITH CHECK ADD CONSTRAINT ' + QUOTENAME(@Nombre)
                     + N' CHECK (' + @Expr + N');';
            EXEC sys.sp_executesql @sql;
            PRINT CONCAT(N'CHECK creado: ', @Nombre);
        END
        FETCH NEXT FROM curCK INTO @Tabla, @Nombre, @Expr;
    END
    CLOSE curCK; DEALLOCATE curCK;

    /* =================================================================
       11. Índices no agrupados en columnas FK
           (VentaAuto.IdUnidadAuto ya está cubierta por UQ_VentaAuto_IdUnidadAuto)
       ================================================================= */
    DECLARE @Indices TABLE (Orden int IDENTITY, Tabla sysname, Columna sysname);
    INSERT @Indices (Tabla, Columna) VALUES
        (N'Auto',                   N'Tipo'),
        (N'CotizacionAuto',         N'IdCliente'),
        (N'CotizacionAuto',         N'IdAuto'),
        (N'CotizacionAuto',         N'IdEmpleado'),
        (N'DetalleCotizacion',      N'IdCotizacion'),
        (N'PedidoAutoparte',        N'IdCliente'),
        (N'DetallePedidoAutoparte', N'IdPedido'),
        (N'DetallePedidoAutoparte', N'IdAutoparte'),
        (N'Seguro',                 N'IdAseguradora'),
        (N'VentaSeguro',            N'IdCliente'),
        (N'VentaSeguro',            N'IdSeguro'),
        (N'VentaSeguro',            N'IdAuto'),
        (N'VentaSeguro',            N'IdUnidadAuto'),
        (N'UnidadAuto',             N'IdAuto'),
        (N'VentaAuto',              N'IdCliente'),
        (N'VentaAuto',              N'IdEmpleado'),
        (N'VentaAuto',              N'IdCotizacion');

    DECLARE curIX CURSOR LOCAL FAST_FORWARD FOR SELECT Tabla, Columna FROM @Indices ORDER BY Orden;
    OPEN curIX;
    FETCH NEXT FROM curIX INTO @Tabla, @Columna;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        SET @Nombre = N'IX_' + @Tabla + N'_' + @Columna;
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.' + QUOTENAME(@Tabla)) AND name = @Nombre)
        BEGIN
            SET @sql = N'CREATE NONCLUSTERED INDEX ' + QUOTENAME(@Nombre) + N' ON dbo.' + QUOTENAME(@Tabla)
                     + N' (' + QUOTENAME(@Columna) + N');';
            EXEC sys.sp_executesql @sql;
            PRINT CONCAT(N'Índice creado: ', @Nombre);
        END
        FETCH NEXT FROM curIX INTO @Tabla, @Columna;
    END
    CLOSE curIX; DEALLOCATE curIX;

    COMMIT TRANSACTION;
    PRINT N'==== 001_mejoras_esquema.sql aplicado correctamente ====';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    PRINT N'==== ERROR: se hizo ROLLBACK, no se aplicó ningún cambio ====';
    THROW;
END CATCH;
GO
