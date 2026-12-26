using UnityEngine;
using V=UnityEngine.Vector3;

// Horizontal surface and inward-facing lip are a single open triangle mesh.
// Set the pose without prescribing surface velocity: the table isn't a conveyor belt.
public class Aperture {
 public readonly Transform surface;
 readonly Rigidbody body;
 public Aperture(Material material){
 const int n=96;
 float[] rings={1,1.17f,2,5,14,80,1,1.09f};
 var v=new V[n*rings.Length];var tris=new System.Collections.Generic.List<int>();
 for(int i=0;i<n;i++){
 float a=2*Mathf.PI*i/n;
 for(int k=0;k<rings.Length;k++)
 v[n*k+i]=new V(Mathf.Sin(a)*rings[k],k==6?-.048f:k==7?-.16f:0,Mathf.Cos(a)*rings[k]);
 int j=(i+1)%n;
 for(int k=0;k<7;k++){
 int lo=k==5?6*n:k==6?7*n:k*n,hi=k==5?0:k==6?6*n:lo+n;
 tris.AddRange(new[]{lo+i,hi+i,hi+j,lo+i,hi+j,lo+j});
 }}
 var mesh=new Mesh{name="Open table"};mesh.vertices=v;mesh.triangles=tris.ToArray();mesh.RecalculateBounds();
 var g=new GameObject("Aperture");surface=g.transform;
 if(material!=null){g.AddComponent<MeshFilter>().sharedMesh=mesh;g.AddComponent<MeshRenderer>().sharedMaterial=material;}
 var mc=g.AddComponent<MeshCollider>();mc.sharedMesh=mesh;mc.contactOffset=.0015f;
 body=g.AddComponent<Rigidbody>();body.isKinematic=true;
 }
 public void Pose(V center,float radius){
 surface.localScale=new V(radius,1,radius);body.position=center;
 }
}
