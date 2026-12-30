# Rendimiento · 0.2.0-preview.1

30 de diciembre de 2026. Entorno virtual Linux x64, Debian 13, AMD EPYC 9V74, SDK 10.0.405, runtime 10.0.16 y Release. La máquina es compartida y las muestras presentan dispersión. Son observaciones, no límites garantizados ni tiempos de Excel.

Desde la raíz, después de compilar la solución, ejecutar

```powershell
dotnet run --project benchmarks -c Release --no-build -- --rapido
dotnet run --project benchmarks -c Release --no-build -- --filter "*" --inProcess --job short
```

Se alternan los tres casos del README con los datos preparados fuera del cronómetro. Motor calcula cada fila y suma su costo de consumo. Consolidar procesa las mismas entradas como elementos con GUID, valida identidad y oferta, agrupa y suma el costo de consumo consolidado. Son dos ensayos independientes. Sus controles coincidieron para los cuatro tamaños. El ensayo breve descarta tres calentamientos y ordena 21 tiempos. Se indican mediana y percentil 95 por rango más próximo (observación 20) en ms.

| Filas | Motor mediana | Motor p95 | Consolidar mediana | Consolidar p95 |
|---:|---:|---:|---:|---:|
| 100 | 0.0371 | 0.1401 | 0.1005 | 0.2054 |
| 1,000 | 0.4281 | 0.7750 | 1.5828 | 4.8033 |
| 10,000 | 6.2063 | 7.4493 | 17.9836 | 37.9772 |
| 100,000 | 39.8327 | 66.6480 | 70.3307 | 135.4879 |

## BenchmarkDotNet 0.15.8

16 casos ShortRun en el mismo proceso, un lanzamiento, tres iteraciones de calentamiento y tres medidas. Medias en milisegundos por lote. No comparar medias y medianas como si fueran la misma serie. Las columnas de área miden únicamente multiplicación, descuento y suma con datos ya convertidos.

| N | Motor | Consolidar | Área decimal | Área double | Bytes asignados al consolidar |
|---:|---:|---:|---:|---:|---:|
| 100 | 0.03159 | 0.04089 | 0.00427 | 0.000161 | 10,992 |
| 1,000 | 0.28515 | 0.33900 | 0.03982 | 0.001684 | 103,018 |
| 10,000 | 3.02918 | 6.37934 | 0.39891 | 0.018539 | 943,662 |
| 100,000 | 34.26119 | 58.21269 | 3.83705 | 0.158413 | 8,453,721 |

En el último lote la desviación estándar fue 3.03 ms para motor y 4.33 ms para consolidación. El intervalo de confianza de la serie corta es amplio. La suma de áreas en double dio 1653326.400000788 frente a 1653326.4 en decimal. Se conserva decimal para geometría, costos y compras. Antes de migrar geometría hay que ensayar conversiones y fronteras comerciales con planos variados.

## Comparación con Excel pendiente

En un equipo Windows de prueba con Excel de matrices dinámicas y el XLL de confianza compilado localmente, ejecutar el comando siguiente para Excel x64. Quitar 64 para x86. El ensayo crea otra instancia visible de Excel y un libro temporal que cierra sin guardar.

```powershell
dotnet run --project benchmarks -c Release --no-build -- --excel "src/Excel/bin/Release/net10.0-windows/publish/MetradoAbierto-AddIn64-packed.xll"
```

La herramienta mide escritura de entrada Value2, cálculo de MA_METRADO con derrame, cálculo de seis columnas de fórmulas nativas y lectura Value2 por separado. La transferencia propia del derrame está incluida en el tiempo de la UDF. Se comparan todas las celdas con tolerancia absoluta 1e-8 para estos ejemplos. Descartar la serie si no hay conciliación. Se desactiva la actualización visual dentro de la instancia de ensayo. No se han medido renderizado, apertura, recálculo incremental real ni actualización completa del libro. La CI sin Office no acredita esas pruebas.
