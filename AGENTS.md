# Metrado Abierto

Trabaja en español. Este repositorio público MIT contiene un complemento de cuantificación para Excel de Windows. Cuantifica planos definidos. El diseño estructural requiere otro alcance y validación.

## Al retomar
1. Comprueba estado, rama, remotos y últimos commits. Lee README, ROADMAP, docs/ESTADO_PROYECTO, docs/RUTA y las memorias afectadas.
2. Conserva las modificaciones del usuario. Parte del hito verificado más reciente. Usa rama para cambios importantes, commits acotados y comprobación del SHA remoto tras publicar. Nunca fuerces un push ni subas secretos, libros de clientes, certificados o binarios al historial.
3. Reproduce las pruebas base y registra fallos antes de cambiar código. Define ejemplos manuales y criterios de aceptación. Investiga solo comportamientos públicos o autorizados de terceros. Cita origen y edición de normas y fichas antes de usar factores.

## Implementación
- Motor puro en src/Motor. Sin archivos, COM, interfaz, red ni estado mutable global. Agrega proyectos solo al existir una responsabilidad comprobable. Mantén la interfaz española y el uso sin conexión.
- Conserva las UDF matriciales y el contrato de columnas. No uses COM dentro de UDF ni volatilidad innecesaria. Accede al libro desde comandos de cinta en el hilo principal con matrices Value2 y validación previa. Versiona y prueba cualquier migración.
- Mantén dimensiones, unidades, merma, presentación, revisión y precios explícitos. Separa neto, consumo, compra, excedente e importes. Agrupa ofertas compatibles antes del redondeo. Evita duplicar IDs o descuentos. Usa decimal salvo evidencia documentada de precisión equivalente.
- Por calculadora documenta ecuación, hipótesis, límites, ejemplo manual y pruebas de regresión. Distingue ejemplos de parámetros técnicos comprobados. Conserva la demostración JS como referencia independiente.

## Verificación y entrega
Ejecuta los comandos de README en Release, las dos suites de C# y las pruebas de Node. Ejecuta los benchmarks al cambiar las rutas de cálculo. Revisa los dos XLL empaquetados y el estado de Actions. En Windows ejecuta docs/PRUEBA_EXCEL.md. Nunca confundas una simulación con la ejecución en Excel.
Actualiza README, CHANGELOG, ROADMAP y docs/ESTADO_PROYECTO en cada hito con versiones, resultados, límites y siguiente prueba. Distribuye ejecutables por artefactos y conserva la licencia.
