using UnityEditor;
using System.IO;

namespace DiceAlchemy
{
    public static class BuildScript
    {
        [MenuItem("DiceAlchemy/Build/Android")]
        public static void BuildAndroid() => DoBuild(BuildTarget.Android, "DiceAlchemy.apk");

        [MenuItem("DiceAlchemy/Build/iOS")]
        public static void BuildIOS() => DoBuild(BuildTarget.iOS, null);

        // headless entry points for -executeMethod
        public static void BuildAndroidHeadless() => DoBuild(BuildTarget.Android, "DiceAlchemy.apk");
        public static void BuildIOSHeadless() => DoBuild(BuildTarget.iOS, null);
        public static void BuildWebGLHeadless() => DoBuild(BuildTarget.WebGL, null);

        private static void DoBuild(BuildTarget target, string apkName)
        {
            string[] scenes = { "Assets/Scenes/Main.unity" };
            string dir = target == BuildTarget.Android ? "Builds/Android" :
                         target == BuildTarget.iOS ? "Builds/iOS" : "Builds/WebGL";
            Directory.CreateDirectory(dir);

            string path = apkName != null ? Path.Combine(dir, apkName) : dir;
            UnityEditor.BuildPlayerOptions opts = new UnityEditor.BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = path,
                target = target,
                options = BuildOptions.None
            };

            UnityEditor.Build.Reporting.BuildReport report = BuildPipeline.BuildPlayer(opts);
            string result = report.summary.result.ToString();

            if (result == "Succeeded")
            {
                UnityEngine.Debug.Log($"[BUILD] {target} OK → {path}");
            }
            else
            {
                UnityEngine.Debug.LogError($"[BUILD] {target} FAILED ({result}), {report.summary.totalErrors} errors");
                foreach (var step in report.steps)
                {
                    foreach (var msg in step.messages)
                    {
                        if (msg.content.Contains("error", System.StringComparison.OrdinalIgnoreCase))
                            UnityEngine.Debug.LogError($"  {msg.content}");
                    }
                }
                EditorApplication.Exit(1);
            }
        }
    }
}
