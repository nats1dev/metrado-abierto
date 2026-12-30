using MetradoAbierto;
using System.Diagnostics;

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
Console.WriteLine("Pruebas del motor correctas.");
var casos=new[]{muro,piso,losa};
foreach (int n in new[]{1000,10000,100000})
{
    var tiempos=new List<double>();
    decimal control=0;
    for(int j=0;j<24;j++)
    {
        control=0;
        var reloj=Stopwatch.StartNew();
        for(int i=0;i<n;i++) control+=Calculo.Medir(casos[i%3]).CostoConsumo;
        reloj.Stop();
        if(j>=3) tiempos.Add(reloj.Elapsed.TotalMilliseconds);
    }
    tiempos.Sort();
    Console.WriteLine($"{n} filas, mediana {tiempos[10]:F3} ms, p95 {tiempos[19]:F3} ms, control {control}");
}
