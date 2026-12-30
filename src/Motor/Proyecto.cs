namespace MetradoAbierto;

public sealed record Material(string Codigo, Tipo Tipo, string Proveedor, string Revision,
    decimal Paso, decimal Precio, decimal ModuloL = 0, decimal ModuloH = 0)
{
    public string Unidad => Tipo switch { Tipo.Muro => "u", Tipo.Piso => "m²", Tipo.Losa => "m³",
        _ => throw new ArgumentException("Tipo inválido.") };
    public override string ToString() => $"{Codigo} · {Proveedor} · {Revision} · {Precio:G}/{Unidad} · paso {Paso:G}";

    public void Validar()
    {
        ValidarCampos();
        Calculo.Medir(new(Tipo, 1, 1, 0, ModuloL, ModuloH, 1, 0, Paso, Precio));
    }

    internal void ValidarCampos()
    {
        Texto.Validar(Codigo, Proveedor, Revision);
        if (Tipo != Tipo.Muro && (ModuloL != 0 || ModuloH != 0))
            throw new ArgumentException("Solo los bloques llevan módulo.");
    }
}

public static class Texto
{
    private static bool ContieneControl(string texto)
    {
        foreach (var c in texto) if (char.IsControl(c)) return true;
        return false;
    }

    public static void Validar(params ReadOnlySpan<string> campos)
    {
        foreach (var s in campos)
            if (string.IsNullOrWhiteSpace(s) || s != s.Trim() || s.Length > 120 ||
                "=+-@'".Contains(s[0]) || ContieneControl(s))
                throw new ArgumentException("Texto obligatorio de hasta 120 caracteres, sin prefijo de fórmula ni controles.");
    }
}

public sealed record Elemento(Guid Id, string Lugar, string Renglon, Material Material,
    decimal Largo, decimal Alto, decimal Descuento, decimal Espesor, decimal Merma)
{
    public Entrada Datos => new(Material.Tipo, Largo, Alto, Descuento, Material.ModuloL,
        Material.ModuloH, Espesor, Merma, Material.Paso, Material.Precio);

    public Resultado Medir() => Preparar().Resolver(Material.Paso, Material.Precio);

    internal BaseMedida Preparar()
    {
        if (Id == Guid.Empty) throw new ArgumentException("Falta el identificador.");
        Texto.Validar(Lugar, Renglon);
        Material.ValidarCampos();
        if (Material.Tipo != Tipo.Losa && Espesor != 0)
            throw new ArgumentException("Solo el concreto lleva espesor.");
        return Calculo.Preparar(Datos);
    }
}

public sealed record Pedido(Material Material, Resultado Totales)
{
    public decimal Lotes => Totales.Compra / Material.Paso;
    public decimal Excedente => Totales.Compra - Totales.Consumo;
    public decimal CostoNeto => Totales.Neto * Material.Precio;
}

public static class Proyecto
{
    // Un libro = un proyecto y una sola moneda. El material es una instantánea de la oferta.
    public static Pedido[] Consolidar(IEnumerable<Elemento> filas)
    {
        var ids = new HashSet<Guid>();
        var grupos = new Dictionary<Material, BaseMedida>();
        foreach (var e in filas)
        {
            if (!ids.Add(e.Id)) throw new ArgumentException($"ID repetido: {e.Id}");
            var b = e.Preparar();
            var anterior = grupos.GetValueOrDefault(e.Material);
            grupos[e.Material] = new(anterior.Area + b.Area, anterior.Numerador + b.Numerador,
                b.Divisor, anterior.ConMerma + b.ConMerma);
        }
        return grupos.Select(g => new Pedido(g.Key, g.Value.Resolver(g.Key.Paso, g.Key.Precio))).ToArray();
    }
}
