using UnityEngine;
using V=UnityEngine.Vector3;
public static class Solids {
 // Sample extreme points from the actual model, retaining the silhouette and bottom support.
 public static Mesh Hull(Mesh source){
 var points=new System.Collections.Generic.List<V>();V[] vertices=source.vertices;
 for(int j=-3;j<=3;j++)for(int i=0;i<12;i++){
 float a=i*Mathf.PI/6,b=j*Mathf.PI/6;
 V n=new V(Mathf.Cos(a)*Mathf.Cos(b),Mathf.Sin(b),Mathf.Sin(a)*Mathf.Cos(b));
 float best=float.MinValue;V p=V.zero;
 foreach(var v in vertices){float t=V.Dot(n,v);if(t>best){best=t;p=v;}}
 if(!points.Contains(p))points.Add(p);}
 // PhysX cooks the convex envelope from this point set.
 Mesh m=new Mesh();m.SetVertices(points);var fan=new System.Collections.Generic.List<int>();
 for(int i=2;i<points.Count;i++)fan.AddRange(new[]{0,i-1,i});m.SetTriangles(fan,0);return m;
 }
 static Mesh sweet;
 static Mesh Sweet(){
 if(sweet!=null)return sweet;
 V[] pts=new V[24];var tris=new System.Collections.Generic.List<int>();
 for(int i=0;i<12;i++){float t=i*Mathf.PI/6;pts[i]=new V(Mathf.Sin(t)*.475f,0,Mathf.Cos(t)*.475f);pts[i+12]=pts[i]+V.up*.67f;
 int j=(i+1)%12;tris.AddRange(new[]{i,j,j+12,i,j+12,i+12});if(i>0&&i<11)tris.AddRange(new[]{0,j,i,12,i+12,j+12});}
 sweet=new Mesh();sweet.vertices=pts;sweet.triangles=tris.ToArray();return sweet;}
 public static Rigidbody Attach(GameObject g,int kind,float s,Mesh hull){
 if(kind==8){
 var body=g.AddComponent<SphereCollider>();body.radius=.37f*s;body.center=V.up*body.radius;
 }else if(kind==36){
 var child=new GameObject("Gateau");child.transform.SetParent(g.transform,false);child.transform.localScale=V.one*s;
 var shell=child.AddComponent<MeshCollider>();shell.convex=true;
 V[] pts=new V[64];var tris=new System.Collections.Generic.List<int>();
 for(int i=0;i<32;i++){
 float a=i*Mathf.PI/16;pts[i]=new V(.493f*Mathf.Sin(a),0,.493f*Mathf.Cos(a));pts[i+32]=pts[i]+V.up*.586f;
 int j=(i+1)%32;tris.AddRange(new[]{i,j,j+32,i,j+32,i+32});if(i>0&&i<31)tris.AddRange(new[]{0,j,i,32,i+32,j+32});}
 Mesh m=new Mesh();m.vertices=pts;m.triangles=tris.ToArray();shell.sharedMesh=m;
 }else if(kind>=30&&kind<=35){
 var ball=g.AddComponent<SphereCollider>();ball.radius=(kind==30?.438f:kind==31?.45f:kind==32?.39f:.475f)*s;ball.center=V.up*ball.radius;
 }else if(kind>=14&&kind<=19){
 // Flat end caps keep stacked pieces stable. Use a regular twelve-sided prism for the sweets.
 if(kind<=17){
 var child=new GameObject("Round shell");child.transform.SetParent(g.transform,false);child.transform.localScale=V.one*s;
 var shell=child.AddComponent<MeshCollider>();shell.convex=true;shell.sharedMesh=Sweet();
 }else{
 var b=g.AddComponent<BoxCollider>();b.size=new V(.406f,.712f,.406f)*s;b.center=V.up*.356f*s;
 var neck=g.AddComponent<BoxCollider>();neck.size=new V(.253f,.325f,.253f)*s;neck.center=V.up*.8745f*s;
 }
 }else if(kind==1||kind==10||kind==11){
 bool high=kind==11;
 BoxCollider deck=g.AddComponent<BoxCollider>();deck.size=new V(kind==1?.452f:.50f,.20f,.901f)*s;deck.center=V.up*.153f*s;
 BoxCollider top=g.AddComponent<BoxCollider>();top.size=new V(high?.48f:.37f,high?.327f:.145f,high?.78f:.415f)*s;
 top.center=new V(0,high?.407f:.308f,.033f)*s;
 foreach(int i in new[]{-1,1})foreach(int j in new[]{-1,1}){
 var wheel=g.AddComponent<SphereCollider>();wheel.radius=(kind==1?.121f:.112f)*s;
 wheel.center=new V(i*.203f,wheel.radius/s,j*.275f)*s;}
 if(kind==1){var spoiler=g.AddComponent<BoxCollider>();spoiler.center=new V(0,.288f,.4f)*s;spoiler.size=new V(.58f,.052f,.098f)*s;}
 }else if(kind==4){
 var die=g.AddComponent<BoxCollider>();die.size=V.one*.74f*s;die.center=V.up*.37f*s;
 }else{
 var child=new GameObject("Shell");child.transform.SetParent(g.transform,false);child.transform.localScale=V.one*s;
 var shape=child.AddComponent<MeshCollider>();shape.convex=true;shape.sharedMesh=hull;
 }
 foreach(var c in g.GetComponentsInChildren<Collider>())c.contactOffset=.0015f;
 var rb=g.AddComponent<Rigidbody>();rb.mass=Mathf.Clamp(s*s*3,.25f,4);rb.angularDamping=kind==8?3.2f:kind>=30?2.4f:.92f;rb.linearDamping=.27f;
 rb.interpolation=RigidbodyInterpolation.Interpolate;rb.solverIterations=9;rb.maxDepenetrationVelocity=1.4f;rb.maxAngularVelocity=14;
 return rb;
 }
}
