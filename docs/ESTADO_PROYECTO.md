# Estado del proyecto · 30 de diciembre de 2026

**Último hito** 0.2.0-preview.1 en feat/mvp-excel, a partir de main 9e0530d. Sin versión estable ni firma. El código de la interfaz está en 5beb907 y el comparador opcional de Excel en 6fcdcc6. Al reanudar, revisar los commits posteriores y [Actions](https://github.com/nats1dev/metrado-abierto/actions/workflows/windows.yml).

## Evidencia

| Nivel | Estado |
|---|---|
| Implementado | Motor, UDF, cinta METRADO, WPF, proyecto SI con moneda configurable, catálogo, instantáneas, detalle con ID y resumen consolidado. |
| Compilado | Solución Release con .NET SDK 10.0.405, Excel-DNA 1.9.0 y destino Windows desde Linux. Cero advertencias y errores. XLL PE x86 y x64 con xlAutoOpen y xlAutoClose. Se extrajeron las DLL empaquetadas y coincidieron con los ensamblados compilados. |
| Probado localmente | 12/12 Node. Suites Pruebas y Adaptador correctas, incluidos 1,000 controles de múltiplos, memoria manual, errores por fila, matrices con base uno, XML y edición simulada con fallo de escritura. |
| Medido | 16 ensayos BenchmarkDotNet y serie de 21 muestras para 100, 1,000, 10,000 y 100,000 entradas. A 100,000 las medianas breves son 39.83 ms de motor y 70.33 ms de consolidación independiente. [Resultados completos](RENDIMIENTO.md). |
| Windows | Flujo configurado. Las ejecuciones consultadas seguían en cola sin runner asignado. Confirmar en GitHub antes de declarar este nivel superado. |
| Excel real | Pendientes carga, registro de la cinta, ventanas, interacción COM, reapertura y rendimiento contra fórmulas. |

## Próxima tarea

Revisar el último job Windows XLL y su artefacto. Ejecutar [la guía de aceptación](PRUEBA_EXCEL.md) en un libro vacío con Excel x64 y después x86. Registrar versiones, resultados y discrepancias. Si hay bloqueo empresarial, usar compilación local autorizada o firma. No omitir controles. Evitar declarar 0.2 estable antes de estas pruebas.

## Decisiones y deuda

Se mantienen decimal y WPF hasta contrastar precisión, compatibilidad, DPI y accesibilidad. La interfaz escribe valores, conserva una oferta por elemento y asume una moneda por libro. Solo el lugar y renglón identifican la ubicación. No hay árbol completo, multiusuario, migración, mezcla de monedas, materiales auxiliares, despiece, APU ni PDF. Las cuatro hojas MA son reservadas. El libro se recorre para consolidar y comprobar IDs, sin caché. La recuperación de valores es de mejor esfuerzo. Medir memoria de Excel x86, renderizado y cambios incrementales antes de introducir índices persistentes o SQLite. Ver [auditoría](AUDITORIA.md), [memoria](MEMORIA.md) y [hoja de ruta](../ROADMAP.md).
