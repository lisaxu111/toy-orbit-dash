using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEditor.Build.Reporting;
using System.IO;
public static class Pack {
 [InitializeOnLoadMethod] static void Register(){
 EditorApplication.playModeStateChanged+=state=>{
 if(state==PlayModeStateChange.EnteredPlayMode&&SessionState.GetBool("Depth.Check",false)){
 SessionState.SetBool("Depth.Check",false);
 EditorApplication.delayCall+=()=>{try{var o=UnityEngine.Object.FindAnyObjectByType<Orbit>();if(SessionState.GetBool("Orbit.BombTest",false)){SessionState.SetBool("Orbit.BombTest",false);o.BombTrial();}else o.Trial();}finally{EditorApplication.isPlaying=false;}};
 }
 if(state==PlayModeStateChange.EnteredEditMode&&SessionState.GetBool("Orbit.BuildAfterPlay",false)){
 SessionState.SetBool("Orbit.BuildAfterPlay",false);EditorApplication.delayCall+=Mac;
 }};
 }
 [MenuItem("Orbit/Test bombs and build")]
 public static void Bombs(){
 if(EditorApplication.isPlayingOrWillChangePlaymode)return;
 SessionState.SetBool("Orbit.BombTest",true);SessionState.SetBool("Orbit.BuildAfterPlay",true);TestRoutes();}
 [MenuItem("Orbit/Run food routes")]
 public static void TestRoutes(){
 if(EditorApplication.isPlayingOrWillChangePlaymode)return;
 SessionState.SetBool("Depth.Check",true);EditorApplication.isPlaying=true;
 }
 [MenuItem("Orbit/Build Mac")]
 public static void Mac(){
 if(EditorApplication.isPlayingOrWillChangePlaymode){
 SessionState.SetBool("Orbit.BuildAfterPlay",true);
 EditorApplication.isPlaying=false;
 return;
 }
 if(!File.Exists("Assets/Orbit.unity")){
 var sc=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
 if(!EditorSceneManager.SaveScene(sc,"Assets/Orbit.unity",true))return;
 }
 PlayerSettings.productName="Toy Orbit Dash";PlayerSettings.companyName="Orbit";
 PlayerSettings.colorSpace=ColorSpace.Gamma;
 PlayerSettings.defaultScreenWidth=860;PlayerSettings.defaultScreenHeight=820;
 PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.resizableWindow=true;
 Directory.CreateDirectory("Build");

 var result=BuildPipeline.BuildPlayer(new[]{"Assets/Orbit.unity"},"Build/ToyOrbitDash.app",BuildTarget.StandaloneOSX,BuildOptions.None);
 Debug.Log("ORBIT RESULT "+result.summary.result);
 }
}
