// Run from the repository root with Node. Optional @napi-rs/canvas for a PNG.
const fs = require('node:fs'), vm = require('node:vm'), assert = require('node:assert/strict');
const code = fs.readFileSync('Preview/Mela.html','utf8').split('<script>')[1].split('</script>')[0];
const canvas = process.argv[2] ? require('@napi-rs/canvas').createCanvas(844,390) : {getContext:()=>new Proxy({},{get:()=>()=>{}})};
let now=1000000, data;
function boot(){
 const nodes={canvas}, buttons=[];
 const context=vm.createContext({
  Date:{now:()=>now},innerWidth:844,innerHeight:390,devicePixelRatio:1,
  document:{querySelector:s=>nodes[s]??={append:b=>buttons.push(b)},createElement:()=>({style:{}})},
  localStorage:{setItem:(k,v)=>data=v,getItem:()=>data},
  setTimeout(){},clearTimeout(){},setInterval(){},requestAnimationFrame(){}
 });
 vm.runInContext(code,context);
 return expression=>vm.runInContext(expression,context);
}
let run=boot();
run('draw(1)');
assert(run("$('#up').disabled===false && labels[2].hidden"));
now+=1000;
run("tick();ui();$('#sell').onclick();$('#up').onclick();$('#hire').onclick()");
assert.equal(run('f.cash'),1720);
now+=9000000;
run=boot();
assert.equal(run('f.cash'),577720);
run=boot();
assert.equal(run('f.cash'),577720);
for(let i=1;i<4;i++){
 run('labels['+i+'].onclick()');
 assert.equal(run("$('#up').disabled"),false);
 run("$('#up').onclick()");
}
assert.equal(run('open()'),4);
run('draw(2026)');
if(process.argv[2])fs.writeFileSync(process.argv[2],canvas.toBuffer('image/png'));
console.log('Passed collection, upgrade, hiring, offline cap, reload, expansion and rendering calls.');
