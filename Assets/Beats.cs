using UnityEngine;
using static UnityEngine.Mathf;
public partial class Orbit {
 // Independent retrigger windows let both voices cut through a mixed cascade.
 readonly AudioSource[] voices=new AudioSource[4];
 readonly float[] nextHit=new float[4];
 
 void MakeBeats(){
 for(int k=0;k<4;k++){
 var src=voices[k]=gameObject.AddComponent<AudioSource>();src.playOnAwake=false;src.spatialBlend=0;

 const int rate=44100;
 float[] data=new float[7400];
 for(int i=0;i<data.Length;i++){
 float t=i/(float)rate;
 // Original synthesized voices. A rising bubble and a soft filtered air pulse.
 if(k<2){
 float a=1-Exp(-920*t),end=Clamp01((data.Length-i)/900f);
 if(k==0){
 float p=2*PI*(275*t+3900*t*t);
 data[i]=.29f*a*end*Exp(-33*t)*(Sin(p)+.12f*Sin(2*p));
 }else{
 float p=2*PI*(116*t+2.9f*(1-Exp(-53*t)));
 float breath=(Sin(2*PI*923*t)+Sin(2*PI*1277*t)+Sin(2*PI*1507*t))*.043f;
 data[i]=.44f*a*end*Exp(-32*t)*(Sin(p)+.15f*Sin(p*2)+breath);
 }
 continue;
 }
 float hz=k==2?75:320;
 float phase=2*PI*(hz*t+2.5f*(1-Exp(-t*68)));
 float body=(Sin(phase)+.36f*Sin(phase*2)+.13f*Sin(phase*3))*Exp(-24*t);
 float bell=
 k==3?.7f*Sin(2*PI*940*t)*Exp(-16*t):0;
 float tap=.21f*Sin(2*PI*924*t)*Exp(-249*t);
 data[i]=.31f*(1-Exp(-1350*t))*(body+bell+tap)*Clamp01((data.Length-i)/550f);
 }
 src.clip=AudioClip.Create(new[]{"Bubble","Puff","Bomb","Clock"}[k],data.Length,1,rate,false);
 src.clip.SetData(data,0);
 }}
 void HitBeat(int kind,int points){
 if(mute||testing)return;
 int k=kind==8?2:kind==9?3:Category(kind)>=0?1:0;
 float now=Time.time;if(now<nextHit[k])return;
 nextHit[k]=now+(k==1?.13f:.101f);
 if(k==2){voices[0].Stop();voices[1].Stop();}
 voices[k].PlayOneShot(voices[k].clip,.84f);
 }
}
