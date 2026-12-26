using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using System.Collections.Generic;

public partial class Orbit {
 bool testing=false,guided;
 readonly float[] dwell=new float[TowerCount];
 float routeTime,roundLeft;
 int[] path;
 int Budget()=>tier==2?75:tier==1?78:82;
 int Retry(int n)=>tier==1?Min(n,2)*4:tier==2?Min(n,3)*4:Min(n,1)*4;
 int Bonus()=>Retry(attempts);
 float Speed(float zoom,int level)=>Max(1.19f,1.3f-level*.0135f)*Lerp(.56f,.96f,Clamp01((zoom-1)/1.12f));
 void Drive(V v,float dt){
 float speed=Speed(wide?2.12f:span,lv)*pace*(effects[1]>0?1.32f:1);
 velocity=V.Lerp(velocity,v*speed,1-Exp(-dt*(v.sqrMagnitude>0?(held?18:10):32)));
 span=MoveTowards(span,1+Min(1.56f,(radius-.32f)*1.42f),dt*.21f);
 }
 // Shortest time on a two-phase graph: visit enough distinct stacks, then select produce.
 // Keep the cheapest arrival for each visited set and last location.
 void Plan(int first=-1){
 const int towers=TowerCount;
 var costs=new Dictionary<int,float>{{31,0}};
 var prev=new Dictionary<int,int>();
 int steps=stops.Length;
 for(int j=0;j<steps;j++){
 var next=new Dictionary<int,float>();
 int l=0;while(Need(l+1)<=Min(j,towers)*129)l++;
 float speed=Speed(1+(Radius(l)-.32f)*1.42f,l);
 foreach(var entry in costs){
 int mask=entry.Key>>5,last=entry.Key&31;
 V p=last==31?V.zero:stops[last];
 for(int k=j<towers?0:towers;k<(j<towers?towers:steps);k++){
 if((mask&(1<<k))!=0||j==0&&first>=0&&first!=k)continue;
 int key=((mask|(1<<k))<<5)+k;
 float time=entry.Value+V.Distance(p,stops[k])/speed+(k<towers?1.9f:1.15f);
 if(next.TryGetValue(key,out float best)&&best<=time)continue;
 next[key]=time;prev[key]=entry.Key;
 }}
 costs=next;
 }
 routeTime=float.MaxValue;int cursor=0;
 foreach(var e in costs)if(e.Value<routeTime){routeTime=e.Value;cursor=e.Key;}
 path=new int[steps];for(int j=steps-1;j>=0;j--){path[j]=cursor&31;cursor=prev[cursor];}
 }
 void Observe(){
 for(int i=0;i<TowerCount;i++)if((pit-stops[i]).sqrMagnitude<.235f)dwell[i]+=Time.fixedDeltaTime;
 }
 // Early guidance prioritises full towers. After growth, poll live positions,
 // including fallen pieces far away from their original group.
 V Suggest(){
 if(Remaining>10&&lv<goalLevel){
 foreach(int i in path){
 if(i>=TowerCount||dwell[i]>=1.4f)continue;
 int count=0;foreach(var a in toys)if(a.park!=null&&a.park.origin==stops[i])count++;
 if(count<15)continue;
 if(dwell[i]<.55f)return stops[i];
 return stops[i]+(dwell[i]<1?new V(.22f,0,.16f):new V(-.21f,0,-.16f));
 }}
 float cost=float.MaxValue;V best=pit;
 foreach(var a in toys){
 int cat=Category(a.id);
 bool gather=lv<cakeLevel&&targets[4]>0;
 if(cat==4&&gather)continue;
 if(cat<0&&(!gather||a.id==8||a.id==9||Remaining>18||a.fit>radius))continue;
 if(cat>=0&&targets[cat]==0)continue;
 V p=a.rb.position;p.y=0;
 float d=V.Distance(p,pit)+(a.falling?2:0)+(cat>=2&&lv<goalLevel?22:0);
 if(cat<0)d=(d+.24f)/Sqrt(a.points);
 if(d<cost){cost=d;best=p;}
 }
 return best;
 }
 void Guide(float x,float y,float r,float h){
 V p=Suggest();
  p.y=0;V screen=cam.WorldToScreenPoint(p)/scaleUI;
 Vector2 dir=new Vector2(screen.x-x,h-screen.y-y);
 if(dir.magnitude<r*.3f){Text(new Rect(x-57,y-12,114,24),lv<goalLevel?"扫过塔底":"停一下",12,0xa4ffdd);return;}
 dir.Normalize();
 float edge=r/Max(1,Mathf.Sqrt(dir.x*dir.x+dir.y*dir.y/.57f));
 for(int i=0;i<4;i++){
 float offset=wide?edge+9+i*7:edge*(.32f+i*.16f);
 Vector2 a=new Vector2(x,y)+dir*offset;
 float dot=2+i*.62f;Panel(new Rect(a.x-dot,a.y-dot,2*dot,2*dot),0x64ffcf);}
 }
}
