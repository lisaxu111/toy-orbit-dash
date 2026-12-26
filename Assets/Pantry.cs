using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Factory {
 // Food models sit on y=0. The small sweets share a flat stacking surface.
 void Food(int kind){
 if(kind==14){ // salmon maki
 Disc(0,.325f,0,.477f,.325f,0x103933);
 for(int j=0;j<16;j++){
 float a=j*PI/8;
 Ball(.468f*Sin(a),.326f,.468f*Cos(a),.012f,.258f,.012f,j%2==0?0x245048:0x193d39,5);}
 Disc(0,.644f,0,.419f,.016f,0xfff3dc);
 Box(-.075f,.662f,.053f,.159f,.009f,.144f,0xff7449);
 Box(.167f,.66f,.042f,.072f,.01f,.142f,0x7fb82a);
 Box(-.005f,.662f,-.171f,.17f,.009f,.062f,lemon);
 for(int i=-1;i<=1;i++)Box(-.074f,.673f,.055f+i*.08f,.143f,.004f,.008f,0xffc49e);
 for(int i=0;i<23;i++){
 float a=2*PI*i/23f;
 Ball(.352f*Sin(a),.658f,.352f*Cos(a),.038f,.023f,.059f,i%3==0?0xffe5bd:ice,6);}
 for(int i=0;i<4;i++)Ball(.11f*i-.19f,.684f,-.096f,.017f,.009f,.032f,i%2==0?night:cream,6);
 }else if(kind>=15&&kind<=17){
 int shell=new[]{0xff71a2,0x70d9ac,0xc18af9}[kind-15],foot=new[]{0xe94879,0x33b897,0x905bdc}[kind-15];
 Turn(0,.333f,0,.446f,.098f,0xfff1d5,32,.018f,8);
 for(int i=-1;i<=1;i+=2){
 Turn(0,.335f+i*.187f,0,.476f,.148f,shell,28);
 Turn(0,.335f+i*.11f,0,.464f,.032f,foot,44,.033f,18);
 for(int j=0;j<12;j++)Ball(.452f*Cos(j*PI/6),.335f+i*.111f,.452f*Sin(j*PI/6),.04f,.035f,.04f,shell,6);}
 }else if(kind==18||kind==19){
 int glass=kind==18?0x0bb7ce:0xff7221;
 Disc(0,.351f,0,.254f,.351f,glass);Disc(0,.367f,0,.261f,.171f,cream);
 Ball(0,.653f,0,.253f,.164f,.253f,glass,14);
 Disc(0,.828f,0,.132f,.136f,glass);Disc(0,.977f,0,.157f,.06f,red);
 Ball(0,.378f,-.256f,.122f,.12f,.028f,glass);Ball(-.029f,.4f,-.277f,.043f,.044f,.012f,ice);
 Disc(0,.193f,0,.258f,.019f,gold);
 for(int j=0;j<12;j++){float a=j*PI/6;Ball(.154f*Sin(a),.977f,.154f*Cos(a),.015f,.047f,.015f,0xb82f37,5);}
 }else if(kind==20){ // pillow loaf
 Box(0,.26f,0,.494f,.26f,.355f,0xd8772b,.82f);
 for(int j=-1;j<=1;j++){
 Ball(.297f*j,.391f,0,.203f,.18f,.348f,0xffb54e,16);
 for(int k=-1;k<=1;k++)Ball(.297f*j+k*.045f,.566f,.032f*k,.013f,.008f,.033f,cream,8);}
 }else if(kind==21){
 Box(0,.111f,0,.425f,.111f,.398f,0xcc6525,.84f);
 Box(0,.211f,0,.381f,.027f,.358f,0xffdf95);
 for(int j=-1;j<=1;j+=2){
 Ball(.213f*j,.108f,.29f,.256f,.107f,.195f,0xc86a31,16);
 Ball(.21f*j,.213f,.29f,.21f,.025f,.154f,0xffdf95);}
 Box(0,.26f,.005f,.108f,.027f,.098f,0xffba13);
 }else if(kind==22){
 for(int i=0;i<10;i++){float a=i*.6283185f;
 Ball(.25f*Cos(a),.377f,.25f*Sin(a),.245f,.375f,.245f,i%2==0?0xff7e14:0xff9722,14);}
 Disc(0,.723f,0,.068f,.129f,0x728432);
 Ball(.107f,.749f,.014f,.144f,.027f,.074f,0x59aa33);
 }else if(kind==23){
 Ball(0,.393f,0,.49f,.397f,.406f,0x39a979,24);
 for(int j=-3;j<=3;j++){
 float a=j*.411f;
 for(int i=-5;i<=5;i++){
 float t=i*.235f;Ball(.488f*Sin(t),.393f+.393f*Cos(t)*Cos(a),.401f*Cos(t)*Sin(a),.026f,.019f,.019f,0xa6e9a1,6);}}
 Rod(new V(.449f,.407f,0),new V(.533f,.459f,0),.036f,0x6e932b);
 }else if(kind==24){
 Turn(0,.12f,0,.416f,.12f,0xc77b32,36,.052f,14);Disc(0,.267f,0,.439f,.087f,0xffe7b2);
 Ball(0,.384f,0,.403f,.144f,.402f,0xff9ebd,16);
 for(int i=0;i<7;i++)Ball(.265f*Cos(i*.898f),.489f,.265f*Sin(i*.898f),.074f,.065f,.074f,cream,8);
 Berry(0,.559f,0,.116f);
 }else if(kind==25){
 Turn(0,.119f,0,.477f,.119f,0xf2a04c,32,.021f,10);
 for(int i=0;i<8;i++)Disc(.314f*Cos(i*.7854f),.238f,.314f*Sin(i*.7854f),.056f,.014f,0x632a22);
 Disc(0,.238f,0,.078f,.016f,0x632a22);
 }else if(kind==26){
 for(int i=0;i<12;i++){
 float a=i*PI/6;float x=.319f*Sin(a),z=.319f*Cos(a);
 Ball(x,.141f,z,.171f,.141f,.171f,0xdb7930,10);Ball(x,.218f,z,.168f,.105f,.168f,0x814027,10);
 Box(x,.318f,z,.043f,.012f,.015f,i%2==0?rose:gold);}
 }}
}
