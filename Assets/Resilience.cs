using UnityEngine;
using V=UnityEngine.Vector3;

public class Resilience : MonoBehaviour {
 static readonly int Dent=Shader.PropertyToID("_Dent"),Axis=Shader.PropertyToID("_Axis");
 static MaterialPropertyBlock block;
 Renderer skin;Rigidbody rb;float width,softness,compression,speed,load;
 V local,axis;
 public void Setup(Renderer model,Rigidbody b,float scale,float elasticity){
 if(block==null)block=new MaterialPropertyBlock();skin=model;rb=b;width=scale;softness=elasticity;
 }
 void OnCollisionEnter(Collision c){Contact(c);}
 void OnCollisionStay(Collision c){Contact(c);}
 void Contact(Collision c){
 if(c.contactCount==0)return;
 var point=c.GetContact(0);
 float dv=c.impulse.magnitude/rb.mass;
 bool lip=c.collider is MeshCollider && !((MeshCollider)c.collider).convex &&
   Orbit.AtLip(point.point,width*.13f);
 float force=Mathf.Clamp01((dv-.115f)*1.7f+(lip?.58f:0));
 if(force<=load)return;
 load=force;local=transform.InverseTransformPoint(point.point);
 axis=transform.InverseTransformDirection(point.normal);
 }
 void LateUpdate(){
 if(load==0&&compression==0)return;
 float dt=Mathf.Min(.032f,Time.deltaTime);
 speed+=(load-compression)*640*dt;speed*=Mathf.Exp(-24*dt);
 compression=Mathf.Clamp01(compression+speed*dt);
 if(load==0&&compression<.002f&&Mathf.Abs(speed)<.07f){compression=speed=0;}
 block.SetVector(Dent,new Vector4(local.x/width,local.y/width,local.z/width,compression*softness));
 block.SetVector(Axis,axis);skin.SetPropertyBlock(block);load=0;
 }
}
