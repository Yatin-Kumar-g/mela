// Run from the repository root with Node. Optional @napi-rs/canvas for a PNG.
const fs = require('node:fs'), vm = require('node:vm'), assert = require('node:assert/strict');
const code = fs.readFileSync('Preview/Mela.html','utf8').split('<script>')[1].split('</script>')[0];
const canvas = process.argv[2] ? require('@napi-rs/canvas').createCanvas(844,390) : {getContext:()=>new Proxy({},{get:()=>()=>{}})};
let now=1000000, data;
function boot(hash=""){
 const nodes={canvas}, buttons=[];
 const context=vm.createContext({
  location:{hash},Date:{now:()=>now},innerWidth:844,innerHeight:390,devicePixelRatio:1,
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

function advance(ms){
 now+=ms;
 run('tick();ui();save();draw(2026)');
}
advance(999);
assert.equal(run('f.sold[3]'),0);
advance(1);
assert.equal(run('f.t[3]'),500);
advance(9000);
assert.equal(run('f.sold[3]'),10);
assert.equal(run('f.gross[3]'),5000);
assert.equal(run('turns(phase())'),0);
advance(1000);
for(let lap=1;lap<=5;lap++){
 advance(4000);
 assert.equal(run('turns(phase())'),lap);
 assert.equal(run('f.t[3]'),5000);
 if(lap===2){
  run=boot();
  assert.equal(run('turns(phase())'),2);
  if(process.argv[2]){
   run('draw(2026)');
   fs.writeFileSync(process.argv[2]+'.ride.png',canvas.toBuffer('image/png'));
  }
 }
}
assert.match(run("$('#goal').innerHTML"),/Unloading/);
advance(2500);
if(process.argv[2])fs.writeFileSync(process.argv[2]+'.exit.png',canvas.toBuffer('image/png'));
advance(2500);
assert.equal(run('phase()'),0);
assert.equal(run('f.sold[3]'),10);
assert.equal(run('f.sold[1]'),36);
assert.equal(run('f.sold[2]'),36);
advance(1000);
assert.equal(run('f.sold[3]'),11);
run("labels[3].onclick();$('#sell').onclick();$('#hire').onclick()");
assert.equal(run('f.t[3]'),0);
assert.equal(run('f.gross[3]'),5500);
now+=7500000;
run=boot();
assert.equal(run('f.sold[3]'),2011);
assert.equal(run('f.gross[3]'),1005500);
assert.equal(run('f.sold[1]'),37);
console.log('Passed ticket timing, five turns, mid-ride save, unloading, second batch and offline billing.');

const normalSave=data;
run=boot('#wheel');
assert.equal(run('open()'),4);
advance(16000);
assert.equal(run('f.sold[3]'),10);
assert.equal(data,normalSave);
console.log('Practice mode leaves saved progress untouched.');
