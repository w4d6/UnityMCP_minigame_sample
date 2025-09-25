using UnityEngine;

public static class Bootstrap
{
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void InitializeOnLoad()
	{
		// Camera
		var mainCameraObj = new GameObject("Main Camera");
		var camera = mainCameraObj.AddComponent<Camera>();
		camera.orthographic = true;
		camera.orthographicSize = 8f;
		mainCameraObj.transform.position = new Vector3(0f, 0f, -10f);
		mainCameraObj.tag = "MainCamera";

		// GameManager
		var gameManagerObj = new GameObject("GameManager");
		var gameManager = gameManagerObj.AddComponent<GameManager>();

		// EnemySpawner
		var spawnerObj = new GameObject("EnemySpawner");
		var spawner = spawnerObj.AddComponent<EnemySpawner>();
		spawner.Initialize(gameManager);
		gameManager.RegisterSpawner(spawner);

		// Player
		var playerObj = new GameObject("Player");
		var player = playerObj.AddComponent<PlayerController>();
		player.Initialize(gameManager);
	}
}



