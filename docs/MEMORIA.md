# Memoria de cálculo del material principal

El metrado corresponde a un elemento rectangular definido en planos. El usuario proporciona todas las dimensiones, la cotización por unidad de consumo y el incremento de venta. Los datos de ejemplo proceden de la demostración del repositorio y son ilustrativos. Ninguna cantidad constituye una recomendación de diseño.

## Contrato común

L y H son largo y alto o ancho, en metros positivos. D es el descuento conjunto en m², mayor o igual a cero y menor que L × H. A = L × H − D. Medir la unión de vanos una vez. No se resuelven solapes ni intersecciones. Dividir geometrías irregulares en rectángulos disjuntos. La merma w se especifica de 0 a 100 en la ventana y de 0 a 1 en la UDF. Este límite es una validación del MVP.

Para una cantidad teórica T, el consumo C = T × (1 + w). El paso s es positivo y el precio p por unidad es no negativo. Para ofertas idénticas, sumar los consumos antes de determinar lotes enteros K = techo(ΣC / s). Comprar B = K × s. Excedente B − ΣC. Su reutilización depende de las condiciones de obra. No se presume que los cortes sean recuperables.

Costo teórico = ΣT × p. Costo con merma = ΣC × p. Desembolso de compra = B × p. El precio de una caja debe dividirse por su cobertura antes de ingresarse. No se incluyen flete, impuestos ni indirectos. Los decimales visibles son de presentación. Los valores de Excel se transfieren como double y las magnitudes de entrada se comprueban al convertir de vuelta a decimal.

## Muro de block

Se divide el área neta por la cara modular incluida la junta, sin volver a sumar el mortero. El módulo a × b se expresa en metros positivos. T = A / (a × b), en unidades. El paso debe ser entero. El motor acumula Σ[A × (1 + w)] antes de dividir por el módulo común para limitar el error de las fracciones periódicas. El redondeo se resuelve con el resto respecto de s × a × b.

Para 4 × 2.40, D = 0, a = 0.40, b = 0.20 y w = 0.05, A = 9.60 m², T = 120, C = 126 y B = 126 para s = 1. A Q5/u son Q600 netos y Q630 de compra. Con vano de 1.80 m² quedan 7.80 m², 97.5 u teóricas, 102.375 u con merma y 103 u compradas. Dos superficies de 1 m² sin merma consumen 12.5 u cada una y se adquieren 25, no 26. No incluye mortero, refuerzo, relleno ni modulación de cortes.

## Concreto

Volumen del prisma T = A × e, en m³. El espesor e es uniforme y positivo en metros. El descuento atraviesa todo el espesor. Para 4 × 5, D = 0, e = 0.12 y w = 0.03, A = 20 m², T = 2.4 m³ y C = 2.472 m³. Si s = 0.5, K = 5 y B = 2.5 m³. A Q1,100/m³ se obtienen Q2,640 netos, Q2,719.20 con merma y Q2,750 de compra. No incluye dosificación ni resistencia.

## Piso cerámico

T = A, en m². El paso es la cobertura declarada por caja, en m²/caja. El usuario estima los cortes en w. Para 4 × 5, D = 0 y w = 0.07, T = 20 m² y C = 21.4 m². Si s = 1.44, K = 15 cajas y B = 21.6 m². Excedente = 0.2 m². A Q100/m² son Q2,000 netos, Q2,140 con merma y Q2,160 de compra. No incluye adhesivo, boquilla ni optimización del patrón.

## Correspondencia

[Calculo.cs](../src/Motor/Calculo.cs) implementa las tres geometrías. [Proyecto.cs](../src/Motor/Proyecto.cs) identifica ofertas y consolida. [Pruebas](../tests/Pruebas/Program.cs) contrasta los controles, límites, fracciones y múltiplos. [Adaptador](../tests/Adaptador/Program.cs) contrasta las 18 salidas de los tres ejemplos con los valores manuales, el aislamiento de errores y la lectura y escritura simuladas.
