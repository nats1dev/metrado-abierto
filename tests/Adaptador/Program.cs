using ExcelDna.Integration;
using MetradoAbierto;

static void Igual(object actual, object esperado)
{
    if (!Equals(actual,esperado)) throw new Exception($"Esperado {esperado} y recibido {actual}");
}
static void Falla(Action accion)
{
    try {accion();} catch (ArgumentException) {return;}
    throw new Exception("No se rechazó una fila corrupta");
}
object[,] rango = {
    {"MURO",4d,2.4,0d,.4,.2,0d,.05,1d,5d},
    {"PISO",4d,5d,0d,0d,0d,0d,.07,1.44,100d},
    {"LOSA",4d,5d,0d,0d,0d,.12,.03,.5,1100d},
    {"PISO",double.NaN,5d,0d,0d,0d,0d,.07,1.44,100d},
    {"CONCRETO",4d,5d,0d,0d,0d,.12,.03,.5,1100d}
};
var salida = (object[,])Funciones.Metrado(rango);
double[,] control = {{9.6,120,126,126,630,630},{20,20,21.4,21.6,2140,2160},{20,2.4,2.472,2.5,2719.2,2750}};
for(int j=0;j<6;j++)
{
    for(int i=0;i<3;i++) Igual(salida[i,j],control[i,j]);
    Igual(salida[3,j],ExcelError.ExcelErrorNum);
    Igual(salida[4,j],control[2,j]);
}
Igual(Funciones.Metrado(new object[1,9]),ExcelError.ExcelErrorValue);
Igual(Funciones.Compra(new object[,]{{12.5,ExcelEmpty.Value},{12.5,0d}},1),25d);
Igual(Funciones.Compra(new object[,]{{-1d}},1),ExcelError.ExcelErrorValue);
Igual(Funciones.Compra(new object[,]{{1d}},0),ExcelError.ExcelErrorNum);
var m = new Material("001", Tipo.Muro, "Ejemplo","r1",1,.8m,.4m,.2m);
var e = new Elemento(Guid.NewGuid(),"Torre A / N1","R1",m,4,2.4m,0,0,.05m);
var tabla = Tablas.Matriz(Tablas.Detalle,[Tablas.Fila(e)],3);
var com = (object[,])Array.CreateInstance(typeof(object),[3,22],[1,1]);
Array.Copy(tabla,com,tabla.Length);
Igual(Tablas.ElementoDe(Tablas.Leer(Tablas.Detalle,com).Single()),e);
var resumen = Tablas.Matriz(Tablas.Compra,[Tablas.Resumen(Proyecto.Consolidar([e]).Single(),"GTQ")]);
Igual(resumen[1,16],100.8d);
Igual(resumen[1,17],"GTQ");
Igual(Tablas.MaterialDe(Tablas.Ficha(m)),m);
Falla(()=>Tablas.Exacto(1.0000000000000001m));
com[1,1]="Ajeno";
Falla(()=>Tablas.Leer(Tablas.Detalle,com).ToArray());
Console.WriteLine("UDF y matrices de libro correctas sin Excel.");
