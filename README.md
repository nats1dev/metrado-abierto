# Metrado Abierto

Complemento para cuantificar materiales y estimar compras en Excel de escritorio para Windows. Versión 0.1 de desarrollo. Proyecto de código abierto con [licencia MIT](LICENSE).

## Probar sin instalar

Descarga [MetradoAbierto.html](https://github.com/nats1dev/metrado-abierto/raw/refs/heads/main/MetradoAbierto.html) y ábrelo en un navegador moderno. Funciona localmente. Introduce el lugar y el código del material, ajusta las medidas y agrega la partida al proyecto. Descarga el CSV antes de cerrar. Las mediciones se conservan solo en memoria. La vista previa calcula el material principal de cada elemento y emplea precios ficticios en quetzales.

## Complemento principal para Windows

El proyecto C# apunta a .NET 10 y Excel-DNA 1.9.0. Requiere Excel de escritorio con matrices dinámicas para el derrame automático, SDK de .NET 10 para compilar y el runtime .NET Desktop correspondiente a la arquitectura de Excel para ejecutar. Las funciones se diseñaron para trabajar en memoria sin COM. La compilación y la carga en Excel están pendientes de verificación.

En una terminal desde la raíz, con acceso a NuGet, ejecuta

```powershell
dotnet run --project tests/Pruebas/Pruebas.csproj -c Release
dotnet build src/Excel/MetradoAbierto.csproj -c Release
Get-ChildItem src/Excel/bin -Recurse -Filter *.xll
```

Elige el XLL empaquetado de la carpeta de publicación que coincida con Excel de 32 o 64 bits. Para una prueba abre ese archivo compilado localmente desde Excel. Para uso habitual, ve a Archivo → Opciones → Complementos → Administrar complementos de Excel → Ir → Examinar. Respeta las políticas de seguridad de Office y firma las versiones de distribución. Consulta [inicio de Excel-DNA](https://excel-dna.net/docs/getting-started/) e [instalación](https://excel-dna.net/docs/guides-basic/installing-your-add-in/).

### Primer ejemplo en Excel

Copia estas tres filas en A2:J4 de una hoja vacía. Adapta el separador decimal al de Excel. La columna H es un porcentaje de Excel. Usa 5% o 0.05 para indicar cinco por ciento. En la demostración HTML el campo acepta 5.

```text
MURO	4	2.4	0	0.4	0.2	0	5%	1	5
PISO	4	5	0	0	0	0	7%	1.44	100
LOSA	4	5	0	0	0	0.12	3%	0.5	1100
```

| Columnas | Datos |
|---|---|
| A–D | Tipo, largo en m, alto o ancho en m, descuento en m² |
| E–G | Largo y alto modulares en m para bloque, espesor en m para losa |
| H–J | Desperdicio, incremento comercial, precio por unidad de consumo |

En K2 escribe `=MA_METRADO(A2:J4)` y deja K2:P4 libre, fuera de tablas de Excel. Estos son los resultados esperados.

| Elemento | K área m² | L neto | M consumo | N compra individual | O costo consumo Q | P costo compra Q |
|---|---:|---:|---:|---:|---:|---:|
| Bloque, u | 9.60 | 120 | 126 | 126 | 630 | 630 |
| Piso, m² | 20 | 20 | 21.4 | 21.6 | 2140 | 2160 |
| Concreto, m³ | 20 | 2.4 | 2.472 | 2.5 | 2719.20 | 2750 |

Para dos consumos del mismo producto de 12.5 unidades en R2 y R3, escribe `=MA_COMPRA(R2:R3,1)`. El resultado esperado es 25. Adapta la coma entre argumentos a la configuración regional. Usa solo cantidades de un mismo producto, unidad, proveedor y condición comercial. Sumar las compras individuales puede inflar el pedido.

MA_METRADO devuelve un error por fila ante entradas fuera de rango y rechaza matrices de ancho distinto de diez. Los rangos deben contener números reales de Excel en los campos requeridos, con 0 en descuentos inexistentes. En MA_COMPRA se omiten las celdas vacías. No uses columnas completas. Por ahora, la agrupación automática por código se demuestra en el HTML. El XLL recibe rangos ya separados.

## Desarrollo

- `src/Motor` contiene el motor decimal independiente de Excel.
- `src/Excel` registra las funciones de hoja del complemento.
- `tests/Pruebas` comprueba casos conocidos y mide el motor C# sin Excel.
- [Ruta técnica](docs/RUTA.md) documenta observaciones, hipótesis, pruebas y etapas.
- `referencia/` conserva el prototipo JavaScript y un adaptador experimental para Office.js. Esta carpeta no es una dependencia del XLL. Con Node.js 22 o superior ejecuta `node referencia/tools/demo.cjs` y después `node --test referencia/tests/motor.test.cjs referencia/tests/panel.test.cjs`. La prueba de panel simula el DOM y Office. Los dos proyectos deben conservar los mismos casos de control.
- Para desarrollo opcional del adaptador Office.js, el servidor de referencia espera un certificado local de desarrollo ya configurado con [office-addin-dev-certs](https://github.com/OfficeDev/Office-Addin-Scripts/blob/master/packages/office-addin-dev-certs/README.md). Ejecuta `node referencia/tools/servidor.cjs` y usa [la carga manual del manifiesto de prueba](https://learn.microsoft.com/en-us/office/dev/add-ins/testing/sideload-office-add-ins-for-testing) con `referencia/manifest.xml`. El adaptador necesita Office.js de Microsoft y escribe valores fijos en dos hojas nuevas. Es opcional para la ruta de Windows.

## Límites

El código no dimensiona estructuras. Los cálculos de área presuponen geometría rectangular y descuentan vanos por su área. El bloque se calcula con la cara modular incluida la junta, el piso por superficie de caja y la losa con espesor uniforme. Faltan rendimientos de mortero y relleno, acero, mano de obra, impuestos, fletes y materiales auxiliares. Verifica los supuestos contra planos, fichas de producto y cotizaciones antes de emitir una compra. No incluyas presupuestos confidenciales en Git.
