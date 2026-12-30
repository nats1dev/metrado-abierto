using MetradoAbierto;

// Doble mínimo del protocolo de lectura y escritura de Excel. No inicia Office.
internal sealed class Simulador
{
    public Simulador ActiveWorkbook => this;
    public bool ReadOnly => false;
    public bool ScreenUpdating { get; set; } = true;
    public bool EnableEvents { get; set; } = true;
    public Dictionary<string, Hoja> Worksheets { get; } = new();
    public Hoja ActiveSheet => Worksheets[Tablas.Detalle];
    public Celda ActiveCell => new(2);
    public record Celda(int Row);

    public sealed class Hoja
    {
        public string Name => Tablas.Detalle;
        public bool ProtectContents => false;
        public bool Fallar { get; set; }
        public int UltimaEscritura { get; set; }
        public object[,] Datos;
        public Hoja(object[,] datos)
        {
            Datos = (object[,])Array.CreateInstance(typeof(object),[10,datos.GetLength(1)],[1,1]);
            Array.Copy(datos,Datos,datos.Length);
        }
        public void Activate() { }
        public Hoja Cells => this;
        public Celda Find(string What,int LookIn,int LookAt,int SearchOrder,int SearchDirection,bool MatchCase,bool SearchFormat)
        {
            int i=Datos.GetLength(0);
            while (i>1 && Datos[i,1]==null) i--;
            return new(i);
        }
        public Hoja Range=>this;
        public Rango this[string inicio]=>new(this,int.Parse(inicio[1..]));
    }

    public sealed class Rango(Hoja hoja, int inicio)
    {
        private int filas, ancho;
        public Rango Resize => this;
        public Rango this[int n, int m] { get { filas=n; ancho=m; return this; } }
        public bool HasFormula => false;
        public bool MergeCells => false;
        public void ClearContents() => Value2=new object[filas,ancho];
        public object[,] Value2
        {
            get
            {
                var salida=(object[,])Array.CreateInstance(typeof(object),[filas,ancho],[1,1]);
                Array.Copy(hoja.Datos,1+(inicio-1)*ancho,salida,1,salida.Length);
                return salida;
            }
            set
            {
                if (hoja.Fallar) { hoja.Fallar=false; throw new InvalidOperationException("simulado"); }
                if (value.GetLength(1)!=ancho || value.GetLength(0)!=filas) throw new Exception("Rango incorrecto");
                Array.Copy(value,value.GetLowerBound(0),hoja.Datos,1+(inicio-1)*ancho,value.Length);
                hoja.UltimaEscritura=filas;
            }
        }
    }
}
