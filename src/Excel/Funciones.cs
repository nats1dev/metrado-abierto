using ExcelDna.Integration;
namespace MetradoAbierto;

public static class Funciones
{
    // Sin COM, escritura de celdas, archivos ni estado global.
    [ExcelFunction(Name="MA_METRADO", Category="Metrado Abierto", IsThreadSafe=true,
        Description="Rango de 10 columnas. Devuelve área, neto, consumo, compra individual y dos costos.")]
    public static object Metrado(object[,] datos)
    {
        if (datos.GetLength(1) != 10) return ExcelError.ExcelErrorValue;
        int n = datos.GetLength(0);
        object[,] salida = new object[n, 6];
        for (int i = 0; i < n; i++)
        {
            try
            {
                Tipo tipo = (datos[i, 0] as string)?.Trim().ToUpperInvariant() switch
                {
                    "MURO" => Tipo.Muro, "PISO" => Tipo.Piso, "LOSA" or "CONCRETO" => Tipo.Losa,
                    _ => throw new ArgumentException()
                };
                decimal Leer(int j) => datos[i,j] is double d && double.IsFinite(d)
                    ? (decimal)d : throw new ArgumentException();
                var p = new Entrada(tipo, Leer(1), Leer(2), Leer(3),
                    tipo == Tipo.Muro ? Leer(4) : 0, tipo == Tipo.Muro ? Leer(5) : 0,
                    tipo == Tipo.Losa ? Leer(6) : 0, Leer(7), Leer(8), Leer(9));
                var r = Calculo.Medir(p);
                salida[i,0] = (double)r.Area;
                salida[i,1] = (double)r.Neto;
                salida[i,2] = (double)r.Consumo;
                salida[i,3] = (double)r.Compra;
                salida[i,4] = (double)r.CostoConsumo;
                salida[i,5] = (double)r.CostoCompra;
            }
            catch (Exception ex) when (ex is ArgumentException or ArithmeticException)
            {
                for (int j=0; j<6; j++) salida[i,j] = ExcelError.ExcelErrorNum;
            }
        }
        return salida;
    }

    [ExcelFunction(Name="MA_COMPRA", Category="Metrado Abierto", IsThreadSafe=true,
        Description="Suma consumos del mismo producto y redondea al paso de venta una sola vez.")]
    public static object Compra(object[,] consumos, double paso)
    {
        try
        {
            decimal suma=0;
            foreach (object celda in consumos)
            {
                if (celda is ExcelEmpty) continue;
                if (celda is not double d || !double.IsFinite(d) || d < 0)
                    return ExcelError.ExcelErrorValue;
                suma += (decimal)d;
            }
            return (double)Calculo.Comprar(suma, (decimal)paso);
        }
        catch (Exception ex) when (ex is ArgumentException or ArithmeticException)
        {
            return ExcelError.ExcelErrorNum;
        }
    }
}
