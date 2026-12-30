# Auditoría y decisiones del MVP · 30 de diciembre de 2026

## Punto de partida

La rama main en 9e0530d contenía 20 archivos y cinco commits. 13e097a introdujo la licencia MIT, eb09071 el prototipo, e361bbf el motor y las UDF, fb70407 la documentación y 9e0530d la guía pública. El árbol estaba limpio. La regeneración de MetradoAbierto.html desde HTML, CSS y JS no produjo diferencias. Pasaron las 12 pruebas de Node y el ejecutable C# original. El proyecto original generó dos XLL con el SDK 10.0.405 y Excel-DNA 1.9.0 en Linux. No había prueba de escritorio, solución, CI, cinta ni persistencia en el XLL.

- Se reutilizan los tipos de entrada y salida, el cálculo rectangular y las UDF de 10 entradas y 6 salidas. La muestra JS mantiene CSV, vista previa y Office.js opcional con DOM simulado. Redondea a diez decimales y limita entradas de forma distinta. No es la autoridad numérica para compras.
- El metrado original solo permitía agrupar rangos preparados por el usuario. La agrupación JS no identificaba proveedor ni revisión. Ahora una oferta incluye tipo, código, proveedor, revisión, paso, precio y módulo. La unidad se deriva del tipo. Los textos distinguen mayúsculas. La ubicación no fragmenta una compra compatible.
- Conservar la suma de numeradores evita que el redondeo de fracciones periódicas cambie un lote. El precio se aplica al consumo y a la compra por separado. Se registran también costo neto y excedente.
- Las pruebas originales mezclaban medición y aceptación. Se separaron pruebas deterministas, ensayo breve y BenchmarkDotNet. Los porcentajes de Excel son fracciones y los del formulario son puntos porcentuales.

## Contrato técnico

El motor .NET 10 solo recibe datos. El adaptador Excel-DNA 1.9.0 (Zlib según NuGet) apunta a net10.0-windows según la [guía oficial](https://excel-dna.net/docs/getting-started/). Usa exportación explícita, [cinta XML](https://excel-dna.net/docs/guides-basic/customizing-ribbons/) y ventanas WPF modales propiedad de Excel. La solución no requiere SQLite ni instalar un servicio. El catálogo vive en cada libro. BenchmarkDotNet solo se referencia desde benchmarks.

La cinta controla la interacción. Libro valida encabezados, tipos y IDs antes de escribir. Tablas convierte matrices Value2 de base cero o uno. Se leen bloques para detectar cambios y duplicados sin caché obsoleta. En tablas continuas un alta o edición escribe una fila de detalle y la matriz de compras. Eliminación, huecos o recálculo regeneran el detalle. Hay restauración de valores ante error y reposición de eventos y refresco en finally. No hay transacción durable frente a cierres o fallos de Excel. Las UDF conservan IsThreadSafe y no llaman a COM. La agregación sigue siendo O(n) en tiempo y memoria, por lo que 100 000 filas del motor no certifican la capacidad del libro en Excel x86.

El esquema MA-1 reserva cuatro hojas, una moneda por libro y unidades SI. Hay una ruta textual de lugar y un renglón, sin árbol de entidades todavía. El catálogo se copia a cada medición. Las correcciones de precio requieren seleccionar la nueva oferta. Los rangos de salida pertenecen al complemento. No insertar columnas, ordenar una sola columna ni guardar anotaciones en ellos. La configuración no convierte monedas.

## Referencia de caja negra

Se contrastaron la [descripción pública de CM4](https://plugcad.com/cm4/?hotfeature=53) y fotogramas de los cuatro videos enlazados en RUTA. La ficha de muro relaciona geometría, vanos, piezas, merma y auxiliares. El piso permite cambiar cobertura, precio y colocación. El resumen distingue consumo y compra, y el despiece contiene forma, longitud y peso. Son observaciones sobre entradas y salidas. No se ejecutó el software comercial. No se incorporaron sus archivos, coeficientes ni recursos visuales. El cálculo actual se limita al material principal. El total comercial del muro incluye otros insumos y no es un oráculo para este MVP.
