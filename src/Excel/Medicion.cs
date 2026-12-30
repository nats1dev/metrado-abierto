using ExcelDna.Integration;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shapes;

namespace MetradoAbierto;

internal sealed class Medicion : Window
{
    private static readonly Brush Verde = new SolidColorBrush(Color.FromRgb(18,63,57));
    private static readonly Brush Lima = new SolidColorBrush(Color.FromRgb(191,245,161));
    private readonly Dictionary<string,TextBox> campos = new();
    private readonly ComboBox ofertas = new() { MinHeight=32, Padding=new Thickness(6) };
    private readonly TextBlock salida = new() { Foreground=Brushes.White, TextWrapping=TextWrapping.Wrap, LineHeight=24 };
    private readonly Canvas croquis = new() { Width=292, Height=144, Margin=new Thickness(0,6,0,10) };
    private readonly Button guardar = new() { Padding=new Thickness(18,9,18,9), IsDefault=true,
        Background=Lima, Foreground=Verde, FontWeight=FontWeights.SemiBold };
    private readonly Tipo tipo;
    private readonly string moneda;
    private readonly Guid id;
    internal Elemento Valor { get; private set; } = null!;

    internal Medicion(Tipo tipo,List<Material> lista,string moneda,Elemento? anterior,bool editar)
    {
        this.tipo=tipo;
        this.moneda=moneda;
        id=editar ? anterior!.Id : Guid.NewGuid();
        string titulo = tipo switch { Tipo.Muro=>"Muro de block", Tipo.Piso=>"Piso cerámico", _=>"Volumen de concreto" };
        Title=$"METRADO  /  {titulo}";
        WindowStartupLocation=WindowStartupLocation.CenterOwner;
        new WindowInteropHelper(this).Owner=ExcelDnaUtil.WindowHandle;
        Width=Math.Min(830,SystemParameters.WorkArea.Width);
        Height=Math.Min(705,SystemParameters.WorkArea.Height);
        FontFamily=new FontFamily("Segoe UI");
        FontSize=14;
        var panel=new StackPanel { Orientation=Orientation.Horizontal, Margin=new Thickness(22) };
        Content=new ScrollViewer { Content=panel, HorizontalScrollBarVisibility=ScrollBarVisibility.Auto,
            VerticalScrollBarVisibility=ScrollBarVisibility.Auto };
        var datos=new StackPanel { Width=376, Margin=new Thickness(0,0,22,0) };
        var vista=new StackPanel { Width=319 };
        panel.Children.Add(datos);
        panel.Children.Add(new Border { Background=Verde,CornerRadius=new CornerRadius(12),
            Padding=new Thickness(20), Child=vista, VerticalAlignment=VerticalAlignment.Top });
        datos.Children.Add(new TextBlock { Text=titulo, FontSize=24, Foreground=Verde, FontWeight=FontWeights.SemiBold });
        datos.Children.Add(new TextBlock { Text="Oferta  ·  Código, proveedor y revisión", Margin=new Thickness(0,12,0,5) });
        ofertas.ItemsSource=lista;
        ofertas.SelectedItem=anterior?.Material ?? lista[0];
        datos.Children.Add(ofertas);
        void Campo(string clave,string nombre,string texto)
        {
            var caja=new TextBox { Text=texto, Padding=new Thickness(7,5,7,5), MaxLength=120 };
            campos.Add(clave,caja);
            var fila=new DockPanel { Margin=new Thickness(0,9,0,0) };
            fila.Children.Add(new TextBlock { Text=nombre, Width=155, VerticalAlignment=VerticalAlignment.Center });
            fila.Children.Add(caja);
            datos.Children.Add(fila);
            caja.TextChanged+=(_,_)=>Actualizar();
            caja.GotKeyboardFocus+=(_,_)=>Actualizar();
        }
        Campo("lugar","Lugar",anterior?.Lugar??"");
        Campo("renglon","Renglón",anterior?.Renglon??"");
        Campo("l","Largo (m)",anterior?.Largo.ToString()??"");
        Campo("h",tipo==Tipo.Muro?"Alto (m)":"Ancho (m)",anterior?.Alto.ToString()??"");
        Campo("d","Descuento (m²)",anterior?.Descuento.ToString()??"0");
        if (tipo==Tipo.Losa) Campo("e","Espesor (m)",anterior?.Espesor.ToString()??"");
        Campo("m","Desperdicio (%)",((anterior?.Merma??0)*100).ToString());
        string nota = tipo switch
        {
            Tipo.Muro=>"La cara modular incluye la junta. Solo se cuantifican bloques.",
            Tipo.Piso=>"El paso es la cobertura por caja. El precio se ingresa por m².",
            _=>"Prisma de espesor uniforme. Precio por m³, sin dosificación."
        };
        datos.Children.Add(new TextBlock { Text=nota+" El croquis muestra la superficie bruta.",
            TextWrapping=TextWrapping.Wrap, Margin=new Thickness(0,15,0,10), Foreground=Verde });
        vista.Children.Add(new TextBlock { Text="VISTA PREVIA   /   "+moneda, Foreground=Lima, FontWeight=FontWeights.Bold });
        vista.Children.Add(croquis);
        vista.Children.Add(salida);
        guardar.Content=editar?"Guardar cambios":"Insertar elemento";
        guardar.Click+=(_,_)=>{ Actualizar(); if (guardar.IsEnabled) DialogResult=true; };
        var botones=new StackPanel { Orientation=Orientation.Horizontal, Margin=new Thickness(0,16,0,0) };
        botones.Children.Add(guardar);
        botones.Children.Add(new Button { Content="Cancelar", IsCancel=true, Margin=new Thickness(10,0,0,0),
            Padding=new Thickness(14,9,14,9) });
        vista.Children.Add(botones);
        ofertas.SelectionChanged+=(_,_)=>Actualizar();
        Actualizar();
    }

