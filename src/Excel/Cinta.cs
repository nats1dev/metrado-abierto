using ExcelDna.Integration;
using ExcelDna.Integration.CustomUI;
using System.Runtime.InteropServices;
using System.Windows;

namespace MetradoAbierto;

[ComVisible(true)]
public class Cinta : ExcelRibbon
{
    public override string GetCustomUI(string ribbonID) => """
        <customUI xmlns="http://schemas.microsoft.com/office/2006/01/customui">
          <ribbon><tabs><tab id="maTab" label="METRADO">
            <group id="maProyecto" label="Proyecto">
              <button id="maNuevo" label="Nuevo proyecto" onAction="Accion"/>
              <button id="maConfig" label="Configuración" onAction="Accion"/>
              <button id="maCatalogo" label="Catálogo" onAction="Accion"/>
            </group>
            <group id="maCalculos" label="Cuantificar">
              <button id="maMuro" label="Muro de block" onAction="Accion"/>
              <button id="maLosa" label="Volumen de concreto" onAction="Accion"/>
              <button id="maPiso" label="Piso cerámico" onAction="Accion"/>
            </group>
            <group id="maElemento" label="Elemento seleccionado">
              <button id="maEditar" label="Editar" onAction="Accion"/>
              <button id="maDuplicar" label="Duplicar" onAction="Accion"/>
              <button id="maEliminar" label="Eliminar" onAction="Accion"/>
            </group>
            <group id="maReportes" label="Reportes">
              <button id="maDetalle" label="Detalle" onAction="Accion"/>
              <button id="maRecalcular" label="Recalcular y ver compra" onAction="Accion"/>
            </group>
          </tab></tabs></ribbon>
        </customUI>
        """;

    public void Accion(IRibbonControl control)
    {
        try
        {
            var libro = new Libro(ExcelDnaUtil.Application);
            switch (control.Id)
            {
                case "maNuevo":
                    libro.Inicializar();
                    MessageBox.Show("Completa la fila 2 de MA_Proyecto y sustituye las ofertas de ejemplo en MA_Catalogo. Usa una sola moneda y metros. Guarda el libro como .xlsx.", "METRADO");
                    break;
                case "maConfig": libro.Ir(Tablas.Config); break;
                case "maCatalogo": libro.Ir(Tablas.Catalogo); break;
                case "maDetalle": libro.Ir(Tablas.Detalle); break;
                default:
                    libro.Ejecutar(control.Id[2..], (tipo,ofertas,moneda,actual,editar) => {
                        var ventana = new Medicion(tipo,ofertas,moneda,actual,editar);
                        return ventana.ShowDialog()==true ? ventana.Valor : null;
                    }, e => MessageBox.Show($"¿Eliminar {e.Renglon} de {e.Lugar}?","METRADO",
                        MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)==MessageBoxResult.Yes);
                    break;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "METRADO · Revisa el libro", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
