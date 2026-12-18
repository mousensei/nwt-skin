// Package only resources that differ from the stock client. Never traverse user data.
const fs=require("fs"),path=require("path"),crypto=require("crypto"),assert=require('assert/strict')
const [baseline,stock,light,dark,out]=process.argv.slice(2)
const hash=b=>crypto.createHash('sha256').update(b).digest('hex').toUpperCase()
const {original}=JSON.parse(fs.readFileSync(baseline,'utf8').replace(/^\uFEFF/,''))
const roots=[stock,light,dark]
const legacy=new Map(fs.readFileSync(path.join(__dirname,'legacy.tsv'),'utf8').trim().split(/\r?\n/).map(s=>{const [f,...h]=s.split('\t');return [f,h]}))
const paths=new Set(Object.keys(original))
const extra='ChatFullBkg ChatRightBkg GroupAvatar26 GroupAvatar34 GroupAvatar46 GroupAvatar76 MainRightBkg MenuDialogBkg NwtAddStates NwtContentSurface NwtMainSurface NwtToolButton OptionRightBkg NwtRecvText NwtSendText'
for(const f of extra.split(' '))paths.add('res\\ShiYeLine\\image\\'+f+'.png')
const groupBubble='res\\ShiYeLine\\image\\NwtGroupRecvText.png'
assert.equal(paths.size,531)
const rows=[],blobs=new Map()
// Preserve exact UTF-8 bytes, BOM and line endings. Reuse original lines by index.
function diff(a,b){
 const chunks=x=>x.toString('utf8').split(/(?<=\n)/)
 const lines=chunks(a); assert(Buffer.from(lines.join('')).equals(a))
 const tokens=chunks(b).map(s=>{const i=lines.indexOf(s);return i>=0?String(i):'+'+s})
 assert(Buffer.from(tokens.map(s=>s[0]=='+'?s.slice(1):lines[Number(s)]).join('')).equals(b))
 return Buffer.from(tokens.join('\0'),'utf8')
}
for(const file of [...paths].sort().concat(groupBubble)){
 assert(/^(?:res|skin)\\ShiYeLine\\(?:[\w.-]+\\)*[\w.-]+\.(xml|png|gif|jpg)$/.test(file))
 const data=roots.map(r=>fs.existsSync(path.join(r,file))?fs.readFileSync(path.join(r,file)):null)
 if(legacy.has(file) && legacy.get(file)[0]!=='upgrade')data[1]=data[2]=data[0]
 // The shared config must retain the original menu metrics and its UTF-8 BOM.
 if(file==='res\\ShiYeLine\\value\\config.xml'){
   const xml=data[0].toString('utf8')
   assert.equal((xml.match(/<DialogRadius>0<\/DialogRadius>/g)||[]).length,1)
   data[1]=data[2]=Buffer.from(xml.replace('<DialogRadius>0</DialogRadius>','<DialogRadius>8</DialogRadius>'),'utf8')
 }
 const digests=data.map(x=>x?hash(x):'-')
 assert.equal(digests[0],original[file]||'-',file)
 const row=[file,...digests]
 for(const i of [1,2]){
  if(file===groupBubble && i===1)assert.equal(data[i],null)
  else assert(data[i])
  if(file.endsWith('.xml'))assert(!/<SkinImageView\b[^>]*\bImage="GroupAvatar/.test(data[i].toString()),file)
  if(digests[i]===digests[0]){row.push('-');continue}
  const content=file.endsWith('.xml')?diff(data[0],data[i]):data[i]
  if(file.endsWith('.xml')){
   const xml=content.toString()
   const user=require('os').userInfo().username
   assert(!/[A-Z]:\\Users\\|NWT_Test|[A-Z]:\\内网通|192\.168\.\d+\./i.test(xml),file)
   if(user.length>=4)assert(!xml.toLowerCase().includes(user.toLowerCase()),file)
  }
  const key=hash(content);blobs.set(key,content);row.push(key)
 }
 if(legacy.has(file))row.push(...legacy.get(file).filter(h=>h!=='upgrade'))
 rows.push(row.join('\t'))
}
fs.mkdirSync(out,{recursive:true})
for(const [key,content] of blobs)fs.writeFileSync(path.join(out,key),content)
fs.writeFileSync(path.join(out,'resources.tsv'),rows.join('\n'))
console.log(rows.length,'resources,',blobs.size,'unique changes')
