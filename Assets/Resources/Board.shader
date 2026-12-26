Shader "Orbit/Board" {
 SubShader { Pass {
 Cull Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 float4 _Pit;
 struct V {float4 pos:SV_POSITION;float2 p:TEXCOORD0;float y:TEXCOORD1;};
 V vert(float4 v:POSITION){V o;o.pos=UnityObjectToClipPos(v);o.p=mul(unity_ObjectToWorld,v).xz;o.y=v.y;return o;}
 fixed4 frag(V i):SV_Target{
 float2 p=i.p-_Pit.xy; float r=length(p); float w=r-_Pit.z;
 clip(8.3-max(abs(i.p.x),abs(i.p.y)));
 if(i.y<-.0001)return fixed4(float3(.14,.18,.29)*exp(i.y*21),1);
 float3 c=lerp(float3(.255,.333,.45),float3(.115,.163,.265),smoothstep(.4,10.,r));
 c+=.018*sin(i.p.x*.8+i.p.y*.62);
 c-=.025*(1-smoothstep(.012,.039,length(frac(i.p*1.65)-.5)));
 c*=.72+.28*smoothstep(0.,.095,w);
 if(w<.071) {
 c=lerp(float3(.33,.42,.55),float3(.95,.97,1),.5+.43*cos(83*w)+.07*p.y/r);
 if(w>.043&&w<.067){
 float a=frac((atan2(p.x,p.y)+3.141593)/6.283186);
 c=a<_Pit.w?float3(1,.76,.1):float3(.18,.22,.33);}
 }
 if(max(abs(i.p.x),abs(i.p.y))>8.15)c=float3(.6,.73,.84);
 return fixed4(c,1);
 }
 ENDCG
 } }
}
