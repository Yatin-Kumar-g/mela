using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using System.IO;
namespace Mela
{
    public static class AndroidBuild
    {
        [MenuItem("Mela/Build Android APK")]
        public static void Build()
        {
            if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.Android)
                throw new System.Exception("Switch to Android in Build Profiles first.");
            const string path="Assets/Fair.unity";
            if(!File.Exists(path))
            {
                var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
                EditorSceneManager.SaveScene(scene,path);
                EditorSceneManager.CloseScene(scene,true);
            }
            PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;
            PlayerSettings.productName="Mela Empire";
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android,"com.melaempire.firstfair");
            EditorUserBuildSettings.buildAppBundle=false;
            Directory.CreateDirectory("Builds");
            var report=BuildPipeline.BuildPlayer(new[]{path},"Builds/Mela.apk",BuildTarget.Android,BuildOptions.None);
            if(report.summary.result!=BuildResult.Succeeded) throw new System.Exception("APK build failed");
        }
    }
}
