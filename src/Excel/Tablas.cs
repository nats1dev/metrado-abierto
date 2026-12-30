namespace MetradoAbierto;

// Contrato de columnas del libro v1. Solo datos internos tipados, sin llamadas a Office.
internal static class Tablas
{
    internal const string Config = "MA_Proyecto", Catalogo = "MA_Catalogo",
        Detalle = "MA_Detalle", Compra = "MA_Compra";

    internal static readonly string[] Oferta =
        ["Código", "Tipo", "Proveedor", "Revisión", "Paso", "Precio/unidad", "Módulo L m", "Módulo H m"];
    internal static readonly Dictionary<string,string[]> Columnas = new()
    {
        [Config] = ["Proyecto", "Empresa", "Moneda", "Sistema", "Formato"],
        [Catalogo] = Oferta,
        [Detalle] = ["ID", "Lugar", "Renglón", .. Oferta, "Largo m", "Alto o ancho m",
            "Descuento m²", "Espesor m", "Merma", "Área m²", "Unidad", "Neto", "Consumo",
            "Costo neto", "Costo consumo"],
        [Compra] = [.. Oferta, "Unidad", "Neto", "Consumo", "Lotes", "Compra", "Excedente",
            "Costo neto", "Costo consumo", "Costo compra", "Moneda"]
    };

    internal static object[,] Matriz(string nombre, IEnumerable<object[]> datos, int minimo = 0)
    {
        var titulos = Columnas[nombre];
        var filas = datos.ToArray();
        var tabla = new object[Math.Max(minimo,filas.Length+1),titulos.Length];
        for (int j=0;j<titulos.Length;j++) tabla[0,j] = titulos[j];
        for (int i=0;i<filas.Length;i++)
        {
            if (filas[i].Length != titulos.Length) throw new ArgumentException("Fila incompleta.");
            for (int j=0;j<titulos.Length;j++) tabla[i+1,j] = filas[i][j];
        }
        return tabla;
    }

    internal static object[] Ficha(Material m) =>
        [m.Codigo, m.Tipo.ToString(), m.Proveedor, m.Revision, Exacto(m.Paso),
            Exacto(m.Precio), Exacto(m.ModuloL), Exacto(m.ModuloH)];

    // Las entradas deben sobrevivir a Value2. Los resultados de presentación se recalculan.
    internal static double Exacto(decimal n)
    {
        double d = (double)n;
        if ((decimal)d != n) throw new ArgumentException("Usa hasta 15 cifras significativas por entrada.");
        return d;
    }

    internal static object[] Fila(Elemento e)
    {
        var r = e.Medir();
        return [e.Id.ToString(), e.Lugar, e.Renglon, .. Ficha(e.Material), Exacto(e.Largo),
            Exacto(e.Alto), Exacto(e.Descuento), Exacto(e.Espesor), Exacto(e.Merma),
            (double)r.Area, e.Material.Unidad, (double)r.Neto, (double)r.Consumo,
            (double)(r.Neto * e.Material.Precio), (double)r.CostoConsumo];
    }

    internal static object[] Resumen(Pedido p, string moneda) =>
        [.. Ficha(p.Material), p.Material.Unidad, (double)p.Totales.Neto, (double)p.Totales.Consumo,
            (double)p.Lotes, (double)p.Totales.Compra, (double)p.Excedente, (double)p.CostoNeto,
            (double)p.Totales.CostoConsumo, (double)p.Totales.CostoCompra, moneda];

    // Value2 puede devolver SafeArrays con índice inicial 1. Las pruebas también usan 0.
    internal static IEnumerable<object[]> Leer(string nombre, object[,] tabla)
    {
        var cab = Columnas[nombre];
        int y=tabla.GetLowerBound(0), x=tabla.GetLowerBound(1);
        if (tabla.GetLength(1)!=cab.Length || tabla.GetLength(0)==0 ||
            cab.Where((c,j)=>!Equals(tabla[y,x+j],c)).Any())
            throw new ArgumentException($"Revisa los encabezados de {nombre}.");
        for (int i=y+1;i<=tabla.GetUpperBound(0);i++)
        {
            var fila = new object[cab.Length];
            for (int j=0;j<fila.Length;j++) fila[j]=tabla[i,x+j];
            if (fila.Any(c=>c!=null)) yield return fila;
        }
    }

    private static decimal Numero(object v) => v is double d && double.IsFinite(d) &&
        (d == 0 || (decimal)d != 0) ? (decimal)d : throw new ArgumentException("Se esperaba un número de Excel.");

    internal static string Cadena(object v)
    {
        if (v is not string s) throw new ArgumentException("Se esperaba texto. Usa formato Texto para códigos numéricos.");
        Texto.Validar(s);
        return s;
    }

    internal static Material MaterialDe(object[] f, int j=0)
    {
        var tipo = Cadena(f[j+1]).ToUpperInvariant() switch
        {
            "MURO"=>Tipo.Muro, "PISO"=>Tipo.Piso, "LOSA" or "CONCRETO"=>Tipo.Losa,
            _=>throw new ArgumentException("Usa Muro, Piso o Losa en el catálogo.")
        };
        var m = new Material(Cadena(f[j]), tipo, Cadena(f[j+2]), Cadena(f[j+3]),
            Numero(f[j+4]), Numero(f[j+5]), Numero(f[j+6]), Numero(f[j+7]));
        m.Validar();
        return m;
    }

    internal static Elemento ElementoDe(object[] f) =>
        new(Guid.Parse(Cadena(f[0])), Cadena(f[1]), Cadena(f[2]), MaterialDe(f,3),
            Numero(f[11]), Numero(f[12]), Numero(f[13]), Numero(f[14]), Numero(f[15]));
}
