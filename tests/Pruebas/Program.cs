using MetradoAbierto;

var muro = new Entrada(Tipo.Muro,4,2.4m,0,.4m,.2m,0,.05m,1,.8m);
var piso = new Entrada(Tipo.Piso,4,5,0,0,0,0,.07m,1.44m,100);
var losa = new Entrada(Tipo.Losa,4,5,0,0,0,.12m,.03m,.5m,1100);
static void Igual(decimal x, decimal esperado)
{
    if(x!=esperado) throw new Exception($"Esperado {esperado}, obtenido {x}");
}
var r = Calculo.Medir(muro);
Igual(r.Area,9.6m); Igual(r.Neto,120); Igual(r.Consumo,126); Igual(r.CostoConsumo,100.8m);
Igual(Calculo.Medir(muro with {Descuento=1.8m}).Compra,103);
Igual(Calculo.Medir(piso).Compra,21.6m);
Igual(Calculo.Medir(losa).Consumo,2.472m);
Igual(Calculo.Comprar(12.5m+12.5m,1),25);
Igual(Calculo.Comprar(4.5m,.5m),4.5m);
Igual(Calculo.Comprar(4.50001m,.5m),5);
foreach (var mal in new[]{muro with {Descuento=9.6m},muro with {ModuloH=0},piso with {Paso=0}})
{
    try { Calculo.Medir(mal); throw new Exception("Se aceptó un dato inválido"); }
    catch (ArgumentException) { }
}

static void Rechazar(Action accion)
{
    try { accion(); }
    catch (ArgumentException) { return; }
    throw new Exception("Se aceptó una entrada no válida");
}
foreach (var dato in new[] { muro with { Precio = -1 }, muro with { Merma = 1.01m },
    muro with { Merma = -.1m }, muro with { Paso = .5m }, losa with { Espesor = 0 },
    piso with { Largo = 0 }, piso with { Descuento = -1 }, piso with { Tipo = (Tipo)99 } })
    Rechazar(() => Calculo.Medir(dato));

Igual(Calculo.Comprar(4.500000000000000000000000001m, .5m), 5);
Igual(Calculo.Comprar(0, 1), 0);
Igual(Calculo.Medir(piso).CostoCompra,2160);
Igual(Calculo.Medir(losa).CostoConsumo,2719.2m);
Igual(Calculo.Medir(losa).CostoCompra,2750);
Igual(Calculo.Medir(muro with {Merma=1}).Consumo,240);
var block = new Material("BL", Tipo.Muro, "A", "r1", 1, 5, .4m, .2m);
var a = new Elemento(Guid.NewGuid(), "Torre A / N1", "M-01", block, 1, 1, 0, 0, 0);
var b = a with { Id = Guid.NewGuid(), Lugar = "Torre B / N2" };
var pedido = Proyecto.Consolidar([a,b]).Single();
Igual(pedido.Totales.Compra,25);
Igual(pedido.Totales.CostoCompra,125);
Igual(pedido.Excedente,0);
Igual(a.Medir().Compra+b.Medir().Compra,26);
Rechazar(() => Proyecto.Consolidar([a,a]));
Rechazar(() => (a with { Id = Guid.Empty }).Medir());
Rechazar(() => (a with { Lugar = "=B1" }).Medir());
Rechazar(() => (block with { Codigo = " " }).Validar());
foreach (var material in new[] { block with { Codigo="B" }, block with { Proveedor="B" },
    block with { Precio=6 }, block with { Revision="r2" }, block with { Paso=4 },
    block with { ModuloH=.1m } })
    Igual(Proyecto.Consolidar([a,b with { Material=material }]).Length,2);

var tercios = a with { Material = block with { ModuloL=.3m, ModuloH=.1m }, Largo=.2m, Alto=.1m };
Igual(Proyecto.Consolidar(Enumerable.Range(0,3).Select(i =>
    tercios with { Id=Guid.NewGuid() })).Single().Totales.Compra,2);
var caja = new Material("P", Tipo.Piso, "B", "r1", 1.44m, 100);
var ceramica = a with { Material=caja, Largo=4, Alto=5, Merma=.07m };
var pedidoPiso = Proyecto.Consolidar([ceramica]).Single();
Igual(pedidoPiso.Lotes,15);
Igual(pedidoPiso.Excedente,.2m);
Igual(pedidoPiso.CostoNeto,2000);
for (int i=1;i<=1000;i++)
{
    decimal paso = i%19 * .01m + .01m, cantidad = i * .12345m;
    decimal compra = Calculo.Comprar(cantidad, paso);
    if (compra < cantidad || compra >= cantidad+paso || compra%paso != 0)
        throw new Exception("Redondeo comercial inválido");
}
Console.WriteLine("Motor, límites, precisión y consolidación correctos.");
