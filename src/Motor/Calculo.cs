namespace MetradoAbierto;

public enum Tipo { Muro, Piso, Losa }

// Las dimensiones están en metros. Merma se recibe como fracción (5% = 0.05).
public readonly record struct Entrada(Tipo Tipo, decimal Largo, decimal Alto, decimal Descuento,
    decimal ModuloL, decimal ModuloH, decimal Espesor, decimal Merma, decimal Paso, decimal Precio);
public readonly record struct Resultado(decimal Area, decimal Neto, decimal Consumo,
    decimal Compra, decimal CostoConsumo, decimal CostoCompra);

public static class Calculo
{
    public static decimal Comprar(decimal consumo, decimal paso)
    {
        if (consumo < 0 || paso <= 0) throw new ArgumentOutOfRangeException();
        return decimal.Ceiling(consumo / paso) * paso;
    }

    public static Resultado Medir(in Entrada p)
    {
        if (p.Largo <= 0 || p.Alto <= 0 || p.Descuento < 0 || p.Precio < 0 ||
            p.Merma is < 0 or > 1 || p.Paso <= 0)
            throw new ArgumentOutOfRangeException(nameof(p));
        decimal area = p.Largo * p.Alto - p.Descuento;
        if (area <= 0) throw new ArgumentOutOfRangeException(nameof(p.Descuento));
        decimal neto = p.Tipo switch
        {
            Tipo.Muro when p.ModuloL > 0 && p.ModuloH > 0 && p.Paso == decimal.Truncate(p.Paso)
                => area / (p.ModuloL * p.ModuloH),
            Tipo.Piso => area,
            Tipo.Losa when p.Espesor > 0 => area * p.Espesor,
            _ => throw new ArgumentException("Revisa el tipo y sus dimensiones.")
        };
        decimal consumo = neto * (1 + p.Merma);
        decimal compra = Comprar(consumo, p.Paso);
        return new(area, neto, consumo, compra, consumo * p.Precio, compra * p.Precio);
    }
}
