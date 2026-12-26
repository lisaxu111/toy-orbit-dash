using UnityEngine;
using System.Collections.Generic;
using V=UnityEngine.Vector3;
public class Pavilion {
 public readonly List<Rigidbody> parts=new List<Rigidbody>();
 readonly List<FixedJoint> pins=new List<FixedJoint>();
 public readonly V origin;
 Rigidbody axle;V initial;
 public bool active;
 public Pavilion(List<Factory.Part> plan,V p,float yaw){
 origin=p;
 foreach(var piece in plan){
 var body=piece.Spawn(p,Quaternion.Euler(0,yaw,0));
 body.isKinematic=true;
 parts.Add(body);if(piece.role==1){axle=body;initial=body.position;}
 }
 }
 public void Wake(){
 if(active)return;active=true;
 foreach(var rb in parts){rb.isKinematic=false;rb.WakeUp();}
 if(axle!=null)for(int i=3;i<parts.Count;i++){
 var pin=parts[i].gameObject.AddComponent<FixedJoint>();pin.connectedBody=axle;
 pin.enableCollision=false;pins.Add(pin);}
 }
 public void Check(bool test=false){
 if(pins.Count==0)return;
 // Release clips only when the actual support has fallen or the axle has tilted.
 if(axle!=null&&initial.y-axle.position.y<.088f&&V.Dot(axle.rotation*V.up,V.up)>.948f)return;
 foreach(var pin in pins)if(pin!=null){if(test)Object.DestroyImmediate(pin);else Object.Destroy(pin);}
 pins.Clear();
 }
}
