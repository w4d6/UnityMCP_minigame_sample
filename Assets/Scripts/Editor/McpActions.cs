using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public static class McpActions
{
	[MenuItem("MCP/Scene/CreateOrOpenMain", priority = 0)]
	public static void CreateOrOpenMain()
	{
		var sceneDir = "Assets/Scenes";
		var scenePath = Path.Combine(sceneDir, "Main.unity");
		if (!Directory.Exists(sceneDir))
		{
			Directory.CreateDirectory(sceneDir);
		}
		if (File.Exists(scenePath))
		{
			EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
		}
		else
		{
			var newScene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
			EditorSceneManager.SaveScene(newScene, scenePath);
		}
	}

	[MenuItem("MCP/Save", priority = 1)]
	public static void SaveAll()
	{
		EditorSceneManager.SaveOpenScenes();
		AssetDatabase.SaveAssets();
		AssetDatabase.Refresh();
	}

	[MenuItem("MCP/Play", priority = 2)]
	public static void TogglePlay()
	{
		EditorApplication.isPlaying = !EditorApplication.isPlaying;
	}

	private static double _stopAt = -1;

	[MenuItem("MCP/Play 5s", priority = 3)]
	public static void PlayFor5Seconds()
	{
		if (EditorApplication.isPlaying)
		{
			return;
		}
		EditorApplication.isPlaying = true;
		_stopAt = EditorApplication.timeSinceStartup + 5.0f;
		EditorApplication.update -= UpdatePlayTimer;
		EditorApplication.update += UpdatePlayTimer;
	}

	private static void UpdatePlayTimer()
	{
		if (_stopAt > 0 && EditorApplication.timeSinceStartup >= _stopAt)
		{
			_stopAt = -1;
			EditorApplication.update -= UpdatePlayTimer;
			EditorApplication.isPlaying = false;
		}
	}
}


