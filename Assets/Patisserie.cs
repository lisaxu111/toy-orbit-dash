using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class Factory {
 // Rounded profile with optional fluting. Angles run from +z towards +x.
 void Turn(float x,float y,float z,float radius,float height,int color,int steps=24,float flute=0,int folds=9){
 float[] rs={0,.66f,.88f,.972f,1,.972f,.88f,.66f,0};
 float[] ys={-1,-.99f,-.87f,-.55f,0,.55f,.87f,.99f,1};
 for(int j=0;j<rs.Length;j++){
 int lo=Max(0,j-1),hi=Min(rs.Length-1,j+1);
 for(int i=0;i<=steps;i++){
 float a=2*PI*i/steps,b=folds*a+.45f*ys[j],r=rs[j]*radius*(1+flute*Sin(b));
 V outwards=new V(Sin(a),0,Cos(a)),tan=new V(Cos(a),0,-Sin(a));
 V n=(outwards-tan*flute*folds*Cos(b))*height*(ys[hi]-ys[lo])+V.up*radius*(rs[lo]-rs[hi]);
 Point(new V(x,y+height*ys[j],z)+outwards*r,n.normalized,color);
 int p=pos.Count-1;if(i*j>0)Face(p-steps-2,p-steps-1,p,p-1);
 }}}
 void Berry(float x,float y,float z,float r){
 Ball(x,y,z,r,r*1.18f,r,0xee2146,12);
 for(int k=0;k<5;k++){
 float a=k*PI*.4f;
 Ball(x+r*.54f*Sin(a),y+r*1.02f,z+r*.54f*Cos(a),r*.47f,r*.13f,r*.36f,0x52aa30,6);
 for(int h=0;h<2;h++){
 float b=a+h*.628f;
 Ball(x+r*.94f*Sin(b),y+(h-.5f)*r*.74f,z+r*.94f*Cos(b),r*.072f,r*.118f,r*.072f,0xffdd83,5);}}
 }
 void Pastry(int k){
 const int butter=0xffdd86,cocoa=0x672838,caramel=0xbc5520,vanilla=0xfff1ce,berry=0xd12451;
 if(k==36){
 // Giant berry shortcake with sponge, compote, piped cream and alternating berries.
 for(int i=0;i<3;i++){
 float h=.085f+i*.164f;
 Disc(0,h,0,.489f,.082f,i==1?0xf7aa5c:0xffcc78);
 Disc(0,h+.059f,0,.495f,.027f,vanilla);
 Disc(0,h+.026f,0,.491f,.009f,berry);}
 Turn(0,.516f,0,.499f,.064f,ice,60,.009f,20);
 Turn(0,.579f,0,.319f,.016f,berry,48);
 for(int i=0;i<18;i++){
 float a=i*PI/9,x=.39f*Sin(a),z=.39f*Cos(a);
 Ball(x*1.21f,.478f,z*1.21f,.032f,.043f+.045f*(i%3),.032f,ice);
 if(i%2==0)Berry(x,.633f,z,.064f);
 else {Turn(x,.611f,z,.077f,.058f,vanilla,32,.115f,7);
 Turn(x+.008f,.664f,z,.047f,.04f,ice,24,.1f,6);}
 Ball(.275f*Sin(a),.598f,.275f*Cos(a),.026f,.026f,.026f,ice,8);}
 for(int i=0;i<6;i++){float a=i*PI/3;
 Ball(.14f*Sin(a),.645f,.14f*Cos(a),.065f,.065f,.065f,0x413574,12);}
 Berry(0,.696f,0,.094f);
 }else if(k==37){
 Turn(0,.19f,0,.42f,.19f,0xffbf53,36,.075f,10);
 Turn(0,.358f,0,.37f,.056f,caramel,32,.045f,10);
 Turn(0,.437f,0,.17f,.086f,vanilla,24,.11f,7);
 Ball(.011f,.549f,0,.084f,.085f,.084f,red);
 }else if(k==38){
 Box(0,.087f,0,.418f,.087f,.406f,0xbd5424,.65f);
 for(int i=-2;i<=2;i++){
 Box(.174f*i,.183f,0,.021f,.027f,.381f,0xffbb54,.65f);
 Box(0,.181f,.174f*i,.384f,.028f,.021f,0xffbb54,.65f);}
 Box(-.046f,.232f,.021f,.127f,.039f,.123f,0xffeb83);
 Berry(.173f,.305f,-.133f,.095f);
 }else if(k==39){
 Box(0,.157f,0,.491f,.157f,.231f,0xd17b24,.96f);
 Box(0,.15f,0,.498f,.048f,.237f,vanilla,.86f);
 Box(0,.288f,0,.471f,.084f,.226f,cocoa,.95f);
 for(int i=-3;i<=3;i++)Rod(new V(i*.11f-.049f,.372f,-.154f),new V(i*.11f+.048f,.372f,.154f),.015f,0x96d247);
 }else if(k==40){
 Turn(0,.103f,0,.44f,.103f,0xe78a3e,40,.057f,13);
 Turn(0,.18f,0,.392f,.086f,vanilla);
 for(int j=0;j<6;j++){float a=j*PI/3;Ball(.24f*Sin(a),.263f,.24f*Cos(a),.121f,.104f,.121f,j%2==0?0x5254af:0xff9034);}
 Berry(0,.34f,0,.144f);
 }else if(k==41){
 Turn(0,.153f,0,.41f,.151f,0x743626,32,.071f,10);
 Ball(0,.338f,0,.351f,.259f,.348f,cocoa,16);
 for(int j=0;j<16;j++){float a=j*PI*.125f; Ball(.239f*Sin(a),.525f,.239f*Cos(a),.033f,.033f,.033f,j%2==0?rose:butter,6);}
 Turn(0,.605f,0,.144f,.079f,vanilla,24,.1f,6);
 }else if(k==42){
 Box(0,.135f,0,.381f,.135f,.239f,vanilla,.96f);
 for(int j=-2;j<=2;j++){
 Ball(j*.161f,.281f,0,.13f,.097f,.255f,0xff7442,10);
 Rod(new V(j*.161f-.055f,.347f,-.158f),new V(j*.161f+.046f,.368f,.13f),.016f,0xffd299);}
 Box(0,.197f,0,.069f,.197f,.26f,0x163d32,.32f);
 }else if(k==43){
 Disc(0,.102f,0,.482f,.102f,0x1b9b52);Disc(0,.199f,0,.444f,.022f,0xe8f6af);Disc(0,.219f,0,.389f,.023f,0xff3754);
 for(int i=0;i<9;i++){float a=i*2*PI/9;Ball(.267f*Sin(a),.242f,.267f*Cos(a),.019f,.011f,.035f,night,6);}
 }else if(k==44){
 for(int i=0;i<3;i++){Turn(0,.069f+i*.126f,0,.447f,.072f,0xfeb34e);Turn(0,.119f+i*.126f,0,.399f,.021f,0xc76721);}
 Turn(.04f,.39f,.013f,.279f,.017f,caramel);
 Box(0,.43f,0,.134f,.033f,.115f,butter);
 }}
}
