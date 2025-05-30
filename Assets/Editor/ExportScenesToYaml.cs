#if UNITY_EDITOR
    using UnityEditor;
    using UnityEngine;
    using System.IO;
    using System.Text;
    
    public static class ExportScenesToYaml
    {
        [MenuItem("Tools/Export Scenes To YAML")]
        public static void ExportScenes()
        {
            var scenes = EditorBuildSettings.scenes;
            StringBuilder yaml = new StringBuilder();
            yaml.AppendLine("scenes:");
    
            for (int i = 0; i < scenes.Length; i++)
            {
                var scene = scenes[i];
                if (!scene.enabled) continue;
    
                string sceneName = Path.GetFileNameWithoutExtension(scene.path);
                string scenePath = scene.path.Replace("\\", "/");
    
                yaml.AppendLine($"  - index: {i}");
                yaml.AppendLine($"    name: {sceneName}");
                yaml.AppendLine($"    path: {scenePath}");
            }
    
            string outputPath = "Assets/SceneList.yaml";
            File.WriteAllText(outputPath, yaml.ToString());
            AssetDatabase.Refresh();
    
            Debug.Log($"✅ Exported {scenes.Length} scenes to {outputPath}");
        }
    }
#endif