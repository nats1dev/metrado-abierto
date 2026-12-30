using static MetradoAbierto.Tablas;

namespace MetradoAbierto;

// Solo se usa en comandos de la cinta, en el hilo de Excel. No conservar referencias entre comandos.
internal sealed class Libro
{
    private readonly dynamic libro;
    private readonly dynamic excel;
    private const string Version = "MA-1";
    private const int MaxFilas = 100001;

    internal Libro(object aplicacion)
    {
        excel = aplicacion;
        libro = excel.ActiveWorkbook ?? throw new InvalidOperationException("Abre un libro de Excel.");
        if (libro.ReadOnly) throw new InvalidOperationException("El libro es de solo lectura.");
    }

    private dynamic Hoja(string nombre)
    {
        try { return libro.Worksheets[nombre]; }
        catch (System.Runtime.InteropServices.COMException)
        {
            throw new InvalidOperationException($"Falta {nombre}. Usa Nuevo proyecto en un libro vacío.");
        }
    }

    internal void Inicializar()
    {
        if (libro.ProtectStructure) throw new InvalidOperationException("Estructura protegida.");
        foreach (dynamic hoja in libro.Sheets)
            if (Columnas.Keys.Contains((string)hoja.Name,StringComparer.OrdinalIgnoreCase))
                throw new InvalidOperationException("Ya existe una hoja MA reservada. No se modificó el libro.");

        var ejemplos = new Material[] {
            new("BL-DEMO",Tipo.Muro,"Ejemplo","v1",1,5,.4m,.2m),
            new("PIS-DEMO",Tipo.Piso,"Ejemplo","v1",1.44m,100),
            new("CON-DEMO",Tipo.Losa,"Ejemplo","v1",.5m,1100)
        };
        foreach (var nombre in Columnas.Keys)
        {
            dynamic h = libro.Worksheets.Add(After: libro.Sheets[libro.Sheets.Count]);
            h.Name = nombre;
            object[,] datos = nombre switch
            {
                Config => Matriz(nombre,[["Proyecto de ejemplo","Empresa de ejemplo","GTQ","SI",Version]]),
                Catalogo => Matriz(nombre,ejemplos.Select(Ficha)),
                _ => Matriz(nombre,[])
            };
            // Las columnas de texto conservan ceros iniciales y fechas de revisión literales.
            h.Range[nombre switch {Config=>"A:E", Detalle=>"A:G", _=>"A:D"}].NumberFormat = "@";
            if (nombre == Detalle) h.Range["P:P"].NumberFormat = "0.00%";
            Escribir(h,datos);
            dynamic cab = h.Range["A1"].Resize[1,datos.GetLength(1)];
            cab.Interior.Color = 0x393F12;
            cab.Font.Color = 0xFFFFFF;
            cab.Font.Bold = true;
            cab.RowHeight = 24;
            cab.EntireColumn.ColumnWidth = 18;
            h.Range["A:A"].ColumnWidth = nombre==Detalle ? 40 : 30;
            h.Range["B:C"].ColumnWidth = 24;
            if (nombre is Config or Catalogo) h.Range["A2"].Resize[datos.GetLength(0)-1,datos.GetLength(1)].Interior.Color = 0xFAF6E6;
        }
        Hoja(Config).Activate();
    }

    private static void Escribir(dynamic h, object[,] tabla) =>
        h.Range["A1"].Resize[tabla.GetLength(0),tabla.GetLength(1)].Value2 = tabla;

    private object[,] Datos(string nombre)
    {
        dynamic h = Hoja(nombre);
        if (h.ProtectContents) throw new InvalidOperationException($"{nombre} está protegida.");
        // Find por contenido evita que una columna con formato extienda la lectura a toda la hoja.
        dynamic? ultima = h.Cells.Find(What:"*", LookIn:-4123, LookAt:2, SearchOrder:1,
            SearchDirection:2, MatchCase:false, SearchFormat:false);
        int n = ultima == null ? 1 : (int)ultima.Row;
        if (n>MaxFilas) throw new InvalidOperationException($"Máximo de {MaxFilas-1} filas en {nombre}.");
        dynamic rango = h.Range["A1"].Resize[n,Columnas[nombre].Length];
        if (rango.HasFormula is not false || rango.MergeCells is not false)
            throw new InvalidOperationException($"Quita fórmulas o celdas combinadas de {nombre}.");
        return (object[,])rango.Value2;
    }

    private string Moneda()
    {
        var f = Leer(Config,Datos(Config)).Single();
        Cadena(f[0]); Cadena(f[1]);
        var moneda = Cadena(f[2]);
        if (moneda.Length != 3 || !moneda.All(char.IsAsciiLetterUpper) ||
            !Equals(f[3],"SI") || !Equals(f[4],Version))
            throw new ArgumentException("Revisa moneda de tres letras mayúsculas, SI y formato MA-1.");
        return moneda;
    }

    internal void Ir(string nombre) => Hoja(nombre).Activate();

