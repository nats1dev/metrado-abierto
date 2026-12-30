using System.Diagnostics;
using System.Runtime.Versioning;

// Ensayo opcional en una instancia propia de Excel. Requiere matrices dinámicas.
[SupportedOSPlatform("windows")]
internal static class ExcelReal
{
    internal static void Ejecutar(string ruta)
    {
        var archivo=Path.GetFullPath(ruta);
        if (!File.Exists(archivo) || !archivo.EndsWith(".xll",StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Especifica el XLL compilado localmente.");
        var tipo=Type.GetTypeFromProgID("Excel.Application",throwOnError:true);
        dynamic app=Activator.CreateInstance(tipo);
        try
        {
            Console.WriteLine($"Excel {app.Version} / {app.Build}, {Environment.ProcessorCount} procesadores lógicos");
            app.Visible=true;
            dynamic libro=app.Workbooks.Add();
            try
            {
                if (!(bool)app.RegisterXLL(archivo)) throw new Exception("Excel rechazó el XLL.");
                app.Calculation=-4135; // xlCalculationManual
                app.ScreenUpdating=false;
                foreach (int n in new[]{100,1000,10000,100000}) Ensayo(libro.Worksheets[1],n);
            }
            finally { libro.Close(false); }
        }
        finally { app.Quit(); }
    }

    private static void Ensayo(dynamic hoja, int n)
    {
        hoja.UsedRange.ClearContents();
        var datos=new object[n,10];
        object[][] casos=[
            ["MURO",4d,2.4,0d,.4,.2,0d,.05,1d,5d],
            ["PISO",4d,5d,0d,0d,0d,0d,.07,1.44,100d],
            ["LOSA",4d,5d,0d,0d,0d,.12,.03,.5,1100d]];
        for(int i=0;i<n;i++) for(int j=0;j<10;j++) datos[i,j]=casos[i%3][j];
        dynamic entrada=hoja.Range[$"A1:J{n}"], ancla=hoja.Range["K1"], nativas=hoja.Range[$"Q1:V{n}"];
        Console.WriteLine($"N = {n}");
        Tiempo("Entrada Value2",()=>entrada.Value2=datos);
        ancla.Formula2=$"=MA_METRADO(A1:J{n})";
        string[] formulas=["=B1*C1-D1","=IF(A1=\"MURO\",Q1/(E1*F1),IF(A1=\"PISO\",Q1,Q1*G1))",
            "=R1*(1+H1)","=ROUNDUP(S1/I1,0)*I1","=S1*J1","=T1*J1"];
        for(int j=0;j<6;j++) hoja.Cells[1,17+j].Formula2=formulas[j];
        nativas.FillDown();
        Tiempo("Cálculo XLL y derrame",()=>ancla.Calculate());
        Tiempo("Cálculo nativo",()=>nativas.Calculate());
        dynamic resultado=hoja.Range[$"K1:P{n}"];
        object[,] salida=null;
        Tiempo("Salida Value2",()=>salida=(object[,])resultado.Value2);
        object[,] control=(object[,])nativas.Value2;
        for(int i=1;i<=n;i++) for(int j=1;j<=6;j++)
            if (salida[i,j] is not double a || control[i,j] is not double b || Math.Abs(a-b)>1e-8)
                throw new Exception($"Diferencia en fila {i}, resultado {j}. No aceptar estos tiempos.");
        Console.WriteLine("Seis columnas conciliadas.");
    }

    private static void Tiempo(string nombre, Action ejecutar)
    {
        var ms=new double[21];
        for(int i=-3;i<ms.Length;i++)
        {
            long t=Stopwatch.GetTimestamp();
            ejecutar();
            if (i>=0) ms[i]=Stopwatch.GetElapsedTime(t).TotalMilliseconds;
        }
        Array.Sort(ms);
        Console.WriteLine($"{nombre}: mediana {ms[10]:F4}, p95 {ms[19]:F4} ms");
    }
}
