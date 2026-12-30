using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using MetradoAbierto;
using System.Diagnostics;
using System.Runtime.InteropServices;

if (args is ["--excel", var ruta])
{
    if (!OperatingSystem.IsWindows()) throw new PlatformNotSupportedException("Se requiere Excel en Windows.");
    ExcelReal.Ejecutar(ruta);
    return;
}

if (!args.Contains("--rapido"))
{
    BenchmarkSwitcher.FromAssembly(typeof(Lotes).Assembly).Run(args);
    return;
}
Console.WriteLine($"{RuntimeInformation.FrameworkDescription} {RuntimeInformation.OSDescription} {RuntimeInformation.ProcessArchitecture}");
foreach (int n in new[] { 100, 1000, 10000, 100000 })
{
    var lote = new Lotes { N = n };
    lote.Iniciar();
    Medir(n,"motor", lote.Motor);
    Medir(n,"consolidar", lote.Consolidar);
    Medir(n,"área decimal", lote.AreaDecimal);
    Medir(n,"área double", lote.AreaDouble);
}
static void Medir<T>(int n, string nombre, Func<T> trabajo)
{
    var tiempos = new double[21];
    T control = trabajo();
    for (int i = -2; i < tiempos.Length; i++)
    {
        long inicio = Stopwatch.GetTimestamp();
        T resultado = trabajo();
        var ms = Stopwatch.GetElapsedTime(inicio).TotalMilliseconds;
        if (!EqualityComparer<T>.Default.Equals(control,resultado)) throw new Exception("Control inestable");
        if (i >= 0) tiempos[i] = ms;
    }
    Array.Sort(tiempos);
    Console.WriteLine($"{n} {nombre}: {tiempos[10]:F4} / {tiempos[19]:F4} ms; control={control}");
}

[MemoryDiagnoser]
public class Lotes
{
    [Params(100, 1000, 10000, 100000)] public int N { get; set; }
    private Entrada[] entradas;
    private Elemento[] filas;
    private (double L, double H, double D)[] dimensiones;
    private (decimal L, decimal H, decimal D)[] medidas;

    [GlobalSetup]
    public void Iniciar()
    {
        var muro = new Material("B",Tipo.Muro,"A","1",1,5,.4m,.2m);
        var piso = new Material("P",Tipo.Piso,"A","1",1.44m,100);
        var losa = new Material("C",Tipo.Losa,"A","1",.5m,1100);
        filas = Enumerable.Range(0,N).Select(i => (i%3) switch
        {
            0 => new Elemento(Guid.NewGuid(),"Lugar","M",muro,4,2.4m,0,0,.05m),
            1 => new Elemento(Guid.NewGuid(),"Lugar","P",piso,4,5,0,0,.07m),
            _ => new Elemento(Guid.NewGuid(),"Lugar","C",losa,4,5,0,.12m,.03m)
        }).ToArray();
        entradas = filas.Select(x=>x.Datos).ToArray();
        medidas = entradas.Select(x=>(x.Largo,x.Alto,x.Descuento)).ToArray();
        dimensiones = entradas.Select(x=>((double)x.Largo,(double)x.Alto,(double)x.Descuento)).ToArray();
        if (Motor()!=Consolidar() || Math.Abs((double)AreaDecimal()-AreaDouble())>1e-4)
            throw new Exception("Divergencia en datos de control");
    }

    [Benchmark] public decimal Motor()
    {
        decimal total = 0;
        foreach (ref readonly var e in entradas.AsSpan()) total += Calculo.Medir(e).CostoConsumo;
        return total;
    }
    [Benchmark] public decimal Consolidar() => Proyecto.Consolidar(filas).Sum(x=>x.Totales.CostoConsumo);
    [Benchmark] public decimal AreaDecimal()
    {
        decimal total = 0;
        foreach (var d in medidas) total += d.L*d.H-d.D;
        return total;
    }
    [Benchmark] public double AreaDouble()
    {
        double total = 0;
        foreach (var d in dimensiones) total += d.L*d.H-d.D;
        return total;
    }
}
