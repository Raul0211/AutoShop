/* =====================================================================
   000_validacion_previa.sql  (SOLO LECTURA - no modifica nada)

   Ejecutar ANTES de 001_mejoras_esquema.sql.
   Muestra qué filas actuales violarían las nuevas reglas (CHECK, FK y
   UNIQUE) que agrega el script 001. Si algún conteo es > 0, corrige
   esos datos primero: el script 001 se detendría y haría ROLLBACK.
   ===================================================================== */
USE [AutoShop];
GO
SET NOCOUNT ON;

/* 1. Filas por tabla (referencia) */
SELECT 'Aseguradora' AS Tabla, COUNT(*) AS Filas FROM dbo.Aseguradora
UNION ALL SELECT 'Auto', COUNT(*) FROM dbo.Auto
UNION ALL SELECT 'Autoparte', COUNT(*) FROM dbo.Autoparte
UNION ALL SELECT 'Cliente', COUNT(*) FROM dbo.Cliente
UNION ALL SELECT 'CotizacionAuto', COUNT(*) FROM dbo.CotizacionAuto
UNION ALL SELECT 'DetalleCotizacion', COUNT(*) FROM dbo.DetalleCotizacion
UNION ALL SELECT 'PedidoAutoparte', COUNT(*) FROM dbo.PedidoAutoparte
UNION ALL SELECT 'DetallePedidoAutoparte', COUNT(*) FROM dbo.DetallePedidoAutoparte
UNION ALL SELECT 'Seguro', COUNT(*) FROM dbo.Seguro
UNION ALL SELECT 'VentaSeguro', COUNT(*) FROM dbo.VentaSeguro;

/* 2. Resumen: filas que violarían cada regla nueva (todo debe ser 0) */
SELECT Regla, Violaciones FROM (
          SELECT 'FK_Auto_TipoAuto_Tipo (Tipo fuera de 1..5)' AS Regla, COUNT(*) AS Violaciones FROM dbo.Auto WHERE Tipo NOT BETWEEN 1 AND 5
UNION ALL SELECT 'CK_Auto_Anio (1990..año actual+1)', COUNT(*) FROM dbo.Auto WHERE NOT (Anio >= 1990 AND Anio <= YEAR(GETDATE()) + 1)
UNION ALL SELECT 'CK_Auto_PrecioBase (>= 0)', COUNT(*) FROM dbo.Auto WHERE PrecioBase < 0
UNION ALL SELECT 'CK_Auto_Stock (>= 0)', COUNT(*) FROM dbo.Auto WHERE Stock < 0
UNION ALL SELECT 'CK_Autoparte_Precio (>= 0)', COUNT(*) FROM dbo.Autoparte WHERE Precio < 0
UNION ALL SELECT 'CK_Autoparte_Stock (>= 0)', COUNT(*) FROM dbo.Autoparte WHERE Stock < 0
UNION ALL SELECT 'CK_Seguro_Precio (>= 0)', COUNT(*) FROM dbo.Seguro WHERE Precio < 0
UNION ALL SELECT 'CK_CotizacionAuto_PrecioFinal (>= 0)', COUNT(*) FROM dbo.CotizacionAuto WHERE PrecioFinal < 0
UNION ALL SELECT 'CK_DetalleCotizacion_Monto (>= 0)', COUNT(*) FROM dbo.DetalleCotizacion WHERE Monto < 0
UNION ALL SELECT 'CK_PedidoAutoparte_Total (>= 0)', COUNT(*) FROM dbo.PedidoAutoparte WHERE Total < 0
UNION ALL SELECT 'CK_DetallePedidoAutoparte_Cantidad (> 0)', COUNT(*) FROM dbo.DetallePedidoAutoparte WHERE Cantidad <= 0
UNION ALL SELECT 'CK_DetallePedidoAutoparte_PrecioUnitario (>= 0)', COUNT(*) FROM dbo.DetallePedidoAutoparte WHERE PrecioUnitario < 0
UNION ALL SELECT 'UQ_Cliente_Email (emails duplicados)', COUNT(*) FROM (SELECT Email FROM dbo.Cliente WHERE Email IS NOT NULL GROUP BY Email HAVING COUNT(*) > 1) d
) r
ORDER BY Violaciones DESC, Regla;

/* 3. Valores actuales de Auto.Tipo (deben quedar en 1..5)
      Mapeo que creará el script 001:
      1 = Sedán, 2 = Hatchback, 3 = SUV, 4 = Pickup, 5 = Van */
SELECT Tipo, COUNT(*) AS Autos,
       CASE WHEN Tipo BETWEEN 1 AND 5 THEN 'OK' ELSE 'SIN TipoAuto -> corregir' END AS Estado
FROM dbo.Auto
GROUP BY Tipo
ORDER BY Tipo;

/* 4. Detalle de filas con problemas (vacío = sin problemas) */
SELECT 'Auto' AS Tabla, IdAuto AS Id, Marca, Modelo, Anio, PrecioBase, Tipo, Stock
FROM dbo.Auto
WHERE Tipo NOT BETWEEN 1 AND 5
   OR NOT (Anio >= 1990 AND Anio <= YEAR(GETDATE()) + 1)
   OR PrecioBase < 0 OR Stock < 0;

SELECT 'Autoparte' AS Tabla, * FROM dbo.Autoparte WHERE Precio < 0 OR Stock < 0;
SELECT 'Seguro' AS Tabla, * FROM dbo.Seguro WHERE Precio < 0;
SELECT 'CotizacionAuto' AS Tabla, * FROM dbo.CotizacionAuto WHERE PrecioFinal < 0;
SELECT 'DetalleCotizacion' AS Tabla, * FROM dbo.DetalleCotizacion WHERE Monto < 0;
SELECT 'PedidoAutoparte' AS Tabla, * FROM dbo.PedidoAutoparte WHERE Total < 0;
SELECT 'DetallePedidoAutoparte' AS Tabla, * FROM dbo.DetallePedidoAutoparte WHERE Cantidad <= 0 OR PrecioUnitario < 0;
SELECT 'Cliente (Email duplicado)' AS Tabla, * FROM dbo.Cliente
WHERE Email IN (SELECT Email FROM dbo.Cliente WHERE Email IS NOT NULL GROUP BY Email HAVING COUNT(*) > 1);
