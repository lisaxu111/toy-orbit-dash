using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Orbit : MonoBehaviour {
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Boot(){
 foreach(Camera c in Camera.allCameras)c.gameObject.SetActive(false);
 new GameObject("Toy Orbit").AddComponent<Orbit>();}
 class Toy {public int id,points;public float size,fit; public Transform tr,shadow,model;public Rigidbody rb;public Collider[] colliders;public bool falling;public Pavilion park;}
 readonly List<Toy> toys=new List<Toy>();
 readonly float[] size={.46f,.67f,.76f,.53f,.24f,.34f,.37f,.42f,.46f,.40f};
 static int Need(int l)=>36*l+9*l*(l-1)+l*(l-1)*(l-2)/2;
 static float Radius(int l)=>.32f+.043f*l+.003f*l*Min(l,9);
  Mesh[] meshes=new Mesh[45],hulls=new Mesh[45];float[] fit=new float[45];
 Material candy,shade;Mesh square;Camera cam;
 Texture2D[] icons=new Texture2D[5];
 Aperture ground;
 static V center;static float opening;
 public static bool AtLip(V p,float tolerance)=>Abs(new Vector2(p.x-center.x,p.z-center.z).magnitude-opening)<tolerance;
  
 int stage,lv,total,mode,aim=-1;int[] targets,uses;
 readonly int[] inventory=new int[5];
 int Remaining=>targets[0]+targets[1]+targets[2]+targets[3]+targets[4];
 void CountMap(){
 System.Array.Clear(inventory,0,5);
 foreach(var a in toys){int i=Category(a.id);if(i>=0)inventory[i]++;}
 targets=(int[])inventory.Clone();
 }float[] effects;
 V pit,eye,velocity;float radius,seconds,limit,span,scaleUI,pace=1,noticeTime;
 int sensitivity=1;
 float StickRange=>sensitivity==0?47f:sensitivity==1?32f:24f;
 string StickName=>sensitivity==0?"标准":sensitivity==1?"灵敏":"高灵敏";
 void StickMode(){
 sensitivity=(sensitivity+1)%3;PlayerPrefs.SetInt("stick",sensitivity);
 Tell("摇杆  ·  "+StickName);}
 V Stick(Vector2 pos){
 // Follow long swipes so a reversal never needs a trip back to the original press.
 Vector2 raw=pos-anchor;
 drag=Vector2.ClampMagnitude(raw,StickRange);
 if(raw.sqrMagnitude>StickRange*StickRange)anchor=pos-drag;
 float mag=drag.magnitude;
 if(mag<=.65f)return V.zero;
 float t=Clamp01((mag-.65f)/(StickRange-.65f));
 return new V(drag.x,0,-drag.y)*(t*(1+.16f*(1-t))/mag);
 }
 Vector2 anchor,drag;bool held,mute,wide;string notice;
 HashSet<KeyCode> keys=new HashSet<KeyCode>();
 GUIStyle style; Texture2D tile;
 void Start(){
 QualitySettings.vSyncCount=1;Application.targetFrameRate=60;QualitySettings.antiAliasing=4;Time.fixedDeltaTime=1f/90;Time.maximumDeltaTime=.08f;
 cam=gameObject.AddComponent<Camera>();cam.orthographic=true;cam.clearFlags=CameraClearFlags.SolidColor;
 cam.backgroundColor=Col(0x060a19);cam.cullingMask=~(1<<30);cam.allowHDR=false;cam.farClipPlane=60;
 cam.transform.rotation=Quaternion.Euler(49f,0,0);
 gameObject.AddComponent<AudioListener>();MakeBeats();
 candy=new Material(Resources.Load<Shader>("Candy"));shade=new Material(Resources.Load<Shader>("Shade"));
 Factory factory=new Factory();for(int k=0;k<3;k++)plans[k]=factory.Landmark(k);
 for(int i=0;i<45;i++){meshes[i]=factory.Make(i);hulls[i]=Solids.Hull(meshes[i]);foreach(V p in meshes[i].vertices)fit[i]=Max(fit[i],new Vector2(p.x,p.z).magnitude);}
 square=new Mesh();square.vertices=new[]{new V(-.5f,0,-.5f),new V(.5f,0,-.5f),new V(.5f,0,.5f),new V(-.5f,0,.5f)};
 square.uv=new[]{Vector2.zero,Vector2.right,Vector2.one,Vector2.up};square.triangles=new[]{0,2,1,0,3,2};
 ground=new Aperture(new Material(Resources.Load<Shader>("Board")));
 for(int i=0;i<4;i++){
 var wall=new GameObject("Edge").AddComponent<BoxCollider>();wall.size=new V(17,9,.16f);wall.transform.rotation=Quaternion.Euler(0,90*i,0);wall.transform.position=wall.transform.forward*8.23f;}
 for(int i=0;i<5;i++){
 int icon=titles[i];var model=Show(meshes[icon],candy,1);model.gameObject.layer=30;model.position=V.right*30;
 var cc=new GameObject("Icon").AddComponent<Camera>();cc.orthographic=true;cc.orthographicSize=.65f;cc.cullingMask=1<<30;cc.clearFlags=CameraClearFlags.SolidColor;cc.backgroundColor=Color.clear;
 cc.transform.rotation=Quaternion.Euler(38,-23,0);cc.transform.position=model.position+V.up*meshes[icon].bounds.center.y-cc.transform.forward*4;
 var rt=RenderTexture.GetTemporary(128,128,24,RenderTextureFormat.ARGB32);
 var prev=RenderTexture.active;cc.targetTexture=rt;cc.enabled=false;cc.aspect=1;cc.Render();
 RenderTexture.active=rt;icons[i]=new Texture2D(128,128,TextureFormat.RGBA32,true);
 icons[i].ReadPixels(new Rect(0,0,128,128),0,0);icons[i].Apply();RenderTexture.active=prev;
 cc.targetTexture=null;RenderTexture.ReleaseTemporary(rt);model.gameObject.SetActive(false);Destroy(cc.gameObject);}
 tile=new Texture2D(48,48,TextureFormat.RGBA32,false);
 for(int i=0;i<48;i++)for(int j=0;j<48;j++){float a=Max(0,Abs(i-23.5f)-12),b=Max(0,Abs(j-23.5f)-12);tile.SetPixel(i,j,new Color(1,1,1,Clamp01(11.6f-Sqrt(a*a+b*b))));}tile.Apply();
 sensitivity=Clamp(PlayerPrefs.GetInt("stick",1),0,2);stage=Max(1,PlayerPrefs.GetInt("stage",1));wide=false;
 ResetBoard();
 }
 Transform Show(Mesh mesh,Material mat,float s){
 GameObject o=new GameObject(mesh.name);o.AddComponent<MeshFilter>().sharedMesh=mesh;o.AddComponent<MeshRenderer>().sharedMaterial=mat;o.transform.localScale=V.one*s;return o.transform;}
 void Put(int id,float x,float z,float yaw=0,int kind=-1,float scale=0){
 if(kind<0)kind=id;
 float width=scale>0?scale:size[id];
 if(id!=8&&id!=9&&Value(Volume(meshes[kind].bounds.size*width))==1)width*=Tiny;
 var a=new Toy{id=id,size=width,fit=width*fit[kind]};a.tr=new GameObject("Piece "+kind).transform;
 a.tr.position=new V(x,.003f,z);a.tr.rotation=Quaternion.Euler(0,yaw,0);
 a.points=Value(Volume(meshes[kind].bounds.size*width));
 a.model=Show(meshes[kind],candy,width);a.model.SetParent(a.tr,false);
 a.shadow=Show(square,shade,width*1.25f);a.shadow.position=new V(x+.041f,.003f,z-.05f);
 a.rb=Solids.Attach(a.tr.gameObject,kind,width,hulls[kind]);a.rb.isKinematic=true;a.colliders=a.tr.GetComponentsInChildren<Collider>();
 a.tr.gameObject.AddComponent<Resilience>().Setup(a.model.GetComponent<Renderer>(),a.rb,width,id==1||id==2?.048f:id==0||id==5||id==6?.116f:.069f);
 toys.Add(a);}
 readonly List<Pavilion> parks=new List<Pavilion>();
 List<Factory.Part>[] plans=new List<Factory.Part>[3];
 void Park(int type,float x,float z,float angle){
 var plan=plans[type];
 var group=new Pavilion(plan,new V(x,0,z),angle);parks.Add(group);
 for(int i=0;i<plan.Count;i++){
 var rb=group.parts[i];var m=plan[i].mesh;
 var a=new Toy{id=99,rb=rb,tr=rb.transform,fit=m.bounds.extents.magnitude,size=1,park=group};
 a.colliders=rb.GetComponents<Collider>();float v=0;foreach(BoxCollider c in a.colliders)v+=Volume(c.size);a.points=Value(v);a.model=Show(m,candy,1);a.model.SetParent(a.tr,false);
 a.shadow=Show(square,shade,Min(.91f,Max(.33f,m.bounds.size.x*1.34f)));
 a.shadow.position=new V(rb.position.x+.032f,.003f,rb.position.z-.05f);
 a.shadow.gameObject.SetActive(rb.position.y<.08f);
 a.tr.gameObject.AddComponent<Resilience>().Setup(a.model.GetComponent<Renderer>(),rb,1,.016f);
 toys.Add(a);}
 }
 void Stack(float x,float z){
 // A stepped stack with three narrower courses near the crown.
 var group=new Pavilion(new List<Factory.Part>(),new V(x,0,z),0);parks.Add(group);
 for(int j=0;j<7;j++){
 int count=new[]{4,3,3,2,2,2,1}[j];
 for(int k=0;k<count;k++)for(int l=0;l<count;l++){
 float mid=(count-1)*.5f;
 Put(4,x+(k-mid)*.246f*Tiny,z+(l-mid)*.246f*Tiny,j%2*90,4,.326f);
 var a=toys[toys.Count-1];a.tr.position+=V.up*(j*.243f*Tiny);a.park=group;
 a.shadow.gameObject.SetActive(j==0);group.parts.Add(a.rb);}}
 }
 void Garage(int id,float x,float z,int group){
 float difficulty=Clamp01((stage-1)/7f);
 bool flip=(group+stage)%2==0;
 // Three lanes of successively wider bays. Increase the size of each class with stage.
 float side=flip?-1:1;
 for(int lane=0;lane<3;lane++){
 int count=lane==0?4:lane==1?3:2;
 bool big=lane==2;
 float dx=lane==0?-.99f:lane==1?-.23f:.76f;
 for(int j=0;j<count;j++){
 int n=(group+j+lane+stage)%3;
 int kind=id==1?new[]{10,1,11}[n]:new[]{12,2,13}[n];
 float width=(big?1.03f:lane==1?.705f:.495f)+difficulty*(big?.17f:lane==1?.095f:.055f);
 width*=Random.Range(.945f,1.044f);
 float dz=(j-(count-1)*.5f)*(2.64f/count);
 Put(id,x+side*dx,z+dz,side*(lane==1?170:8),kind,width);
 }}}
 void Ring(int id,float x,float z,float r,int n,float offset=0){
 for(int i=0;i<n;i++){float a=2*PI*i/n+offset;Put(id,x+Sin(a)*r,z+Cos(a)*r,id==1||id==2?a*Rad2Deg+90:0);}}
 void ResetBoard(){
 foreach(var a in toys){a.tr.gameObject.SetActive(false);Destroy(a.tr.gameObject);Destroy(a.shadow.gameObject);}toys.Clear();parks.Clear();
 System.Array.Clear(nextHit,0,4);foreach(var voice in voices)voice.Stop();mode=0;held=false;keys.Clear();pit=eye=velocity=V.zero;lv=total=0;radius=.32f;span=1;aim=-1;noticeTime=0;
 System.Array.Clear(dwell,0,dwell.Length);score=lastGain=0;gainTime=0;guided=false;
 attempts=PlayerPrefs.GetInt("miss"+stage,0);
 roundLeft=90;seconds=limit=Budget()+Bonus();uses=new[]{2,2,1};effects=new float[3];
 Layout();CountMap();Plan();Time.timeScale=1;MoveCamera(0);
 }
 void Scatter(int id,int left){for(int i=0;i<3000&&left>0;i++){V p=new V(Random.Range(-7f,7f),0,Random.Range(-7f,7f));if(p.magnitude<(id==8?3.5f:2f))continue;
 bool ok=true;foreach(var park in parks)if((park.origin-p).magnitude<1.52f)ok=false;if(!ok)continue;foreach(var a in toys)if((a.tr.position-p).magnitude<(a.id==8||a.id==9?2.55f:a.fit+.26f)){ok=false;break;}if(ok){Put(id,p.x,p.z);left--;}}}
 // Optional trays only. Preserve a safe approach to every mandatory collection.
 void Hazards(){
 var supports=toys.FindAll(t=>(t.id==4||t.id==29)&&t.park==null&&t.tr.position.magnitude>3.9f);
 var support=supports[Random.Range(0,supports.Count)];
 V spot=support.tr.position;
 bool onTop=tier>0||Random.value<.5f;
 if(onTop){
 Put(8,spot.x,spot.z);
 var bomb=toys[toys.Count-1];
 bomb.tr.position+=V.up*(support.size*meshes[support.id].bounds.max.y+.004f);
 bomb.shadow.gameObject.SetActive(false);
 bomb.rb.isKinematic=false;}
 if(!onTop||tier>0){
 // Pick an open space beside a pastry on the outside counters.
 var sides=new List<V>();
 foreach(var t in toys){
 V p=t.tr.position;
 if(t.id<37||t.id>44||Abs(Abs(p.z)-7.33f)>.01f||Abs(p.x)>5.6f)continue;
 p.z-=Sign(p.z)*.405f;
 if((p-spot).magnitude<3f||p.x>4&&p.z>0)continue;
 if(!toys.Exists(o=>(o.tr.position-p).sqrMagnitude<Pow(o.fit+.188f,2)))sides.Add(p);}
 if(sides.Count>0){V p=sides[Random.Range(0,sides.Count)];Put(8,p.x,p.z);toys[toys.Count-1].rb.isKinematic=false;}
 else Scatter(8,1);}
 }
 void FixedUpdate(){
 if(mode!=1)return;
 float step=Time.fixedDeltaTime;
 pit+=velocity*step;pit.x=Clamp(pit.x,-7.79f,7.79f);pit.z=Clamp(pit.z,-7.79f,7.79f);
 radius=MoveTowards(radius,Radius(lv),step*.09f);
 Observe();center=pit;opening=radius;ground.Pose(pit,radius);
 foreach(var park in parks){
 if(!park.active&&(pit-park.origin).magnitude<radius+1.31f)park.Wake();
 if(park.active)park.Check();}
 for(int i=toys.Count-1;i>=0;i--){var a=toys[i];if(a.park!=null&&!a.park.active)continue;V p=a.id==8?a.rb.worldCenterOfMass-V.up*.37f*a.size:a.rb.position;
 V dif=pit-p;dif.y=0;float d=dif.magnitude;
 bool magnet=effects[0]>0&&a.id!=8&&d<radius*2.45f;
 if(a.rb.isKinematic){
 if(!magnet&&d>radius+a.fit+.52f)continue;
 a.rb.isKinematic=false;a.rb.WakeUp();}
 // Only count after the top of the entire rigid body clears the underside.
 if(a.id==8||p.y<-.12f){
 float top=float.MinValue;
 foreach(var c in a.colliders)top=Max(top,c.bounds.max.y);
 if(top<-.09f){a.tr.gameObject.SetActive(false);Eat(a);toys.RemoveAt(i);if(mode==5)return;continue;}
 }
 a.falling=p.y<-.055f;
 if(magnet&&d>radius&&p.y>-.01f)a.rb.AddForce(dif.normalized*7,ForceMode.Acceleration);
 bool visible=!(a.id==8&&a.rb.worldCenterOfMass.y>.23f)&&!a.falling&&(a.park==null||p.y<.14f);if(a.shadow.gameObject.activeSelf!=visible)a.shadow.gameObject.SetActive(visible);
 a.shadow.position=new V(p.x+.041f,.003f,p.z-.05f);
 if(a.id!=8&&(a.park==null||a.id!=99)&&a.rb.IsSleeping()&&d>radius+a.fit+.78f&&!a.falling)a.rb.isKinematic=true;
 else if(d<radius+a.fit+.03f&&a.rb.IsSleeping())a.rb.WakeUp();
 }}
 void Eat(Toy a){
 int id=a.id;Destroy(a.tr.gameObject);Destroy(a.shadow.gameObject);
 if(id==8){SetMode(5);}else if(id==9){float add=Min(5,Max(0,roundLeft-seconds));seconds+=add;limit=Max(limit,seconds);Tell(add<.01f?"已达 90 秒上限":"+"+add.ToString("0.#")+" s");}
 else{total++;score+=a.points;lastGain=a.points;gainTime=.62f;
 while(score>=Need(lv+1)){lv++;Tell("LEVEL  "+(lv+1));}
 id=Category(id);if(id>=0&&targets[id]>0){targets[id]--;if(targets[id]==0&&aim==id)aim=-1;}}
 HitBeat(a.id,a.points);
 }
 void Tell(string m){notice=m;noticeTime=1.05f;}
 void SetMode(int m){mode=m;Time.timeScale=m>=2?0:1;held=false;keys.Clear();velocity=V.zero;}
 void OnApplicationFocus(bool active){if(!active&&mode==1)SetMode(2);}
 int Key(KeyCode a,KeyCode b)=>keys.Contains(a)||keys.Contains(b)?1:0;
 void AdvanceTimer(float dt){
 roundLeft=Max(0,roundLeft-dt);
 seconds=Min(roundLeft,seconds-Max(0,dt-effects[2]));
 }
 void Update(){
 float dt=Time.deltaTime;
 V mouse=Input.mousePosition;pointer=new Vector2(mouse.x,Screen.height-mouse.y)/scaleUI;
 if(Input.GetMouseButtonDown(0))down=true;
 if(held&&!Input.GetMouseButton(0))held=false;
 if(Input.GetKeyDown(KeyCode.J))StickMode();
 if(Input.GetKeyDown(KeyCode.Return))Continue();
 if(Input.GetKeyDown(KeyCode.R))ResetBoard();
 if(Input.GetKeyDown(KeyCode.V))SwitchView();
 if(Input.GetKeyDown(KeyCode.T))ChangeSpeed();
 if(Input.GetKeyDown(KeyCode.G)){guided=!guided;aim=-1;}
 if(Input.GetKeyDown(KeyCode.M))mute=!mute;
 for(int i=0;i<3;i++)if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i)))Boost(i);
 if(mode==1&&!testing){
 gainTime-=dt;AdvanceTimer(Time.unscaledDeltaTime);
 for(int i=0;i<3;i++)effects[i]=Max(0,effects[i]-dt);
 noticeTime-=dt;
 V v=new V(Key(KeyCode.RightArrow,KeyCode.D)-Key(KeyCode.LeftArrow,KeyCode.A),0,Key(KeyCode.UpArrow,KeyCode.W)-Key(KeyCode.DownArrow,KeyCode.S));
 if(held)v=Stick(pointer);
 v=V.ClampMagnitude(v,1);
 Drive(v,dt);
  if(Remaining==0){PlayerPrefs.DeleteKey("miss"+stage);PlayerPrefs.SetInt("stage",stage+1);PlayerPrefs.Save();SetMode(3);}
 else if(seconds<=0){PlayerPrefs.SetInt("miss"+stage,attempts+1);PlayerPrefs.Save();SetMode(4);}}
 MoveCamera(dt);
 }
 void MoveCamera(float dt){
 float aspect=cam.aspect;scaleUI=Min(Screen.width/420f,Screen.height/670f,1.65f);
 float h=wide?Max(8.55f/aspect,7.15f/Max(.34f,1-250*scaleUI/Screen.height)):Max(1.23f,1.14f/aspect)*span;
 cam.orthographicSize=h;
 if(wide)eye=V.forward*(h*47*scaleUI/Screen.height/.835f);
 else{float bx=Min(.68f,h*aspect*.17f),bz=Min(.64f,h*.15f);eye.x=Clamp(eye.x,pit.x-bx,pit.x+bx);eye.z=Clamp(eye.z,pit.z-bz,pit.z+bz);}
 cam.transform.position=eye-cam.transform.forward*24;
 Shader.SetGlobalVector("_Pit",new Vector4(pit.x,pit.z,radius,.03f+.97f*(score-Need(lv))/(Need(lv+1)-Need(lv))));
 }
 static Color Col(int c,float a=1)=>new Color(((c>>16)&255)/255f,((c>>8)&255)/255f,(c&255)/255f,a);
 void Panel(Rect r,int color,float alpha=1){
 GUI.color=Color.white;GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,Col(color,alpha),0,Min(15,Min(r.width,r.height)*.32f));GUI.color=Color.white;}
 void Text(Rect r,string text,int n,int col=0xffffff){style.fontSize=RoundToInt(n);style.normal.textColor=Col(col);GUI.Label(r,text,style);}
 Vector2 pointer;bool down;
 bool Hit(Rect r){if(down&&r.Contains(pointer)){down=false;return true;}return false;}
 void Boost(int i){if(mode>1||uses[i]==0||effects[i]>0)return;if(i==2&&roundLeft-seconds<.01f){Tell("已达 90 秒上限");return;}mode=1;uses[i]--;effects[i]=i==0?7:i==1?6:Min(8,roundLeft-seconds);Tell((i==0?"磁铁":i==1?"加速":"冰冻")+"   "+effects[i].ToString("0.#")+" 秒");}
 void Continue(){if(mode==2)SetMode(1);else if(mode>=3){if(mode==3)stage++;ResetBoard();}}
 void SwitchView(){wide=!wide;eye=pit;PlayerPrefs.SetInt("wide",wide?1:0);}
 void ChangeSpeed(){pace=pace==1?1.2f:pace>1?.75f:1;}
 bool Button(Rect r,string txt,int c=0x324c80,int fs=16){
 Panel(new Rect(r.x,r.y+3,r.width,r.height),0x0b1636);Panel(r,c);Text(r,txt,fs);return Hit(r);}
 void OnGUI(){
 if(tile==null||scaleUI<=0)return;
 if(style==null){style=new GUIStyle(GUI.skin.label);style.alignment=TextAnchor.MiddleCenter;style.fontStyle=FontStyle.Bold;style.font=Font.CreateDynamicFontFromOSFont(new[]{"PingFang SC","Heiti SC","Arial Unicode MS","Arial"},32);}
 float w=Screen.width/scaleUI,h=Screen.height/scaleUI,m=w/2;
 GUI.matrix=Matrix4x4.Scale(new V(scaleUI,scaleUI,1));
 Event e=Event.current;
 if(e.type==EventType.KeyUp)keys.Remove(e.keyCode);
 if(e.type==EventType.KeyDown){
 if(e.keyCode==KeyCode.Escape){if(mode<=1)SetMode(2);else if(mode==2)SetMode(1);e.Use();}
 else if(mode<=1&&(e.keyCode==KeyCode.A||e.keyCode==KeyCode.S||e.keyCode==KeyCode.D||e.keyCode==KeyCode.W||(e.keyCode>=KeyCode.UpArrow&&e.keyCode<=KeyCode.RightArrow))){keys.Add(e.keyCode);mode=1;}}
 int clock=CeilToInt(Max(0,seconds));
 Panel(new Rect(m-183,11,93,47),tier==2?0x862457:tier==1?0xb54925:0x17294b);
 Text(new Rect(m-183,12,93,24),"第 "+stage+" 关",14);Text(new Rect(m-183,34,93,21),difficulty,12,0xffdc70);
 if(Button(new Rect(m+85,13,48,42),"G 路线",guided?0x1e987e:0x253e70,11)&&mode<=1){guided=!guided;aim=-1;}
 Panel(new Rect(m-78,9,156,49),0xffc340);Panel(new Rect(m-76,11,152,45),0x102040);
 Text(new Rect(m-69,10,138,38),(clock/60).ToString("00")+":"+(clock%60).ToString("00"),25,seconds<15?0xff8067:0xffffff);
 Panel(new Rect(m-55,47,110*Clamp01(seconds/limit),4),effects[2]>0?0x55dbff:0x51e0a4);
 if(Button(new Rect(m+138,13,44,42),"II",0x253e70,20)&&mode<=1){SetMode(2);return;}
 Panel(new Rect(m-201,66,402,56),0x102345,.96f);
 for(int i=0;i<5;i++){
 float l=m-200+i*80;
 if(i==4)Panel(new Rect(l+1,68,76,52),0x553054,.89f);
 GUI.DrawTexture(new Rect(l+1,67,38,38),icons[i]);
 Text(new Rect(l,100,41,19),names[i],10,0xd8eaff);
 Text(new Rect(l+36,70,42,26),targets[i]>0?targets[i].ToString():"OK",17,targets[i]==0?0x68edac:0xffffff);
 Text(new Rect(l+33,96,47,22),i==4?"Lv."+(cakeLevel+1):"共 "+inventory[i],10,i==4?0xffda89:0x9dd9ff);
 if(Hit(new Rect(l,68,80,53))&&mode<=1){guided=false;aim=(targets[i]>0&&aim!=i)?i:-1;}}
 V pix=cam.WorldToScreenPoint(pit)/scaleUI;float px=pix.x,py=h-pix.y,rp=radius*h*.5f/cam.orthographicSize;
 float ly=wide?h-122:py+rp*.91f+9;
 Panel(new Rect((wide?m:px)-62,ly,124,25),0x091934,.84f);
 Text(new Rect((wide?m:px)-62,ly,124,25),"Lv."+(lv+1)+"   "+(score-Need(lv))+" / "+(Need(lv+1)-Need(lv)),14,0xffdd68);
 if(gainTime>0&&!wide)Text(new Rect(px+65,ly,44,23),"+"+lastGain,15,0xffef96);
 if((guided||Remaining<=10&&aim<0)&&mode<=1)Guide(px,py,rp,h);
 if(aim>=0&&!guided){
 Toy best=null;float min=999;foreach(var a in toys)if(Category(a.id)==aim&&!a.falling){float d=(a.tr.position-pit).sqrMagnitude;if(d<min){min=d;best=a;}}
 if(best!=null){V p=cam.WorldToScreenPoint(best.tr.position)/scaleUI;Vector2 dir=new Vector2(p.x-px,h-p.y-py).normalized;
 for(int j=0;j<3;j++){Vector2 q=new Vector2(px,py)+dir*(rp+12+j*10);Panel(new Rect(q.x-4,q.y-4,8,8),0xffda41);}}}
 if(mode<=1){Panel(new Rect(m-92,123,184,21),0x102345,.74f);
 Text(new Rect(m-92,123,184,21),"剩 "+Remaining+" 件   ·   "+score+" 分",12,0xffefb4);
 if(mode==1&&targets[4]>0&&lv<cakeLevel&&Remaining<=12)Text(new Rect(m-146,149,292,23),"再吃 "+(Need(cakeLevel)-score)+" 分，挑战巨型蛋糕",13,0xffeda3);}
 if(mode==0||noticeTime>0&&!(targets[4]>0&&lv<cakeLevel&&Remaining<=12)){float yy=mode==0?h-159:146;Panel(new Rect(m-148,yy,296,35),0x0b1835,.89f);Text(new Rect(m-148,yy,296,35),mode==0?"多吃点心升级 · 吞到炸弹立即失败":notice,15);}
 if(mode==0){Panel(new Rect(m-147,h-122,294,28),0x102345,.94f);
 Text(new Rect(m-147,h-122,294,28),"G 指路   ·   J 调摇杆灵敏度"+(Bonus()>0?"  +"+Bonus()+" 秒":""),12,0xa6f5dd);}
 if(held){float pad=StickRange+9;Panel(new Rect(anchor.x-pad,anchor.y-pad,pad*2,pad*2),0xffffff,.18f);Panel(new Rect(anchor.x+drag.x-16,anchor.y+drag.y-16,32,32),0xffffff,.66f);}
 for(int i=0;i<3;i++){
 string name=i==0?"磁铁":i==1?"加速":"冰冻";
 int tint=i==0?0x7052da:i==1?0xe55c36:0x088fc6;
 if(Button(new Rect(m-154+i*107,h-76,94,49),(i+1)+" "+name+"  "+(effects[i]>0?CeilToInt(effects[i])+"s":"×"+uses[i]),uses[i]==0&&effects[i]<=0?0x465573:tint,15)&&mode<=1&&uses[i]>0&&effects[i]<=0){
 Boost(i);}}
 if(mode>=2){
 GUI.color=Col(0x050e24,.65f);GUI.DrawTexture(new Rect(0,0,w,h),Texture2D.whiteTexture);GUI.color=Color.white;
 float y=h/2-166;Panel(new Rect(m-166,y,332,334),0x142952);
 Text(new Rect(m-160,y+17,320,48),mode==2?"暂停中":mode==3?"收集完成！":mode==5?"吞到炸弹，挑战失败":"时间到",28,0xffd465);
 Text(new Rect(m-161,y+58,322,49),mode==2?"小食 1 分起 · 大件最高 36 分 · G 指路\n时钟最多 +5 秒    吞炸弹即失败    R 重开":("还剩 "+Remaining+" 件    "+score+" 分    Lv."+(lv+1))+(mode==4&&tier>0?"\n重试时间补偿  +"+Retry(attempts+1)+" 秒":""),14);
 if(Button(new Rect(m-122,y+112,244,24),"J  摇杆灵敏度   "+StickName,0x245776,12))StickMode();
 if(Button(new Rect(m-139,y+141,133,41),wide?"固定全景":"成长跟随")){wide=!wide;eye=pit;PlayerPrefs.SetInt("wide",wide?1:0);}
 if(Button(new Rect(m+6,y+141,133,41),pace==1?"舒缓":pace>1?"轻快":"慢速"))pace=pace==1?1.2f:pace>1?.75f:1;
 if(Button(new Rect(m-139,y+193,133,40),mute?"音效关":"音效开"))mute=!mute;
 if(Button(new Rect(m+6,y+193,133,40),"重开  R")){ResetBoard();return;}
 if(Button(new Rect(m-139,y+251,278,54),mode==2?"继续游戏  ↵":mode==3?"下一关  ↵":"再试一次",0x149b76,20)){
 Continue();}down=false;return;}
 if(down){down=false;held=true;mode=1;drag=Vector2.zero;anchor=pointer;}
 }
}
