"use strict";
// Prueba del flujo con dobles de DOM y Office. No requiere Excel.
const test=require("node:test"), a=require("node:assert/strict");
const fs=require("node:fs"), vm=require("node:vm"),path=require("node:path");
const html=fs.readFileSync(path.join(__dirname,"../../MetradoAbierto.html"),"utf8");
class Nodo{
  constructor(tag){this.tag=tag;this.children=[];this.dataset={}}
  append(...x){this.children.push(...x)}
  replaceChildren(){this.children=[]}
  setAttribute(k,v){this[k]=v}
  get value(){return this.valor}
  set value(v){this.valor=String(v)}
  get valueAsNumber(){return Number(this.value)}
  get elements(){return nodos.campos.children.map(c=>c.children[0])}
}
const nodos={},tabs=["muro","piso","losa"].map(t=>({dataset:{t},setAttribute(){}}));
for(const x of html.matchAll(/ id="([^"]+)"/g))nodos[x[1]]=new Nodo(x[1]);
const hojas=[];
const ctx={
  document:{getElementById:id=>nodos[id],querySelectorAll:()=>tabs,createElement:tag=>new Nodo(tag)},
  FormData:class{constructor(f){return f.elements.map(i=>[i.name,i.value])}},
  Office:{onReady:cb=>cb({host:"Excel"}),HostType:{Excel:"Excel"},context:{requirements:{isSetSupported:()=>true}}},
  Excel:{run:cb=>cb({sync:async()=>{},workbook:{worksheets:{add:nombre=>{
    const rango={format:{autofitColumns(){}},getRow:()=>({format:{fill:{},font:{}}})};
    hojas.push({nombre,rango});
    return {activate(){},getRangeByIndexes:()=>rango};
  }}}})}
};
vm.createContext(ctx);
for(const script of html.matchAll(/<script>([\s\S]*?)<\/script>/g))vm.runInContext(script[1],ctx);
test("Medición, validación, tres partidas, dos hojas y eliminación en entorno simulado",async()=>{
 const campo=k=>nodos.datos.elements.find(i=>i.name===k);
 campo("vanos").value=9.6;nodos.datos.oninput();a.equal(nodos.agregar.disabled,true);
 campo("vanos").value=0;nodos.datos.oninput();a.equal(nodos.agregar.disabled,false);
 for(const t of tabs){t.onclick();nodos.agregar.onclick()}
 a.equal(nodos.partidas.children.length,3);
 a.equal(nodos.excel.disabled,false);await nodos.excel.onclick();
 a.equal(hojas.length,2);a.equal(hojas[0].rango.values[1][13],126);
 a.equal(hojas[1].rango.values[2][8],2160);a.equal(hojas[1].rango.values[3][8],2750);
 a.ok(nodos.estado.textContent.startsWith("Se crearon"));
 nodos.partidas.children[0].children[2].onclick();a.equal(nodos.partidas.children.length,2);
});
