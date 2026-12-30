# Ruta de desarrollo y verificación

## Método de ingeniería inversa funcional

1. Observar una demostración pública o una ejecución autorizada. Registrar versión, minuto, operación, unidades, precisión visible y resultado. Mantener separadas observación, hipótesis y decisión propia.
2. Especificar las relaciones entre entradas y salidas mediante ejemplos reproducibles. Para un ensayo controlado, variar un solo valor por vez. Anotar los parámetros ocultos que impidan una comparación.
3. Derivar fórmulas independientes con geometría, rendimientos documentados por el usuario y catálogos propios. Mantener fuera del repositorio cualquier programa comercial, recursos gráficos, documentación de terceros o información de clientes. En una sala limpia formal, un grupo describe el comportamiento y otro implementa a partir de esa descripción.
4. Comparar resultados contra un metrado manual y pruebas de límites. Conservar discrepancias con su explicación. Una coincidencia numérica aislada no demuestra igualdad de algoritmos.
5. Exigir revisión técnica y prueba automática antes de incorporar nuevos módulos. En costos, definir por contrato la precisión y el momento del redondeo.

## Observaciones públicas

[CM4 de PlugCAD](https://plugcad.com/cm4/?hotfeature=53) presenta 56 herramientas y un flujo de cuantificación de materiales. Se examinaron fragmentos de video. No se utilizó el programa comercial ni se accedió a su fuente.

| Referencia aproximada | Qué se observa | Qué se puede comprobar |
|---|---|---|
| [Muro, 00:25](https://plugcad.com/wp-content/uploads/2026/12/cm4-video-lista.mp4#t=25) | 4 × 2.40 m, vano 0, módulo 0.40 × 0.20 m, desperdicio 5%, precio 0.80 | 9.60 m² / 0.08 m² = 120. Con merma son 126 unidades y 100.80 de costo de bloque. El total de 246.14 incluye otros insumos. |
| [Compra, 00:05](https://plugcad.com/wp-content/uploads/2026/12/cm4-video-lista.mp4#t=5) | 4.431 m³ de arena se compran como 4.5 m³ | Un incremento de 0.5 m³ es coherente con el ejemplo. Cada proveedor puede tener otro incremento. |
| [Piso, 00:09](https://plugcad.com/wp-content/uploads/2026/12/cm4-video-comparar.mp4#t=9) | 20 m², merma 7%, cobertura 1.44 m²/caja | 21.4 m² requieren 15 cajas. En nuestro modelo la compra equivale a 21.6 m². |
| [Acero, 00:03](https://plugcad.com/wp-content/uploads/2026/12/cm4-video-despiece.mp4#t=3) | El listado identifica forma, calibre, piezas, longitud y peso | Para validar el peso se requiere longitud desarrollada definida en plano y masa lineal por calibre. No inferir ganchos ni traslapes por defecto. |
| [Reportes, 00:21](https://plugcad.com/wp-content/uploads/2026/12/cm4-video-pdf.mp4#t=21) | Resumen por material, consumo y compra | Mantener importes de consumo y de compra por separado. |

El número de sacos por muro depende también del relleno, las juntas y los rendimientos. La cifra mostrada en un video no se incorpora como coeficiente universal.

## Hitos originales y criterios de salida

Consulta [ROADMAP](../ROADMAP.md) para la secuencia vigente. El MVP adelanta parte de la interfaz antes de validar el host.

| Etapa | Implementación | Prueba para cerrar |
|---|---|---|
| 0.1 Inicial | Compilar XLL en Windows, abrir un libro en blanco y ejecutar los tres ejemplos | Comparar las seis columnas de cada fila con el README. Un error de fila debe quedar aislado. |
| 0.2 Catálogo | Tablas de insumos, ubicación, unidad, proveedor, presentación, precio, moneda, fecha y revisión | Separar torre, nivel y sótano. Dos consumos de 12.5 bloques del mismo producto se compran como 25. No mezclar dos códigos o proveedores. |
| 0.3 Interfaz | Cinta propia, panel lateral, croquis original, edición por identificador y registro del proyecto en el libro | Cambiar un muro sin duplicarlo. Guardar, reabrir y reproducir el resultado con sus precios históricos. |
| 0.4 Obra gris | Mortero, relleno de celdas, concreto, formaleta y acero según planos | Conciliar una viga, una columna y una zapata con una memoria manual. Separar desarrollo, peso, merma y longitudes comerciales. |
| 0.5 Reportes | Presupuesto por lugar, lista consolidada y despiece. Exportar a PDF | Rastrear cada subtotal al material, elemento y ubicación que lo generaron. |
| 1.0 Distribución | Pruebas de compatibilidad, firma, instalación y documentación | Verificar en equipos limpios con las arquitecturas de Excel admitidas. Publicar los binarios firmados junto con las notas de versión. |

Una etapa posterior puede incorporar análisis de precios unitarios, cuadrillas y equipo. Llevar el costo directo por unidad de obra separado de la compra de presentaciones completas.

## Rendimiento

Comparar, en la misma PC, fórmulas nativas de Excel y XLL con una fila, bloques de 100 y 1 000 filas y una matriz completa. Usar proyectos de 1 000, 10 000 y 100 000 filas. Medir por separado apertura, cálculo puro, transferencia, recálculo de una edición y recálculo completo. Registrar versión de Excel y CPU, tres calentamientos y 21 mediciones. Comparar mediana y percentil 95 con idénticos resultados y formatos.

Una sola función matricial reduce las llamadas a Excel, pero obliga a recalcular toda su matriz si cambia una entrada. Dividir por lugar puede mejorar la edición y permitir el cálculo paralelo de rangos independientes. IsThreadSafe habilita la planificación de llamadas independientes. Una llamada recorre su rango en serie. Evitar paralelismo anidado hasta medir. Evitar COM y acceso a la hoja desde funciones de cálculo. Reservar las escrituras y el dibujo para acciones explícitas de la interfaz.

## Referencias

- [ISTQB, técnicas de caja negra y análisis de límites](https://www.istqb.org/wp-content/uploads/2024/11/ISTQB_CTFL_Syllabus_v4.0.1.pdf)
- [Microsoft, desarrollo de XLL](https://learn.microsoft.com/en-us/office/client-developer/excel/developing-excel-xlls)
- [Microsoft, recálculo multihilo](https://learn.microsoft.com/en-us/office/client-developer/excel/multithreaded-recalculation-in-excel)
- [Microsoft, rendimiento de Office.js](https://learn.microsoft.com/es-es/office/dev/add-ins/excel/performance)
- [WIPO Lex, Guatemala, artículos 24 y 30 del Decreto 33-98 en la versión consultada](https://www.wipo.int/wipolex/es/legislation/details/16159)
- [Open Source Initiative, MIT](https://opensource.org/license/mit)
