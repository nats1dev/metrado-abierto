"use strict";
// Magnitudes en m, m², m³, unidades y quetzales. Sin dependencias de Excel.
const Motor = (() => {
  const red = x => Math.round(x * 1e10) / 1e10;
  function numero(x, min=0, max=1e6) {
    if (!Number.isFinite(x) || x < min || x > max) throw Error("Revisa los valores y sus unidades.");
    return x;
  }
  function compra(consumo,paso) {
    numero(consumo,0,1e10); numero(paso,0.0001);
    return red(Math.ceil(red(consumo/paso))*paso);
  }
  function calcular(p) {
    const {tipo,largo,alto,vanos,merma,precio,paso}=p;
    numero(largo,0.001,10000); numero(alto,0.001,10000); numero(vanos);
    numero(merma,0,100); numero(precio); numero(paso,0.0001);
    const area=red(largo*alto-vanos);
    if (area<=0) throw Error("El descuento debe ser menor que el área bruta.");
    let neto,unidad,material;
    switch (tipo) {
      case "muro":
        numero(p.modL,0.001,10); numero(p.modH,0.001,10);
        if (!Number.isInteger(paso)) throw Error("La compra de bloques requiere un múltiplo entero.");
        neto=red(area/(p.modL*p.modH)); unidad="u"; material="Bloque";break;
      case "piso":
        neto=area; unidad="m²";material="Piso";break;
      case "losa":
        numero(p.espesor,0.001,10);
        neto=red(area*p.espesor);unidad="m³";material="Concreto";break;
      default: throw Error("Selecciona un elemento.");
    }
    const consumo=red(neto*(1+merma/100)), pedido=compra(consumo,paso);
    if (pedido*precio>1e11) throw Error("Importe fuera del rango del prototipo.");
    return {area,neto,unidad,material,consumo,pedido,costo:red(consumo*precio),
      desembolso:red(pedido*precio),lotes:Math.round(pedido/paso)};
  }
  function agrupar(filas) {
    const grupos=new Map();
    for (const fila of filas) {
      const r=calcular(fila);
      const id=JSON.stringify([fila.tipo,fila.codigo,fila.modL,fila.modH,fila.paso,fila.precio]);
      if(!grupos.has(id)) grupos.set(id,{codigo:fila.codigo,material:r.material,unidad:r.unidad,
        paso:fila.paso,precio:fila.precio,consumo:0});
      const g=grupos.get(id);
      g.consumo=red(g.consumo+r.consumo);
    }
    return Array.from(grupos.values(),g=>{
      const pedido=compra(g.consumo,g.paso);
      return {...g,pedido,costo:red(g.consumo*g.precio),desembolso:red(pedido*g.precio)};
    });
  }
  const seguro=x=>typeof x==="string" && /^[\s]*[=+@-]/.test(x) ? "'"+x : x;
  function tablas(filas){
    const detalle=[["Lugar","Elemento","Código","Largo m","Alto o ancho m","Deducción m²","Módulo L m","Módulo H m","Espesor m","Área m²","Unidad","Neto","Merma %","Consumo","Q por unidad","Costo Q"]];
    const resumen=[["Código","Material","Unidad","Consumo","Paso de venta","Compra","Q por unidad","Costo Q","Compra Q"]];
    for (const p of filas) {
      const r=calcular(p);
      detalle.push([p.lugar,p.tipo,p.codigo,p.largo,p.alto,p.vanos,p.modL??"",p.modH??"",p.espesor??"",r.area,r.unidad,r.neto,p.merma,r.consumo,p.precio,r.costo].map(seguro));
    }
    for(const g of agrupar(filas)) resumen.push([g.codigo,g.material,g.unidad,g.consumo,g.paso,g.pedido,g.precio,g.costo,g.desembolso].map(seguro));
    return [detalle,resumen];
  }
  return {calcular,compra,agrupar,tablas};
})();
if(typeof module!=="undefined") module.exports=Motor;
