# Primera prueba en Excel de escritorio para Windows

Versión 0.2.0-preview.1. Paquetes de prueba sin firma. Conserva tus libros de producción cerrados y usa un libro vacío. Los comandos escriben valores y Excel puede perder el historial de deshacer. No hay macros VBA.

## Carga temporal

1. En Archivo → Cuenta → Acerca de Excel anota versión, compilación y arquitectura. Para Excel de 64 bits usa MetradoAbierto-AddIn64-packed.xll. Para Excel de 32 bits usa MetradoAbierto-AddIn-packed.xll. Carga solo uno.
2. Instala [.NET 10 Desktop Runtime para Windows](https://dotnet.microsoft.com/es-es/download/dotnet/10.0) de la arquitectura de Excel. Para ejecutar basta el runtime. El SDK sirve para compilar.
3. Extrae el ZIP. Verifica el origen y compara el resultado de Get-FileHash con SHA256SUMS.txt. Un hash comprueba integridad, no sustituye una firma. Si Office bloquea el complemento, respeta la política del equipo, consulta [Microsoft](https://support.microsoft.com/es-es/excel/excel-is-blocking-untrusted-xll-add-ins-by-default) o compila localmente desde el código revisado. No desactives las protecciones globales.
4. Abre el XLL desde Excel para esa sesión. Verifica que aparece METRADO. Para conservarlo tras la prueba usa Archivo → Opciones → Complementos → Administrar complementos de Excel → Ir → Examinar. Para retirarlo, desmarca el complemento y reinicia Excel.

## Ensayo de aceptación

1. En un libro vacío pulsa METRADO → Nuevo proyecto. Deben aparecer MA_Proyecto, MA_Catalogo, MA_Detalle y MA_Compra. Repetir el comando debe rechazar la colisión. En el proyecto conserva GTQ, SI y MA-1. Los datos precargados son ficticios.
2. En Muro de block elige BL-DEMO. Indica lugar Torre A / N1, renglón M-01, largo 4, alto 2.4, descuento 0 y desperdicio 5. Verifica 9.60 m², 120 unidades netas y 126 con merma. Inserta. En el formulario usa punto o coma decimal sin miles.
3. En Piso cerámico usa PIS-DEMO, 4 × 5 m, descuento 0 y 7%. Deben resultar 21.4 m², 15 cajas y 21.6 m² de compra. En Volumen de concreto usa CON-DEMO, 4 × 5 × 0.12 m, descuento 0 y 3%. Verifica 2.472 m³ de consumo y 2.5 m³ de compra. Completa lugar y renglón en ambos.
4. Pulsa Recalcular y ver compra. La columna Q de MA_Compra debe contener Q630, Q2,160 y Q2,750, que suman Q5,540. La columna P debe sumar Q5,489.20. No sumes cantidades de distintas unidades.
5. En MA_Detalle selecciona el muro y edítalo a 1 × 1 m sin merma. Su ID debe persistir. Duplica para otra torre. El ID debe cambiar. Verifica compra conjunta de 25 bloques. Elimina la copia y verifica 13. Cancela otra alta y confirma que no apareció una fila.
6. Cambia el precio del catálogo y su revisión. Recalcular debe conservar el costo anterior. Edita un elemento y selecciona la nueva oferta para aplicar el cambio. Guarda como .xlsx, cierra, vuelve a cargar el XLL, abre el libro y repite el recálculo.
7. En una hoja aparte con matrices dinámicas sigue el ejemplo A2:J4 del README. Cambia un descuento a un área excesiva y verifica que solo falle esa fila. Prueba MA_COMPRA con 12.5 y 12.5 para paso 1.

Registra la arquitectura, versión de Excel y del runtime, paso, esperado, observado y mensaje exacto. No compartas libros ni capturas con información privada. Estos pasos quedan pendientes hasta ejecutarlos realmente en Windows.
