using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Factory {
 // Rind, pith and individual segments share one colour mesh.
 void Slice(int peel,int pulp,int light,bool kiwi){
 Disc(0,.084f,0,.48f,.084f,peel);Disc(0,.163f,0,.437f,.012f,kiwi?light:cream);
 int n=kiwi?14:9;
 for(int i=0;i<n;i++){
 float t=2*PI*i/n;
 for(int j=0;j<3;j++){
 float a=t+.024f+j*(2*PI/n-.048f)/3,b=t+.024f+(j+1)*(2*PI/n-.048f)/3;
 V u=new V(Sin(a),0,Cos(a)),v=new V(Sin(b),0,Cos(b)),c=V.up*.178f;
 float inner=kiwi?.134f:.052f;
 Quad(c+u*inner,c+u*.394f,c+v*.394f,c+v*inner,i%2==0?pulp:light,V.up);}
 if(kiwi)Ball(.231f*Sin(t),.18f,.231f*Cos(t),.018f,.008f,.027f,night,6);
 }
 Disc(0,.177f,0,kiwi?.133f:.051f,.009f,cream);
 }
 void Market(int id){
 if(id==27)Slice(0xfec402,0xffde31,0xffeb61,false);
 if(id==28)Slice(0xff6b08,0xff9723,0xffb134,false);
 if(id==29)Slice(0x9b5825,0x74c728,0x9cd536,true);
 if(id==30){
 Ball(0,.438f,0,.47f,.438f,.47f,0xff8815,16);
 Disc(0,.879f,0,.063f,.059f,0x588525);
 Ball(.146f,.901f,.021f,.177f,.045f,.084f,0x65c032,10);
 Ball(-.088f,.898f,-.067f,.095f,.032f,.063f,0x328152);}
 if(id==31){
 Ball(0,.45f,0,.471f,.45f,.471f,0x4557be,16);
 Disc(0,.891f,0,.125f,.014f,0x222b64);
 for(int j=0;j<5;j++){float a=j*PI*.4f;
 Ball(.134f*Sin(a),.878f,.134f*Cos(a),.058f,.036f,.054f,0x737dce,8);}}
 if(id==32){
 Ball(0,.39f,0,.404f,.386f,.418f,red,16);
 for(int i=0;i<6;i++){
 float t=i*PI/3;
 Ball(.148f*Sin(t),.755f,.148f*Cos(t),.119f,.054f,.11f,0x46b734,8);
 for(int j=0;j<2;j++){
 float a=t+j*.46f,r=j==0?.39f:.323f;
 Ball(r*Sin(a),.471f-j*.3f,r*Cos(a),.027f,.041f,.027f,cream,6);}}
 Disc(0,.798f,0,.048f,.063f,0x427a20);}
 if(id>=33&&id<=35){
 Ball(0,.475f,0,.475f,.475f,.475f,id==33?0x142034:id==34?0xf02a2b:lemon,18);
 Disc(0,.929f,0,.224f,.026f,ice);
 if(id==35)Box(0,.96f,0,.026f,.009f,.135f,night);
 else{
 for(int j=-1;j<=1;j++)Box(0,.961f,.116f*j,.078f,.009f,.019f,night);
 for(int j=-1;j<=1;j+=2){
 Box(.075f,.961f,j*.059f,.019f,.009f,.058f,night);
 if(id==33)Box(-.075f,.961f,j*.059f,.019f,.009f,.058f,night);}}
 }}
}