    private decimal Numero(string nombre)
    {
        string valor=campos[nombre].Text.Trim().Replace(',','.');
        if (!decimal.TryParse(valor,NumberStyles.AllowDecimalPoint|NumberStyles.AllowLeadingSign,
            CultureInfo.InvariantCulture,out decimal n))
            throw new ArgumentException("Completa las medidas sin separadores de miles.");
        Tablas.Exacto(n);
        return n;
    }

    private void Actualizar()
    {
        guardar.IsEnabled=false;
        croquis.Children.Clear();
        if (ofertas.SelectedItem is not Material m) return;
        string producto=$"Paso {m.Paso:G} {m.Unidad}   ·   {m.Precio:G} {moneda}/{m.Unidad}\n";
        if (tipo==Tipo.Muro) producto+=$"Módulo {m.ModuloL} × {m.ModuloH} m\n";
        try
        {
            var e = new Elemento(id,campos["lugar"].Text.Trim(),campos["renglon"].Text.Trim(),m,
                Numero("l"),Numero("h"),Numero("d"),tipo==Tipo.Losa?Numero("e"):0,Numero("m")/100);
            var r=Calculo.Medir(e.Datos);
            Dibujar(e);
            salida.Text=producto+$"Área neta    {r.Area:N4} m²\nTeórico    {r.Neto:N4} {m.Unidad}\n"+
                $"Con merma    {r.Consumo:N4} {m.Unidad}\nCompra individual    {r.Compra:G} {m.Unidad}\n"+
                $"{(tipo==Tipo.Piso?"Cajas":"Lotes")}    {r.Compra/m.Paso:G}\nCosto neto    {r.Neto*m.Precio:N2}\n"+
                $"Costo con merma    {r.CostoConsumo:N2}\nCompra individual    {r.CostoCompra:N2}";
            if (e.Lugar=="" || e.Renglon=="") { salida.Text+="\nCompleta lugar y renglón."; return; }
            _=Tablas.Fila(e);
            Valor=e;
            guardar.IsEnabled=true;
        }
        catch (Exception ex) when (ex is ArgumentException or ArithmeticException)
        {
            salida.Text=producto+ex.Message;
        }
    }

    private void Dibujar(Elemento e)
    {
        double l=(double)e.Largo,h=(double)e.Alto,escala=Math.Min(206/l,88/h);
        double w=l*escala,alto=h*escala,x=113-w/2,y=55-alto/2;
        void Linea(double a,double b,double c,double d,Brush color,double grosor=1)
            =>croquis.Children.Add(new Line { X1=a,Y1=b,X2=c,Y2=d,Stroke=color,StrokeThickness=grosor });
        void Cota(string texto,double a,double b,string clave)
        {
            var t=new TextBlock { Text=texto, Foreground=campos[clave].IsKeyboardFocused?Lima:Brushes.White,FontSize=12 };
            Canvas.SetLeft(t,a); Canvas.SetTop(t,b); croquis.Children.Add(t);
        }
        var tinta=Brushes.LightSeaGreen;
        Linea(x,y,x+w,y,tinta); Linea(x,y,x,y+alto,tinta);
        Linea(x+w,y,x+w,y+alto,tinta); Linea(x,y+alto,x+w,y+alto,tinta);
        if (tipo==Tipo.Muro)
        {
            double dx=(double)e.Material.ModuloL*escala,dy=(double)e.Material.ModuloH*escala;
            if (dx>=4) for (double u=dx;u<w;u+=dx) Linea(x+u,y,x+u,y+alto,tinta,.6);
            if (dy>=4) for (double v=dy;v<alto;v+=dy) Linea(x,y+v,x+w,y+v,tinta,.6);
        }
        Linea(x,108,x+w,108,campos["l"].IsKeyboardFocused?Lima:Brushes.White,2);
        Linea(225,y,225,y+alto,campos["h"].IsKeyboardFocused?Lima:Brushes.White,2);
        Cota($"{e.Largo:G} m",76,112,"l");
        Cota($"{e.Alto:G} m",230,45,"h");
        if (tipo==Tipo.Losa) Cota($"e = {e.Espesor:G} m",170,112,"e");
    }
}
