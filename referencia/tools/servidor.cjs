// Servidor local. Requiere un certificado de desarrollo válido para localhost.
const fs=require("node:fs"), https=require("node:https"),path=require("node:path");
const dir=path.join(require("node:os").homedir(),".office-addin-dev-certs");
const archivos={"/index.html":"text/html","/motor.js":"text/javascript","/panel.js":"text/javascript","/estilo.css":"text/css"};
const cert=fs.readFileSync(path.join(dir,"localhost.crt"));
const key=fs.readFileSync(path.join(dir,"localhost.key"));
https.createServer({cert,key},(req,res)=>{
  const uri=req.url.split("?")[0];
  if(!Object.hasOwn(archivos,uri)){res.writeHead(404);res.end();return}
  res.setHeader("Content-Type",archivos[uri]+"; charset=utf-8");
  res.end(fs.readFileSync(path.join(__dirname,"..","src",uri.slice(1))));
}).listen(3000,"127.0.0.1",()=>console.log("https://localhost:3000/index.html"));
