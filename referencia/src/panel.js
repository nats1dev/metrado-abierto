"use strict";
const el=id=>document.getElementById(id);
const fmt=(n,d=4)=>n.toLocaleString("es-GT",{maximumFractionDigits:d});
const q=n=>"Q "+n.toLocaleString("es-GT",{minimumFractionDigits:2,maximumFractionDigits:2});
const tipos={
  muro:{codigo:"BL-15",alto:2.4,modL:0.4,modH:0.2,merma:5,paso:1,precio:5,
    nota:"Usa las medidas modulares del bloque, incluida la junta. Se estima por área, sin despiece de cortes."},
  piso:{codigo:"POR-60",alto:5,merma:7,paso:1.44,precio:100,
    nota:"Indica los m² que cubre una caja y el precio por m². La merma depende del patrón y los cortes."},
  losa:{codigo:"CON-01",alto:5,espesor:0.12,merma:3,paso:0.5,precio:1100,
    nota:"Losa maciza de espesor uniforme. Indica el volumen mínimo por incremento de venta del proveedor."}
};
const datos={};let tipo="muro";const filas=[];
const unidades={muro:"u",piso:"m²",losa:"m³"};
function mostrar(t) {
  tipo=t;
  document.querySelectorAll("nav button").forEach(b=>b.setAttribute("aria-pressed",String(b.dataset.t===t)));
  const {nota,...v}=tipos[t];el("nota").textContent=nota;
  const labels={lugar:"Lugar",codigo:"Código de material",largo:"Largo (m)",alto:t==="muro"?"Alto (m)":"Ancho (m)",
    vanos:"Descuento (m²)",merma:"Desperdicio (%)",modL:"Largo modular (m)",modH:"Alto modular (m)",
    espesor:"Espesor (m)",paso:t==="piso"?"Cobertura (m²/caja)":"Paso de venta ("+unidades[t]+")",precio:"Precio (Q/"+unidades[t]+")"};
  const valores=datos[t]??{lugar:"Torre A",codigo:v.codigo,largo:4,alto:v.alto,vanos:0,merma:v.merma,...v};
  el("campos").replaceChildren();
  for (const [k,val] of Object.entries(valores)) {
    const l=document.createElement("label"),i=document.createElement("input");
    l.textContent=labels[k]; i.name=k;i.required=true;
    if(k!=="codigo"&&k!=="lugar"){i.type="number";i.step="any";i.min="0";}
    else i.maxLength=60;
    i.value=val;l.append(i);el("campos").append(l);
  }
  actualizar();
}
function leer() {
  const p={tipo};
  for(const i of el("datos").elements){
    if(!i.value.trim()) throw Error("Completa todos los campos.");
    p[i.name]=i.type==="number"?i.valueAsNumber:i.value.trim();
  }
  return p;
}
function linea(dest,a,b) {
  const div=document.createElement("div");div.className="fila";
  const label=document.createElement("span"),valor=document.createElement("strong");
  label.textContent=a;valor.textContent=b;div.append(label,valor);el(dest).append(div);return div;
}
function dibujo(p) {
  const s=Math.min(228/p.largo,84/p.alto),w=p.largo*s,h=p.alto*s,x=148-w/2,y=58-h/2;
  const a=tipo==="muro"?Math.max(p.modL*s,5):tipo==="piso"?22:10;
  const b=tipo==="muro"?Math.max(p.modH*s,4):tipo==="piso"?22:10;
  const patron=tipo==="losa"?"M0 10L10 0":"M0 "+b+"V0H"+a;
  el("croquis").innerHTML=`<defs><pattern id="pat" width="${a}" height="${b}" x="${x}" y="${y}" patternUnits="userSpaceOnUse"><path d="${patron}" stroke="#79b6a5" fill="none" stroke-width="1.2"/></pattern></defs>
  <g stroke="#bcf4ad" fill="none"><rect x="${x}" y="${y}" width="${w}" height="${h}" fill="url(#pat)"/>
  <path d="M${x} 106v8m0 -4h${w}m0 -4v8M270 ${y}h8m-4 0v${h}m-4 0h8"/></g>
  <g fill="white" font-size="12" text-anchor="middle"><text x="148" y="129">${fmt(p.largo)} m</text><text transform="translate(295 58) rotate(-90)">${fmt(p.alto)} m</text></g>`;
}
function actualizar(){
  datos[tipo]=Object.fromEntries(new FormData(el("datos")));
  el("resultados").replaceChildren();el("agregar").disabled=true;
  try {
    const p=leer(),r=Motor.calcular(p);dibujo(p);
    linea("resultados","Área neta",fmt(r.area)+" m²");
    linea("resultados","Cantidad neta",fmt(r.neto)+" "+r.unidad);
    linea("resultados","Con desperdicio",fmt(r.consumo)+" "+r.unidad);
    linea("resultados","Compra individual",fmt(r.pedido)+" "+r.unidad+(tipo==="piso"?" · "+r.lotes+" cajas":""));
    linea("resultados","Costo de consumo",q(r.costo));linea("resultados","Costo de compra",q(r.desembolso));
    el("agregar").disabled=false;
  }catch(e){el("croquis").replaceChildren();el("resultados").textContent=e.message;}
}
function resumen(){
  el("estado").textContent="";el("partidas").replaceChildren();el("total").replaceChildren();
  el("csv").disabled=el("excel").disabled=!filas.length;
  el("vacio").textContent=filas.length?"Se agrupa antes de redondear. Usa un código distinto por producto. Exporta antes de cerrar el panel.":"Añade una medición para empezar. El proyecto se conserva solo mientras este panel esté abierto.";
  filas.forEach((p,i)=>{
    const r=Motor.calcular(p),f=linea("partidas",p.lugar+" · "+p.codigo,fmt(r.consumo)+" "+r.unidad);
    const b=document.createElement("button");b.textContent="Quitar";
    b.onclick=()=>{filas.splice(i,1);resumen()};f.append(b);
  });
  if(!filas.length)return;
  let suma=0;
  for(const g of Motor.agrupar(filas)){
    linea("total",g.codigo+" · "+fmt(g.pedido)+" "+g.unidad+" × Q "+fmt(g.precio,6),q(g.desembolso));suma+=g.desembolso;
  }
  linea("total","Total de compra",q(suma));
}
document.querySelectorAll("nav button").forEach(b=>b.onclick=()=>mostrar(b.dataset.t));
el("datos").oninput=actualizar;el("datos").onsubmit=e=>e.preventDefault();
el("agregar").onclick=()=>{filas.push(leer());resumen()};
el("csv").onclick=()=>{
  const csv=Motor.tablas(filas).map(tabla=>tabla.map(r=>r.map(v=>'"'+String(v).replaceAll('"','""')+'"').join(",")).join("\r\n")).join("\r\n\r\n");
  const a=document.createElement("a");a.href=URL.createObjectURL(new Blob(["\ufeff"+csv],{type:"text/csv;charset=utf-8"}));
  a.download="Metrado.csv";a.click();setTimeout(()=>URL.revokeObjectURL(a.href),10000);
};
el("excel").onclick=async()=>{
  const boton=el("excel");boton.disabled=true;
  try{
    const tablas=Motor.tablas(filas);
    await Excel.run(async ctx=>{
      const sufijo=Date.now().toString(36);
      tablas.forEach((tabla,i)=>{
        const hoja=ctx.workbook.worksheets.add((i?"Compra_":"Detalle_")+sufijo);
        const rango=hoja.getRangeByIndexes(0,0,tabla.length,tabla[0].length);
        rango.values=tabla;
        const cab=rango.getRow(0);cab.format.fill.color="#123F39";
        cab.format.font.color="#FFFFFF";cab.format.font.bold=true;
        rango.format.autofitColumns();
        if(i)hoja.activate();
      });
      await ctx.sync();
    });
    el("estado").textContent="Se crearon dos hojas con valores fijos. Guarda el libro.";
  }catch(e){el("estado").textContent="Revisa el libro y los permisos. "+e.message;}
  finally{boton.disabled=!filas.length;}
};
mostrar("muro");
if(typeof Office!=="undefined")Office.onReady(info=>{
  if(info.host===Office.HostType.Excel&&Office.context.requirements.isSetSupported("ExcelApi","1.7")){
    el("modo").textContent="Excel";el("excel").hidden=false;el("excel").disabled=!filas.length;
  }
});
