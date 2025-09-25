using UnityEngine;

public class GameManager : MonoBehaviour
{
	public int playerLives = 3;
	public int score = 0;
    private UnityEngine.UI.Text scoreText;

	private EnemySpawner enemySpawner;

	public void RegisterSpawner(EnemySpawner spawner)
	{
		enemySpawner = spawner;
	}

	public void OnEnemyDestroyed()
	{
		score += 10;
        UpdateScoreUI();
	}

	public void OnPlayerHit()
	{
		playerLives--;
		if (playerLives <= 0)
		{
			RestartGame();
		}
	}

	private void RestartGame()
	{
		// Clear enemies
		var enemies = GameObject.FindGameObjectsWithTag("Enemy");
		foreach (var e in enemies)
		{
			Object.Destroy(e);
		}

		// Respawn
		if (enemySpawner != null)
		{
			enemySpawner.SpawnGrid();
		}

        // Reset score and update UI
        score = 0;
        UpdateScoreUI();
	}

    private void Start()
    {
        EnsureScoreUI();
        UpdateScoreUI();
    }

    private void EnsureScoreUI()
    {
        var canvasObj = GameObject.Find("Canvas");
        if (canvasObj == null)
        {
            canvasObj = new GameObject("Canvas");
            var canvas = canvasObj.AddComponent<UnityEngine.Canvas>();
            canvas.renderMode = UnityEngine.RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
            canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();
        }

        var scoreObj = GameObject.Find("ScoreText");
        if (scoreObj == null)
        {
            scoreObj = new GameObject("ScoreText");
            scoreObj.transform.SetParent(canvasObj.transform);
            var text = scoreObj.AddComponent<UnityEngine.UI.Text>();
            text.font = UnityEngine.Resources.GetBuiltinResource<UnityEngine.Font>("Arial.ttf");
            text.fontSize = 24;
            text.alignment = UnityEngine.TextAnchor.UpperLeft;
            var rect = scoreObj.GetComponent<UnityEngine.RectTransform>();
            rect.anchorMin = new UnityEngine.Vector2(0, 1);
            rect.anchorMax = new UnityEngine.Vector2(0, 1);
            rect.pivot = new UnityEngine.Vector2(0, 1);
            rect.anchoredPosition = new UnityEngine.Vector2(10, -10);
            rect.sizeDelta = new UnityEngine.Vector2(300, 60);
        }
        scoreText = GameObject.Find("ScoreText").GetComponent<UnityEngine.UI.Text>();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {score}";
        }
    }
}



