#if UNITY_EDITOR
using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
public partial class Orbit {
 public void BombTrial(){
 if(ground==null)Start();
 testing=true;var old=Physics.simulationMode;Physics.simulationMode=SimulationMode.Script;
 try{
 foreach(int level in new[]{1,6,12}){
 stage=level;ResetBoard();mode=1;Physics.SyncTransforms();
 var bombs=toys.FindAll(a=>a.id==8);
 // Stress the active time cap with the maximum retry allowance, freeze and a clock.
 seconds=limit=Budget()+Retry(99);Boost(2);
 var timer=toys.Find(t=>t.id==9);
 if(timer!=null){Eat(timer);toys.Remove(timer);}
 int frames=0;
 while(seconds>0&&frames<5600){
 AdvanceTimer(1f/60);effects[2]=Max(0,effects[2]-1f/60);frames++;}
 Debug.Log("DASH CAP stage="+level+" seconds="+frames/60f+" maxRetry="+Retry(99));
 stage=level;ResetBoard();mode=1;Physics.SyncTransforms();bombs=toys.FindAll(a=>a.id==8);
 var bomb=bombs[0];var start=bomb.rb.position;
 void Tick(){FixedUpdate();Physics.Simulate(Time.fixedDeltaTime);}
 for(int i=0;i<45;i++)Tick();
 bool safe=mode==1;
 var resting=bomb.rb.position;
 if(level==6){bomb.rb.AddForce(Vector3.right*.8f,ForceMode.VelocityChange);for(int i=0;i<38;i++)Tick();}
 float moved=V.Distance(bomb.rb.position,resting);
 safe&=mode==1;
 // Track the moving ball with a grown opening so roll-off isn't mistaken for a swallow.
 lv=6;radius=Radius(lv);
 for(int i=0;i<240&&mode==1;i++){pit=bomb.rb.worldCenterOfMass;pit.y=0;Tick();}
 bool stopped=mode==5&&Time.timeScale==0&&seconds==limit;
 Continue();
 Debug.Log("BUBBLE stage="+level+" count="+bombs.Count+" start="+start+" rest="+resting+" moved="+moved+" safe="+safe+" failed="+stopped+" reset="+(stage==level&&mode==0)+" audio="+voices[0].clip.samples+","+voices[1].clip.samples);
 }
 }finally{Time.timeScale=1;Physics.simulationMode=old;testing=false;}
 }
 public void Trial(){
 if(ground==null)Start();
 testing=true;
 var old=Physics.simulationMode;Physics.simulationMode=SimulationMode.Script;
 try{
 sensitivity=1;anchor=Vector2.zero;
 float mid=Stick(Vector2.right*16).magnitude;
 float full=Stick(Vector2.right*140).magnitude;
 float reverse=Stick(Vector2.right*105).x;
 Debug.Log("STICK 16="+mid+" full="+full+" reverse="+reverse);
 foreach(int level in new[]{1,6,12}){
 stage=level;ResetBoard();mode=1;Physics.SyncTransforms();
 // Baseline route benchmark excludes random hazards.
 toys.RemoveAll(a=>{if(a.id!=8)return false;a.tr.gameObject.SetActive(false);Destroy(a.tr.gameObject);Destroy(a.shadow.gameObject);return true;});
 int bank=0,required=0,optional=0;
 foreach(var t in toys){if(Category(t.id)>=0){if(t.id!=36)required+=t.points;}else if(t.id!=8&&t.id!=9){bank+=t.points;optional++;}}
 Debug.Log("BAKERY items="+toys.Count+" other="+optional+" available="+bank+" requiredOnly="+required+" cake="+Need(cakeLevel));
 string initial=string.Join(",",inventory);
 int ticks=0;float dt=Time.fixedDeltaTime,elapsed=0,cleanup=0;
 void Tick(V direction){
 Drive(direction,dt);FixedUpdate();Physics.Simulate(dt);ticks++;elapsed=ticks*dt;
 }
 void Visit(V to,float wait){
 to.y=0;
 for(int f=0;f<1500&&Remaining>0;f++){V v=to-pit;if(v.magnitude<.046f)break;Tick(V.ClampMagnitude(v*7,1));}
 for(int f=0;f<wait/dt&&Remaining>0;f++)Tick(V.zero);
 }
 foreach(int i in path){
 V p=stops[i];
 if(i<TowerCount){
 Visit(p,.47f);Visit(p+new V(.22f,0,.16f),.11f);Visit(p-new V(.21f,0,.16f),.24f);
 }else Visit(p,.66f);
 }
 cleanup=elapsed;int left=Remaining;
 for(int i=0;i<300&&Remaining>0&&elapsed<105;i++)Visit(Suggest(),.26f);
 int[] live=new int[5];
 foreach(var a in toys){int cat=Category(a.id);if(cat>=0){live[cat]++;if(Remaining<=4)Debug.Log("STRAY "+a.id+" "+a.rb.position);}}
 Debug.Log("DASH stage="+level+" initial="+initial+" sweep="+cleanup+" cleanupObjects="+left+" score="+score+" time="+elapsed+" clockDelta="+(seconds-limit)+" remaining="+string.Join(",",targets)+" physical="+string.Join(",",live));
 }
 }finally{Physics.simulationMode=old;testing=false;}
 }
}
#endif
