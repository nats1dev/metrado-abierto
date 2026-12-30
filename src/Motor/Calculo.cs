namespace MetradoAbierto;

public enum Tipo { Muro, Piso, Losa }

// Metros y fracción de merma (5% = 0.05). El precio se refiere a la unidad de consumo.
public readonly record struct Entrada(Tipo Tipo, decimal Largo, decimal Alto, decimal Descuento,
    decimal ModuloL, decimal ModuloH, decimal Espesor, decimal Merma, decimal Paso, decimal Precio);
public readonly record struct Resultado(decimal Area, decimal Neto, decimal Consumo,
    decimal Compra, decimal CostoConsumo, decimal CostoCompra);

// Para muros se conserva el numerador hasta consolidar. Tres veces 2/3 no deben pedir 3 bloques.
internal readonly record struct BaseMedida(decimal Area, decimal Numerador, decimal Divisor, decimal ConMerma)
{
    internal Resultado Resolver(decimal paso, decimal precio)
    {
        decimal consumo = ConMerma / Divisor;
        decimal compra = Calculo.Comprar(ConMerma, paso * Divisor) / Divisor;
        if (consumo <= 0 || compra < consumo) throw new ArithmeticException("Precisión insuficiente.");
        return new(Area, Numerador / Divisor, consumo, compra, consumo * precio, compra * precio);
    }
}

public static class Calculo
{
    public static decimal Comprar(decimal consumo, decimal paso)
    {
        if (consumo < 0 || paso <= 0) throw new ArgumentOutOfRangeException(nameof(paso));
        decimal resto = consumo % paso;
        if (resto == 0) return consumo;
        decimal compra = consumo - resto + paso;
        if (compra <= consumo || compra % paso != 0) throw new ArithmeticException("Precisión insuficiente.");
        return compra;
    }

    internal static BaseMedida Preparar(in Entrada p)
    {
        if (p.Largo <= 0 || p.Alto <= 0 || p.Descuento < 0 || p.Precio < 0 ||
            p.Merma is < 0 or > 1 || p.Paso <= 0)
            throw new ArgumentOutOfRangeException(nameof(p), "Revisa dimensiones, descuento, merma, paso y precio.");
        decimal area = p.Largo * p.Alto - p.Descuento;
        if (area <= 0) throw new ArgumentException("El descuento debe ser menor que el área bruta.");
        decimal divisor = 1, cantidad = area;
        switch (p.Tipo)
        {
            case Tipo.Muro when p.ModuloL > 0 && p.ModuloH > 0 && p.Paso == decimal.Truncate(p.Paso):
                divisor = p.ModuloL * p.ModuloH;
                break;
            case Tipo.Piso: break;
            case Tipo.Losa when p.Espesor > 0: cantidad *= p.Espesor; break;
            default: throw new ArgumentException("Revisa tipo, módulo, paso entero para block o espesor.");
        }
        if (cantidad <= 0 || divisor <= 0) throw new ArithmeticException("Magnitud demasiado pequeña.");
        return new(area, cantidad, divisor, cantidad * (1 + p.Merma));
    }

    public static Resultado Medir(in Entrada p) => Preparar(p).Resolver(p.Paso, p.Precio);
}
