using UnityEditor;

public static class PlayMenu
{
	[MenuItem("Edit/Play", priority = 0)]
	public static void TogglePlay()
	{
		EditorApplication.isPlaying = !EditorApplication.isPlaying;
	}
}


