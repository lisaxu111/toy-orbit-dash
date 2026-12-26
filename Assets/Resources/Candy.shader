Shader "Orbit/Candy" {
 Properties { _Tint ("Tint",Color)=(1,1,1,1) }
 SubShader { Tags {"RenderType"="Opaque"}
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 struct inputV {float4 vertex:POSITION; float3 normal:NORMAL; fixed4 color:COLOR;};
 struct outV {float4 pos:SV_POSITION; float3 n:TEXCOORD0; fixed4 color:COLOR; float3 w:TEXCOORD1;float3 local:TEXCOORD2;};
 float4 _Tint,_Dent,_Axis;
 outV vert(inputV v) {
 outV o;o.local=v.vertex.xyz;
 float3 delta=v.vertex.xyz-_Dent.xyz;
 float3 tangent=delta-_Axis.xyz*dot(delta,_Axis.xyz);
 float influence=exp(-dot(delta,delta)*7.5)*_Dent.w;
 v.vertex.xyz+=influence*(_Axis.xyz+1.3*tangent);
 v.normal=normalize(v.normal-15*influence*tangent);
 o.pos=UnityObjectToClipPos(v.vertex);o.n=UnityObjectToWorldNormal(v.normal);
 o.color=v.color*_Tint;o.w=mul(unity_ObjectToWorld,v.vertex).xyz;return o;
 }
 fixed4 frag(outV i):SV_Target{
 float3 n=normalize(i.n),v=normalize(float3(0,.755,-.656)),l=normalize(float3(-.52,.94,.3));
 float3 p=i.local;
 float rough=saturate(1.0-length(fwidth(p))*20.);
 float bumps=sin(p.x*107.+p.z*79.)*sin(p.y*94.+p.z*53.);
 n=normalize(n+rough*.055*float3(bumps,sin(p.x*63.+p.z*51.),-bumps));
 float d=saturate(dot(n,l)),f=pow(1-saturate(dot(n,v)),3),s=pow(saturate(dot(n,normalize(l+v))),32);
 float3 c=i.color.rgb*(.60+.43*d+.13*n.y+.04*rough*bumps)+float3(.13,.17,.24)*f+.26*s;
 c*=.22+.78*smoothstep(-.55,.09,i.w.y);
 return fixed4(c,1);
 }
 ENDCG
 }
 }
}
