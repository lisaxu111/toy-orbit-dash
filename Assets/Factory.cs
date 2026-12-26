using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
public partial class Factory {
 List<Vector3> pos=new List<Vector3>(), normals=new List<Vector3>();
 List<Color32> colors=new List<Color32>(); List<int> indices=new List<int>();
 const int ice=0xf5fcff,night=0x112044,sky=0x179eff,lemon=0xffba16,ruby=0xff4124,rose=0xff66a5,leaf=0x82df38,lilac=0x9651ff;
 void Point(Vector3 p,Vector3 n,int c){
 pos.Add(p);normals.Add(n);colors.Add(new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,255));}
 void Triangle(int a,int b,int c){
 Vector3 n=Vector3.Cross(pos[b]-pos[a],pos[c]-pos[a]);
 if(n.sqrMagnitude<1e-16f)return;
 if(Vector3.Dot(n,normals[a]+normals[b]+normals[c])<0){int t=b;b=c;c=t;}
 indices.Add(a);indices.Add(b);indices.Add(c);}
 void Face(int a,int b,int c,int d){Triangle(a,b,c);Triangle(a,c,d);}
 void Ball(float x,float y,float z,float w,float h,float d,int col,int n=10){
 int s=pos.Count,m=n/2+1;
 for(int j=0;j<=m;j++)for(int i=0;i<=n;i++){
 float u=i*2*PI/n,v=PI*(j/(float)m-.5f),a=Cos(u)*Cos(v),b=Sin(v),c=Sin(u)*Cos(v);
 Point(new Vector3(x+w*a,y+h*b,z+d*c),new Vector3(a/w,b/h,c/d).normalized,col);
 int p=pos.Count-1;if(j*i>0){int q=p-n-1;
 if(j==1)Face(p-1,p,q,q-1);else Face(q-1,p-1,p,q);}
 }}
 void Box(float x,float y,float z,float w,float h,float d,int col,float round=.31f){
 Vector3 r=new Vector3(w,h,d),center=new Vector3(x,y,z);
 float b=Min(w,Min(h,d))*round;
 for(int f=0;f<6;f++){
 int axis=f%3,k=(axis+1)%3,l=(axis+2)%3;
 for(int j=0;j<4;j++)for(int i=0;i<4;i++){
 Vector3 p=Vector3.zero;p[axis]=r[axis]*(f<3?1:-1);
 p[k]=(i<2?-1:1)*(r[k]-(i==0||i==3?0:b));p[l]=(j<2?-1:1)*(r[l]-(j==0||j==3?0:b));
 Vector3 core=p;for(int t=0;t<3;t++)core[t]=Clamp(p[t],b-r[t],r[t]-b);
 Vector3 n=(p-core).normalized;Point(center+core+n*b,n,col);
 int a=pos.Count-1;if(j*i>0)Face(a-5,a-4,a,a-1);}
 }}
 void Disc(float x,float y,float z,float r,float h,int col,bool wheel=false){
 int start=pos.Count;
 for(int i=0;i<=16;i++){
 float a=i*PI/8;Vector3 n=wheel?new Vector3(0,Sin(a),Cos(a)):new Vector3(Sin(a),0,Cos(a)),up=wheel?Vector3.right:Vector3.up,c=new Vector3(x,y,z);
 for(int j=0;j<6;j++){
 float sz=j==0||j==5?0:j==1||j==4?.89f:1;
 float v=j<2?-1:j==2?-.68f:j==3?.68f:1;
 Point(c+n*r*sz+up*h*v,j<2?-up:j>3?up:n,col);
 int p=pos.Count-1;if(i*j>0){if(j==1)Face(p,p-6,p-7,p-1);else Face(p-7,p-6,p,p-1);}
 }}
 }
 // Cross-sections from bow to stern, with a rolled gunwale and narrower keel.
 void Hull(float[] z,float[] w,float y,float h,int paint){
 for(int j=0;j<z.Length-1;j++){
 float a=w[j],b=w[j+1],u=z[j],v=z[j+1];
 for(int side=-1;side<=1;side+=2){
 Vector3 p=new Vector3(side*a,y+h,u),q=new Vector3(side*b,y+h,v);
 Vector3 r=new Vector3(side*b*.65f,y,v),s=new Vector3(side*a*.65f,y,u);
 Quad(p,q,r,s,paint,new Vector3(side,-.23f,0));
 Quad(p,new Vector3(0,y+h,u),new Vector3(0,y+h,v),q,paint,Vector3.up);
 Quad(s,r,new Vector3(0,y,v),new Vector3(0,y,u),paint,Vector3.down);
 }}
 foreach(int j in new[]{0,z.Length-1}){
 float a=w[j],u=z[j];
 Quad(new Vector3(-a,y+h,u),new Vector3(a,y+h,u),new Vector3(a*.65f,y,u),new Vector3(-a*.65f,y,u),paint,j==0?Vector3.back:Vector3.forward);}
 }
 void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int color,Vector3 dir){
 Vector3 n=Vector3.Cross(b-a,c-a).normalized;if(Vector3.Dot(n,dir)<0)n=-n;
 int k=pos.Count;Point(a,n,color);Point(b,n,color);Point(c,n,color);Point(d,n,color);Face(k,k+1,k+2,k+3);
 }
 void Fleet(int id){
 int mint=0x0cc5ac,navy=0x123965,orange=0xff7328;
 if(id==10||id==11){
 bool van=id==11;
 int c=van?mint:lemon;
 Box(0,.158f,0,.254f,.104f,.452f,c,.64f);
 Box(0,.121f,-.447f,.245f,.036f,.032f,ice);
 if(van){
 Box(0,.318f,.032f,.242f,.142f,.39f,ice,.46f);
 Box(0,.352f,.02f,.248f,.086f,.395f,navy,.58f);
 Box(0,.456f,.031f,.249f,.046f,.398f,ice,.83f);
 Box(0,.535f,0,.134f,.052f,.21f,orange,.55f);
 foreach(int i in new[]{-1,1}){
 Box(.074f*i,.538f,0,.014f,.055f,.214f,navy);
 Box(.248f*i,.35f,.041f,.009f,.097f,.018f,ice);
 Box(.248f*i,.35f,-.17f,.009f,.097f,.018f,ice);}
 }else{
 Box(0,.266f,.043f,.197f,.039f,.209f,night);
 Box(0,.329f,-.115f,.184f,.071f,.033f,0x36c6fc);
 Box(0,.287f,.34f,.226f,.061f,.093f,c);
 Box(0,.27f,-.319f,.048f,.01f,.107f,night);
 for(int i=-1;i<=1;i+=2)Box(.092f*i,.332f,.149f,.077f,.089f,.042f,ruby,.7f);}
 for(int i=-1;i<=1;i+=2){
 Ball(i*.159f,.204f,-.441f,.057f,.046f,.027f,0xfff4ac);
 Box(i*.159f,.173f,.445f,.064f,.034f,.016f,ruby);
 for(int j=-1;j<=1;j+=2){
 Disc(.242f*i,.112f,j*.28f,.112f,.05f,night,true);
 Disc(.294f*i,.112f,j*.28f,.069f,.008f,ice,true);
 Disc(.304f*i,.112f,j*.28f,.034f,.008f,c,true);}}
 }else{
 bool tug=id==13;
 float[] z={-.52f,-.38f,-.18f,.26f,.438f};
 float[] w=tug?new[]{.052f,.219f,.31f,.31f,.24f}:new[]{.018f,.142f,.216f,.256f,.216f};
 Hull(z,w,0,.15f,tug?navy:mint);Hull(z,w,.15f,.049f,tug?ruby:ice);
 if(tug){
 Box(0,.211f,.03f,.253f,.021f,.328f,lemon);
 Box(0,.327f,-.068f,.185f,.105f,.181f,ice);
 Box(0,.371f,-.068f,.19f,.057f,.186f,navy);
 Box(0,.45f,-.068f,.217f,.027f,.213f,orange);
 Disc(0,.373f,.24f,.084f,.15f,ruby);Disc(0,.516f,.24f,.095f,.032f,night);
 Disc(0,.54f,.24f,.066f,.012f,0x364d73);
 for(int i=-1;i<=1;i+=2){
 Box(.096f*i,.371f,-.253f,.012f,.062f,.01f,ice);
 for(int j=-1;j<=1;j+=2){
 Disc(.3f*i,.18f,j*.16f,.077f,.024f,night,true);
 Disc(.325f*i,.18f,j*.16f,.036f,.004f,0x647198,true);}}
 }else{
 Box(0,.212f,.126f,.167f,.022f,.249f,navy);
 Ball(0,.244f,-.089f,.164f,.109f,.142f,0x1a85c7,16);
 for(int i=-1;i<=1;i+=2){
 Box(.078f*i,.26f,.179f,.066f,.066f,.092f,orange,.8f);
 Box(.211f*i,.215f,.134f,.026f,.021f,.256f,mint);
 Box(.094f*i,.181f,.446f,.052f,.062f,.059f,navy);}
 Box(0,.207f,-.322f,.022f,.012f,.108f,orange);}
 }}
 public Mesh Make(int id){
 pos.Clear();normals.Clear();colors.Clear();indices.Clear();
 if(id>=36)Pastry(id);else if(id>=27)Market(id);else if(id>=14)Food(id);else if(id>=10)Fleet(id);
 if(id==0||id==5||id==6){
 bool frog=id==5,bunny=id==6;int coat=frog?leaf:bunny?rose:sky;
 Ball(0,.28f,0,.31f,.28f,.284f,coat,16);
 Ball(0,.27f,-.16f,.255f,.225f,.155f,ice);
 Ball(0,.60f,0,.36f,.306f,.32f,coat,20);
 foreach(int i in new[]{-1,1}){
 float a=.15f*i;
 Ball(a,.063f,-.126f,.139f,.069f,.164f,id==0?lemon:coat);
 Ball(i*.32f,.33f,0,.098f,.176f,.118f,coat);
 if(bunny){Ball(a,.929f,.05f,.106f,.24f,.094f,coat);Ball(a,.948f,-.012f,.058f,.179f,.05f,0xffbfcd);}
 float y=frog?.814f:.681f;
 Ball(a,y,frog?-.124f:-.191f,.152f,.169f,.151f,ice,14);
 Ball(a,y+.05f,frog?-.232f:-.293f,.068f,.082f,.068f,night,12);
 Ball(a-.012f,y+.103f,frog?-.264f:-.324f,.024f,.025f,.024f,ice,8);
 Ball(.233f*i,.601f,-.219f,.055f,.033f,.038f,0xff8896);
 if(id==0)Ball(i*.067f,.446f,-.248f,.084f,.063f,.066f,ruby);
 }
 Ball(0,.587f,-.311f,.103f,.055f,.083f,id==0?lemon:0x9e2942);
 if(id==0){Ball(0,.92f,.036f,.062f,.057f,.085f,lemon);Ball(0,.445f,-.305f,.041f,.042f,.035f,lemon);}
 if(bunny){Ball(.15f,.902f,-.078f,.13f,.065f,.064f,0xe92267);Ball(.15f,.919f,-.108f,.041f,.048f,.056f,lemon);}
 }
 if(id==1){
 Box(0,.135f,0,.226f,.096f,.449f,ruby,.65f);
 Box(0,.249f,0,.189f,.104f,.218f,night,.74f);
 Box(0,.335f,.018f,.17f,.043f,.142f,ruby,.7f);
 Box(0,.289f,-.172f,.142f,.02f,.039f,0x41bff2);
 Box(0,.118f,-.449f,.122f,.029f,.011f,night);
 Box(0,.288f,.4f,.29f,.026f,.049f,ruby);
 for(int i=-1;i<=1;i+=2){
 Box(i*.147f,.235f,.388f,.017f,.067f,.021f,night);
 Box(i*.043f,.232f,-.318f,.021f,.007f,.099f,ice);
 Box(i*.043f,.38f,.019f,.021f,.005f,.118f,ice);
 Box(i*.151f,.175f,-.428f,.055f,.034f,.027f,0xffef9e);
 Box(i*.225f,.26f,-.144f,.042f,.025f,.038f,ruby);
 for(int j=-1;j<=1;j+=2){
 Disc(i*.242f,.121f,.27f*j,.121f,.073f,0x192034,true);
 Disc(i*.316f,.121f,.27f*j,.078f,.01f,0xcce4ff,true);
 Disc(i*.327f,.121f,.27f*j,.039f,.008f,night,true);}
 }}
 if(id==2){
 Ball(0,.142f,0,.313f,.142f,.493f,sky,22);
 Ball(0,.206f,0,.313f,.097f,.487f,ice,22);
 Box(0,.265f,.069f,.243f,.053f,.26f,lemon);
 Box(0,.344f,.055f,.196f,.072f,.198f,0x1466c7,.6f);
 Box(0,.421f,.109f,.196f,.026f,.143f,ice);
 Box(0,.451f,.094f,.132f,.012f,.082f,0x63deff);
 Box(0,.294f,-.279f,.047f,.014f,.102f,sky);
 for(int i=-1;i<=1;i+=2)Box(i*.158f,.344f,.007f,.024f,.074f,.093f,ice);
 Disc(0,.47f,.207f,.022f,.046f,night);Ball(0,.53f,.207f,.033f,.033f,.033f,ruby);
 }
 if(id==3||id==7){int c=id==3?lemon:lilac;Box(0,.201f,0,.399f,.201f,.396f,c);
 for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2){
 Disc(i*.186f,.45f,j*.186f,.136f,.058f,c);
 Disc(i*.186f,.506f,j*.186f,.105f,.006f,id==3?0xffd340:0xc393ff);}}
 if(id==4){Box(0,.37f,0,.37f,.37f,.37f,ice,.225f);
 for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)Disc(.194f*i,.739f,.194f*j,.061f,.009f,night);
 for(int j=-1;j<=1;j++)Ball(j*.17f,.37f+j*.17f,-.373f,.059f,.059f,.012f,night,8);
 Disc(0,.741f,0,.079f,.009f,ruby);}
 if(id==8){Ball(0,.37f,0,.37f,.37f,.37f,0xea183b,20);Disc(0,.741f,0,.136f,.058f,night);Ball(.034f,.85f,0,.068f,.084f,.06f,lemon);
 Box(0,.509f,-.344f,.039f,.1f,.039f,ice);Ball(0,.318f,-.369f,.049f,.049f,.049f,ice);}
 if(id==9){Disc(0,.115f,0,.437f,.115f,lemon);Disc(0,.234f,0,.364f,.019f,ice);
 for(int i=0;i<12;i++)Disc(.292f*Cos(i*PI/6),.255f,.292f*Sin(i*PI/6),.022f,.007f,night);
 Box(0,.269f,.1f,.029f,.016f,.132f,night);Box(.081f,.27f,0,.105f,.021f,.029f,night);Ball(0,.285f,0,.045f,.031f,.045f,ruby);}
 Mesh mesh=new Mesh();mesh.name="Orbit Toy "+id;mesh.SetVertices(pos);mesh.SetNormals(normals);mesh.SetColors(colors);mesh.SetTriangles(indices,0);mesh.RecalculateBounds();return mesh;
 }
}
