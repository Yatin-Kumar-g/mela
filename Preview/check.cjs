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

// Check one visitor's journey and the wait through a full wheel rotation cycle.
assert(run("visit(0,4,0,0).state==='arriving'"));
assert(run("visit(0,4,1,1.5).state==='waiting'"));
assert(run("visit(0,4,2,2.2).state==='advancing'"));
assert(run("visit(0,4,4,4.7).state==='paying'"));
assert(run("visit(0,4,5,5).state==='leaving'"));
assert(run("visit(0,4,8,8)===null"));
assert(run("visit(3,10,10,12).slot===0 && visit(3,10,10,35).state==='waiting'"));
assert(run("visit(3,10,10,36.8).state==='paying'"));
assert(run("visit(3,10,11,37.1).state==='boarding'"));
assert(run("visit(3,10,20,49).state==='riding'"));
assert(run("visit(3,10,20,67.2).state==='unloading'"));
assert(run("visit(3,10,20,68).state==='leaving'"));
assert(run(`(()=>{
 for(const i of [0,3])for(let ms=0;ms<73000;ms+=25){
  const paid=bills(i,ms);
  let last=-1;
  for(let id=paid;id<paid+7;id++){
   const guest=visit(i,id,paid,ms/1000);
   if(guest?.slot===undefined)continue;
   if(guest.slot-last<.999)return false;
   last=guest.slot;
  }
  if(ms%1000===975 && bills(i,ms+25)>paid &&
     visit(i,paid,paid,ms/1000).state!=='paying')return false;
 }
 return true
})()`));
assert(run("labels[3].textContent===money(f.gross[3])"));
assert(run("labels[0].textContent===money(f.gross[0])"));
canvas.setPointerCapture=()=>{};
run('c.onpointerdown({pointerId:1,button:0,clientX:300,clientY:150});c.onpointermove({pointerId:1,clientX:200,clientY:100})');
assert(run('camera.x>580 && camera.y>315'));
run('c.onpointerdown({pointerId:2,button:0,clientX:400,clientY:100});c.onpointermove({pointerId:2,clientX:500,clientY:100})');
assert.equal(run('camera.zoom'),1.5);
run('c.onpointerup({pointerId:1});c.onpointercancel({pointerId:2});draw(2000)');
assert(run("pointers.size===0 && parseFloat(labels[3].style.left)===tagPosition(3)[0]"));
run("$('#centre').onclick()");
assert(run('camera.x===580 && camera.y===315 && camera.zoom===1'));
run('c.onwheel({deltaY:-120,clientX:422,clientY:195,preventDefault(){}})');
assert(run('camera.zoom>1'));
run('moveTo(979,290);zoomAt(1.55);draw(5000)');
if(process.argv[2])fs.writeFileSync(process.argv[2]+'.zoom.png',canvas.toBuffer('image/png'));
console.log('Passed visitor route, order, payment, counter tag, drag, pinch, reset and wheel zoom checks.');
