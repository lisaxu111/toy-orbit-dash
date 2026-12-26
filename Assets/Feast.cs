using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using System.Collections.Generic;

public partial class Orbit {
 int score,lastGain,attempts;float gainTime;
 int cycle=>(stage-1)%12+1;
 int tier=>cycle==12?2:cycle==6?1:0;
 int normal=>(cycle-1)%6;
 int goalLevel=>4+tier;
 int cakeLevel=>7+(tier>0?1:0);
 const float Tiny=.83f;
 string difficulty=>tier==2?"Super Hard":tier==1?"Hard":"普通";
 static readonly int[] titles={14,15,22,23,36};
 static readonly string[] names={"寿司","马卡龙","南瓜","冬瓜","蛋糕"};
 static int Category(int kind)=>kind==14?0:kind>=15&&kind<=17?1:kind==22?2:kind==23?3:kind==36?4:-1;
 static int Value(float volume){
 if(volume<.017f)return 1;
 if(volume<.031f)return 2;
 if(volume<.056f)return 3;
 if(volume<.10f)return 5;
 if(volume<.18f)return 8;
 if(volume<.32f)return 12;
 if(volume<.57f)return 18;
 if(volume<.90f)return 26;
 return 36;}
 static float Volume(V s)=>s.x*s.y*s.z;
 const float mini=.90f;
 void Snack(int kind,float x,float z,float width,float turn=0){
 Put(kind,x,z,turn,kind,kind>=14&&kind<=17?width*mini:width);}
 void Pile(V p,int seed,bool soda=false){
 var group=new Pavilion(new List<Factory.Part>(),p,0);parks.Add(group);
 int[] layers=soda?new[]{3,3,3,3,3,3}:new[]{6,5,4,4,3,3,3,2,2,1};
 float pitch=soda?.148f*Tiny:.23f*mini*Tiny;
 for(int j=0;j<layers.Length;j++){
 int n=layers[j];float m=(n-1)*.5f;
 for(int i=0;i<n;i++)for(int k=0;k<n;k++){
 int kind=soda?seed:seed%2==0?14:15+(seed/2)%3;
 Snack(kind,p.x+(i-m)*pitch,p.z+(k-m)*pitch,soda?.268f:.233f);
 var a=toys[toys.Count-1];a.tr.position+=V.up*(j*Tiny*(soda?.2795f:.1575f*mini));a.park=group;
 a.shadow.gameObject.SetActive(j==0);group.parts.Add(a.rb);
 }}}
 const int TowerCount=4;
 // One item per tray. Keep neighbouring centres clear of the 7 x 7 footprint.
 void Tray(float x,float z,int kind){
 const float pitch=.142f;
 float width=kind==4?.224f:kind==3||kind==7?.207f:kind==32?.193f:.174f;
 for(int row=-3;row<=3;row++)for(int col=-3;col<=3;col++)
 Snack(kind,x+pitch*col,z+pitch*row,width);
 }
 void Trays(){
 int[] kinds={27,25,31,28,30,33,4,7,29,32,34,3};
 for(int i=0;i<4;i++){
 float x=i<2?-1:1,z=i%2==0?-1:1;
 int index=(i+cycle-1)%4;
 Tray(x*1.53f,z*1.53f,kinds[index]);
 Tray(x*4.26f,z*1.46f,kinds[4+index]);
 Tray(x*1.46f,z*4.26f,kinds[8+index]);}
 Tray(-7.32f,0,35);Tray(7.32f,0,32);
 }
 // Four towers followed by two produce locations.
 V[] stops=new V[TowerCount+2];
 void Layout(){
 Random.State prior=Random.state;Random.InitState(477+cycle*101);
 ground.Pose(pit,radius);
 for(int i=0;i<24;i++){float t=i*2*PI/24;
 Snack(i%2==0?15+(i/2)%3:14,.721f*Sin(t),.721f*Cos(t),.23f,i*24);}
 int[] menu={37,27,31,38,41,14,30,40,19,28,32,44,39,42,43,24};
 for(int i=0;i<32;i++){float t=i*PI/16;
 Snack(menu[i%menu.Length],.962f*Sin(t),.962f*Cos(t),.218f);}
 for(int i=0;i<38;i++){float t=i*PI/19;
 Snack(new[]{25,18,26,37,29,43,41,38}[i%8],1.192f*Sin(t),1.192f*Cos(t),.204f);}
 Park(0,-5.5f,0,22);Park(1,5.5f,0,-12);Park(2,0,5.75f,16);Stack(0,-5.55f);
 float gap=2.48f+.12f*tier+.035f*normal;
 float sign=cycle%2==0?-1:1;
 stops[0]=new V(0,0,-gap);stops[1]=new V(gap,0,0);
 stops[2]=new V(0,0,gap);stops[3]=new V(-gap,0,0);
 stops[4]=new V(-sign*gap,0,gap);stops[5]=new V(sign*gap,0,-gap);
 Snack(36,sign*gap,gap,(Radius(cakeLevel-1)+.029f)/.493f);
 Stack(-sign*gap,-gap);
 for(int i=0;i<4;i++){
 float x=i==0||i==3?-1:1,z=i<2?1:-1;
 if(i%2==0)Pile(new V(x*5.65f,0,z*5.65f),18+i/2,true);
 else Garage(i==3?2:1,x*5.68f,z*5.68f,i);
 for(int j=0;j<2;j++)Pile(new V(x*(j==0?3.9f:2.5f),0,z*(j==0?2.55f:3.9f)),18+j,true);
 }
 for(int i=0;i<TowerCount;i++){
 V p=stops[i];Pile(p,i+cycle);
 for(int j=0;j<24;j++){
 float a=j*PI/12;int kind=new[]{24,18,25,26,19,37,38,39,40,41,42,43,44}[(j+i+cycle)%13];
 Snack(kind,p.x+Sin(a)*.876f,p.z+Cos(a)*.876f,.217f,j*26);}
 if(i>=2)continue;
 V g=stops[TowerCount+i];
 float diameter=new[]{.949f,1.085f,1.224f}[tier]+(tier==0?.009f*normal:0);
 Snack(i==0?22:23,g.x,g.z,diameter,i*43);
 }
 Trays();
 // Two rows of dessert counters break up the otherwise empty perimeter.
 for(int side=0;side<4;side++)for(int j=-15;j<=15;j++){
 if((side==1&&j>=-2)||(side==3&&Abs(j)<3))continue;
 for(int lane=0;lane<2;lane++){
 float a=side*PI/2,r=7.33f+lane*.43f,t=j*.415f;
 int kind=37+((j+15)/4+side+cycle+lane)%8;
 Snack(kind,Sin(a)*r+Cos(a)*t,Cos(a)*r-Sin(a)*t,.389f,side*90);
 }}
 
 Random.state=prior;
 Hazards();Scatter(9,tier==0?2:1);
 }
}
