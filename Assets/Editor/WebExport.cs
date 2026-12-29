using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine.Rendering;
public static class WebExport
{
    public static void Run()
    {
        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        if (!scenes.Select(System.IO.Path.GetFileNameWithoutExtension).SequenceEqual(new[]{"Main","Play","Tutorial","Die"}))
            throw new System.Exception("Unexpected scene order");
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.WebGL,false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.WebGL,new[]{GraphicsDeviceType.OpenGLES3});
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = false;
        var report=BuildPipeline.BuildPlayer(scenes,"WebBeta",BuildTarget.WebGL,BuildOptions.None);
        if(report.summary.result!=BuildResult.Succeeded)EditorApplication.Exit(1);
    }
}
