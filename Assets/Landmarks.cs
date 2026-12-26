using UnityEngine;
using System.Collections.Generic;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public partial class Factory {
 const int gold=0xffbd41,cream=0xfff1ca,teal=0x00bbb1,ink=0x243575,red=0xf43f54,bronze=0xb74a2c,wood=0x994029;
 public class Part {
 public Mesh mesh;public V p;public List<Bounds> boxes=new List<Bounds>();public float mass;
 public int role; // 1 hub, 2 wheel segment
 public Rigidbody Spawn(V origin,Quaternion turn){
 var g=new GameObject(mesh.name);g.transform.SetPositionAndRotation(origin+turn*p,turn);
 foreach(var b in boxes){var box=g.AddComponent<BoxCollider>();box.center=b.center;box.size=b.size;box.contactOffset=.001f;}
 var rb=g.AddComponent<Rigidbody>();rb.mass=mass;rb.interpolation=RigidbodyInterpolation.Interpolate;
 rb.solverIterations=16;rb.solverVelocityIterations=4;rb.angularDamping=.65f;rb.maxDepenetrationVelocity=1.1f;
 return rb;
 }
 }
 Part part;List<Part> pieces;
 void Begin(string name,float x,float y,float z,float mass=1,int role=0){
 pos.Clear();normals.Clear();colors.Clear();indices.Clear();
 part=new Part{mesh=new Mesh{name=name},p=new V(x,y+.002f,z),mass=mass,role=role};}
 void Bound(float x,float y,float z,float w,float h,float d){
 part.boxes.Add(new Bounds(new V(x,y,z),new V(w,h,d)));}
 void End(){
 var m=part.mesh;m.SetVertices(pos);m.SetNormals(normals);m.SetColors(colors);m.SetTriangles(indices,0);m.RecalculateBounds();pieces.Add(part);}
 void Rod(V a,V b,float r,int c){
 int first=pos.Count;Box(0,0,0,r,(a-b).magnitude*.5f,r,c,.24f);
 Quaternion rot=Quaternion.FromToRotation(V.up,b-a);
 for(int i=first;i<pos.Count;i++){pos[i]=(a+b)*.5f+rot*pos[i];normals[i]=rot*normals[i];}}
 public List<Part> Landmark(int id){
 pieces=new List<Part>();if(id==0)Paris();else if(id==1)Eye();else Ship();
 return pieces;}
 void Truss(float bottom,float top,float h,int c){
 for(int k=0;k<4;k++){
 Quaternion q=Quaternion.Euler(0,k*90,0);
 V a=q*new V(-bottom,0,bottom),b=q*new V(bottom,0,bottom);
 V u=q*new V(-top,h,top),v=q*new V(top,h,top);
 Rod(a,u,.028f,c);Rod(a,v,.014f,gold);Rod(b,u,.014f,gold);
 Rod(u,v,.023f,c);Rod(a,b,.024f,c);}
 }
 void Paris(){
 foreach(int i in new[]{-1,1})foreach(int j in new[]{-1,1}){
 float x=.322f*i,z=.322f*j;
 Begin("Paris • plinth",x,0,z,1.6f);
 Box(0,.083f,0,.187f,.083f,.187f,ink);Box(0,.167f,0,.171f,.03f,.171f,gold);
 Box(0,.104f,0,.19f,.015f,.19f,teal);
 Bound(0,.098f,0,.36f,.196f,.36f);End();
 Begin("Paris • lattice",x,.197f,z,1.2f);Truss(.145f,.092f,.426f,bronze);
 Box(0,.429f,0,.132f,.026f,.132f,gold);
 Bound(0,.227f,0,.283f,.454f,.283f);End();}
 foreach(int i in new[]{-1,1}){
 Begin("Paris • gallery",i*.305f,.652f,0,1.15f);
 Box(0,.064f,0,.304f,.064f,.604f,ink);
 Box(0,.104f,0,.305f,.018f,.608f,gold);
 for(int j=-3;j<=3;j++)Ball(i*.305f,.06f,j*.163f,.018f,.026f,.026f,cream,8);
 for(int j=-1;j<=1;j++)Ball(.16f*j,.06f,-.606f,.027f,.027f,.017f,cream,8);
 Bound(0,.064f,0,.604f,.128f,1.2f);End();}
 Begin("Paris • arches",0,.781f,0,1.2f);
 Truss(.323f,.191f,.476f,bronze);
 for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2){
 Bound(i*.275f,.115f,j*.275f,.208f,.23f,.208f);
 Bound(i*.22f,.353f,j*.22f,.18f,.247f,.18f);}
 End();
 Begin("Paris • belvedere",0,1.258f,0,.68f);
 Box(0,.057f,0,.311f,.057f,.311f,teal);Box(0,.098f,0,.32f,.018f,.32f,gold);
 Bound(0,.058f,0,.618f,.116f,.618f);End();
 Begin("Paris • spire",0,1.375f,0,.48f);Truss(.162f,.061f,.511f,bronze);
 Bound(0,.142f,0,.31f,.284f,.31f);Bound(0,.403f,0,.186f,.238f,.186f);
 Disc(0,.54f,0,.136f,.042f,ink);Disc(0,.593f,0,.124f,.019f,gold);
 Bound(0,.561f,0,.243f,.1f,.243f);End();
 Begin("Paris • beacon",0,1.987f,0,.22f);
 Disc(0,.036f,0,.092f,.036f,red);Disc(0,.157f,0,.029f,.104f,gold);Ball(0,.26f,0,.068f,.068f,.068f,cream);
 Bound(0,.038f,0,.168f,.076f,.168f);Bound(0,.197f,0,.072f,.242f,.072f);End();
 }
 void Eye(){
 foreach(int i in new[]{-1,1}){
 Begin("Eye • footing",i*.292f,0,0,2.1f);
 Box(0,.115f,0,.188f,.115f,.217f,ink);Box(0,.211f,0,.184f,.022f,.211f,teal);
 for(int j=-1;j<=1;j++)Ball(.136f*j,.113f,-.218f,.036f,.036f,.02f,gold);
 Bound(0,.116f,0,.366f,.232f,.412f);End();}
 Begin("Eye • axle",0,.233f,0,2.2f,1);
 Box(0,.052f,0,.47f,.052f,.315f,ice);
 Bound(0,.052f,0,.938f,.104f,.624f);
 for(int j=-1;j<=1;j+=2){
 for(int i=-1;i<=1;i+=2)Rod(new V(.39f*i,.094f,.256f*j),new V(0,.962f,.218f*j),.043f,teal);
 Bound(0,.518f,j*.236f,.285f,.83f,.081f);}
 Rod(V.back*.291f+V.up*.962f,V.forward*.291f+V.up*.962f,.069f,ink);
 Ball(0,.962f,-.293f,.15f,.15f,.05f,gold,16);Ball(0,.962f,-.33f,.092f,.092f,.034f,red,14);
 Bound(0,.962f,0,.17f,.17f,.596f);End();
 int[] paint={red,gold,teal,0x8061ff,rose,sky};
 for(int i=0;i<12;i++){
 float a=i*PI/6;V n=new V(Sin(a),Cos(a),0),t=new V(Cos(a),-Sin(a),0);
 int c=paint[i%6];V hub=-n*.746f;
 Begin("Eye • cabin "+i,n.x*.746f,1.195f+n.y*.746f,0,.19f,2);
 foreach(int j in new[]{-1,1}){
 V off=V.forward*j*.088f;
 Rod(hub*.89f+off,off,.012f,ice);
 Rod(off-t*.201f,off+t*.201f,.027f,i%2==0?gold:cream);
 Ball(t.x*.156f,t.y*.156f,off.z,.035f,.035f,.035f,c,8);}
 Box(0,-.051f,0,.124f,.073f,.13f,c,.62f);
 Box(0,.049f,0,.106f,.056f,.114f,0x164888,.6f);
 Box(0,.11f,0,.125f,.025f,.132f,c);
 Box(0,.048f,-.115f,.009f,.052f,.008f,ice);
 Bound(0,0,0,.247f,.25f,.258f);
 for(int j=1;j<4;j++){V p=hub*j*.207f;Bound(p.x,p.y,0,.082f,.082f,.18f);}
 End();}
 }
 void Ship(){
 for(int i=-2;i<=2;i++){
 int n=Abs(i);float d=.30f-.04f*n;
 Begin("Corsair • keel",i*.385f,0,0,1.48f);
 Box(0,.104f,0,.158f,.104f,d*.735f,wood,.5f);Box(0,.213f,0,.172f,.049f,d,bronze);
 Bound(0,.131f,0,.31f,.262f,d*1.49f);End();
 Begin("Corsair • gunwale",i*.385f,.263f,0,1);
 float h=.239f+.063f*n;
 Box(0,h*.5f,0,.18f,h*.5f,d,ink);
 Box(0,.049f,0,.192f,.017f,d+.006f,gold);
 Box(0,h-.029f,0,.19f,.029f,d+.014f,gold);
 foreach(int j in new[]{-1,1}){
 Ball(0,.128f,j*d,.076f,.076f,.021f,gold);Ball(0,.128f,j*(d+.014f),.05f,.05f,.02f,night);}
 Bound(0,h*.5f,0,.35f,h,d*1.94f);End();
 if(n==2){
 Begin("Corsair • cargo",i*.385f,.264f+h,0,.47f);
 Box(0,.118f,0,.163f,.118f,.168f,red,.48f);
 foreach(int k in new[]{-1,1})Box(.088f*k,.116f,0,.018f,.122f,.174f,gold);
 Bound(0,.119f,0,.326f,.238f,.336f);End();}
 }
 foreach(int i in new[]{-1,1}){
 Begin("Corsair • mast",i*.385f,.566f,0,.59f);
 float h=i<0?1.12f:.836f;
 Disc(0,.057f,0,.165f,.057f,bronze);Disc(0,h*.5f,0,.038f,h*.5f,wood);
 Bound(0,.056f,0,.32f,.112f,.32f);Bound(0,h*.5f,0,.072f,h,.072f);
 for(int j=0;j<6;j++){
 float y=h*(.276f+.111f*j);
 Box(0,y,-.068f-.054f*Sin(j*PI/5),.338f-j*.009f,h*.058f,.032f,j%2==0?cream:red,.29f);}
 Bound(0,.55f*h,-.098f,.631f,.658f*h,.119f);
 Box(0,.887f*h,0,.347f,.021f,.028f,gold);
 Box(.117f,h,0,.123f,.071f,.019f,night);
 Ball(.113f,h,-.022f,.043f,.044f,.016f,ice);Ball(0,h+.072f,0,.041f,.041f,.041f,gold);End();}
 }
}
