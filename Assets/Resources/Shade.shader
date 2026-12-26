Shader "Orbit/Shade" {
 SubShader {Tags {"Queue"="Transparent"} Pass {
 Blend SrcAlpha OneMinusSrcAlpha
 ZWrite Off Cull Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 float4 _Pit;
 struct V{float4 pos:SV_POSITION;float2 p:TEXCOORD0;float2 uv:TEXCOORD1;};
 V vert(float4 v:POSITION,float2 uv:TEXCOORD0){V o;o.pos=UnityObjectToClipPos(v);o.p=mul(unity_ObjectToWorld,v).xz;o.uv=uv;return o;}
 fixed4 frag(V i):SV_Target{clip(distance(i.p,_Pit.xy)-_Pit.z);return fixed4(.02,.035,.08,.47*(1-smoothstep(.14,.5,length(i.uv-.5))));}
 ENDCG
 } }
}
