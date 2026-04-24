using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public class RenderPipelineChecker : EditorWindow
{
    [MenuItem("Tools/Check Render Pipeline")]
    public static void CheckRenderPipeline()
    {
        string pipeline = "Built-in Render Pipeline";

        if (GraphicsSettings.defaultRenderPipeline != null)
        {
            var pipelineAsset = GraphicsSettings.defaultRenderPipeline;
            if (pipelineAsset.GetType().Name.Contains("UniversalRenderPipelineAsset"))
            {
                pipeline = "Universal Render Pipeline (URP)";
            }
            else if (pipelineAsset.GetType().Name.Contains("HDRenderPipelineAsset"))
            {
                pipeline = "High Definition Render Pipeline (HDRP)";
            }
        }

        Debug.Log($"Current Render Pipeline: {pipeline}");
        EditorUtility.DisplayDialog("Render Pipeline Info", $"Current Render Pipeline: {pipeline}", "OK");
    }
}