    internal void Ejecutar(string accion,
        Func<Tipo,List<Material>,string,Elemento?,bool,Elemento?> medir,
        Func<Elemento,bool> confirmar)
    {
        string moneda = Moneda();
        var detalle = Datos(Detalle);
        var compra = Datos(Compra);
        var filas = Leer(Detalle,detalle).Select(ElementoDe).ToList();
        if (filas.Count != 0 && Leer(Compra,compra).Any(f=>!Equals(f[17],moneda)))
            throw new InvalidOperationException("La moneda cambió. Restablece la original o crea otro proyecto.");
        if (filas.Count==0) _ = Leer(Compra,compra).ToArray();
        if (filas.Select(e=>e.Id).Distinct().Count()!=filas.Count)
            throw new ArgumentException("Hay identificadores repetidos en el detalle.");
        int indice = -1;
        Elemento? actual = null;
        if (accion is "Editar" or "Duplicar" or "Eliminar")
        {
            int fila = (int)excel.ActiveCell.Row;
            if (excel.ActiveSheet.Name != Detalle || fila<2 || fila>detalle.GetLength(0))
                throw new ArgumentException("Selecciona una fila de MA_Detalle.");
            var id = Guid.Parse(Cadena(detalle[fila,1]));
            indice = filas.FindIndex(e=>e.Id==id);
            actual = filas[indice];
        }

        if (accion=="Eliminar")
        {
            if (!confirmar(actual!)) return;
            filas.RemoveAt(indice);
        }
        else if (accion!="Recalcular")
        {
            var tipo = actual?.Material.Tipo ?? Enum.Parse<Tipo>(accion);
            var ofertas = Leer(Catalogo,Datos(Catalogo)).Select(f=>MaterialDe(f)).Where(m=>m.Tipo==tipo).ToList();
            if (ofertas.GroupBy(m=>(m.Codigo,m.Proveedor,m.Revision)).Any(g=>g.Count()>1))
                throw new ArgumentException("Hay ofertas ambiguas. Distingue código, proveedor y revisión.");
            if (actual!=null && !ofertas.Contains(actual.Material)) ofertas.Insert(0,actual.Material);
            if (ofertas.Count==0) throw new ArgumentException($"Agrega una oferta para {tipo} en MA_Catalogo.");
            var valor = medir(tipo,ofertas,moneda,actual,accion=="Editar");
            if (valor==null) return;
            if (accion=="Editar")
            {
                if (valor.Id!=actual!.Id) throw new ArgumentException("El ID de edición cambió.");
                filas[indice]=valor;
            }
            else filas.Add(valor);
        }
        if (filas.Count>=MaxFilas) throw new ArgumentException("Máximo de 100 000 elementos por libro.");
        var pedidos = Proyecto.Consolidar(filas);
        // En una tabla continua solo cambia una fila en alta, edición o duplicación.
        int modificada = accion == "Editar" ? indice+2 : filas.Count+1;
        bool parcial = accion is not ("Eliminar" or "Recalcular") &&
            detalle.GetLength(0)==filas.Count+(accion=="Editar"?1:0);
        var nuevoDetalle = parcial ? UnaFila(filas[modificada-2]) :
            Matriz(Detalle,filas.Select(Fila),detalle.GetLength(0));
        var nuevaCompra = Matriz(Compra,pedidos.Select(p=>Resumen(p,moneda)),compra.GetLength(0));
        Guardar(nuevoDetalle,nuevaCompra,detalle,compra,parcial?modificada:1);
        Ir(accion=="Recalcular"?Compra:Detalle);
    }

    private static object[,] UnaFila(Elemento e)
    {
        var fila=Fila(e);
        var salida=new object[1,fila.Length];
        for (int j=0;j<fila.Length;j++) salida[0,j]=fila[j];
        return salida;
    }

    private void Guardar(object[,] nuevo, object[,] resumen, object[,] anterior, object[,] previo, int fila)
    {
        dynamic d = Hoja(Detalle), c = Hoja(Compra);
        bool pantalla = excel.ScreenUpdating, eventos = excel.EnableEvents;
        try
        {
            excel.EnableEvents=false;
            excel.ScreenUpdating=false;
            d.Range[$"A{fila}"].Resize[nuevo.GetLength(0),nuevo.GetLength(1)].Value2=nuevo;
            Escribir(c,resumen);
        }
        catch
        {
            // Restaurar incluso la fila nueva si falló la segunda escritura.
            if (fila>anterior.GetLength(0) || nuevo.GetLength(0)>anterior.GetLength(0))
                d.Range[$"A{anterior.GetLength(0)+1}"].Resize[1,nuevo.GetLength(1)].ClearContents();
            Escribir(d,anterior);
            if (resumen.GetLength(0)>previo.GetLength(0))
                c.Range[$"A{previo.GetLength(0)+1}"].Resize[resumen.GetLength(0)-previo.GetLength(0),resumen.GetLength(1)].ClearContents();
            Escribir(c,previo);
            throw;
        }
        finally
        {
            try { excel.ScreenUpdating=pantalla; }
            finally { excel.EnableEvents=eventos; }
        }
    }
}
