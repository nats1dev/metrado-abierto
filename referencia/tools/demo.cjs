const fs=require("node:fs"),path=require("node:path");
const leer=n=>fs.readFileSync(path.join(__dirname,"..","src",n),"utf8");
const html=leer("index.html").replace(/<script src="https:.*?<\/script>/,"")
 .replace(/<link rel="stylesheet".*?>/,()=>"<style>"+leer("estilo.css")+"</style>")
 .replace(/<script src="(.*?)"><\/script>/g,(_,n)=>"<script>"+leer(n)+"</script>");
fs.writeFileSync(path.join(__dirname,"..","..","MetradoAbierto.html"),html);
