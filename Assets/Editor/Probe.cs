using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using V=UnityEngine.Vector3;
public static class Probe {
 [MenuItem("Orbit/Test opening (Play mode)")]
 public static void Test(){
 if(!Application.isPlaying)return;
 var scene=SceneManager.CreateScene("PitProbe",new CreateSceneParameters(LocalPhysicsMode.Physics3D));
 try{
 var sim=scene.GetPhysicsScene();
 var pit=new Aperture(null);SceneManager.MoveGameObjectToScene(pit.surface.gameObject,scene);
 var maker=new Factory();
 for(int kind=0;kind<3;kind++){
 var group=new Pavilion(maker.Landmark(kind),V.zero,new[]{22,-12,16}[kind]);
 foreach(var b in group.parts){SceneManager.MoveGameObjectToScene(b.gameObject,scene);b.interpolation=RigidbodyInterpolation.None;}
 pit.Pose(V.left*2,.41f);group.Wake();
 float high=0,settled=0;int fallen=0,dropped=0;
 var starts=new System.Collections.Generic.List<V>();
 foreach(var b in group.parts)starts.Add(b.position);
 for(int f=0;f<508;f++){
 if(f>=120)pit.Pose(V.left*Mathf.Max(.31f,2-(f-120)*.01f)+V.forward*(kind==0?Mathf.Clamp((f-312)*.009f,-.30f,.32f):0),.44f);
 group.Check(true);sim.Simulate(1f/90);
 if(f==119)for(int k=0;k<starts.Count;k++)settled=Mathf.Max(settled,(group.parts[k].position-starts[k]).magnitude);
 }
 for(int k=0;k<starts.Count;k++){var b=group.parts[k];if(starts[k].y-b.position.y>.15f&&starts[k].y>.2f)fallen++;if(b.position.y<-.25f)dropped++;high=Mathf.Max(high,b.position.y);Debug.Log("PIECE "+kind+" "+k+" "+b.position.ToString("F2"));}
 Debug.Log("PARK PROBE "+kind+" drift="+settled+" upper fallen="+fallen+" swallowed="+dropped+" high="+high);
 foreach(var b in group.parts)Object.DestroyImmediate(b.gameObject);
 }
 }finally{SceneManager.UnloadSceneAsync(scene);}
 }
}
