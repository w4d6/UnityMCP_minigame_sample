using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
	[SerializeField] private int columns = 11;
	[SerializeField] private int rows = 5;
	[SerializeField] private float spacingX = 1.2f;
	[SerializeField] private float spacingY = 1.0f;
	[SerializeField] private float leftBound = -7.5f;
	[SerializeField] private float rightBound = 7.5f;
	[SerializeField] private float moveSpeed = 2.0f;
	[SerializeField] private float moveDownAmount = 0.5f;

	private Vector3 direction = Vector3.right;
	private GameManager gameManager;

	public void Initialize(GameManager gm)
	{
		gameManager = gm;
		SpawnGrid();
	}

	public void SpawnGrid()
	{
		foreach (Transform child in transform)
		{
			Destroy(child.gameObject);
		}

		Vector3 start = new Vector3(-((columns - 1) * spacingX) * 0.5f, 5.0f, 0f);
		for (int y = 0; y < rows; y++)
		{
			for (int x = 0; x < columns; x++)
			{
				var enemyObj = new GameObject($"Enemy_{y}_{x}");
				enemyObj.transform.SetParent(transform, worldPositionStays: false);
				enemyObj.transform.localPosition = start + new Vector3(x * spacingX, -y * spacingY, 0f);
				var enemy = enemyObj.AddComponent<Enemy>();
				enemy.Initialize(enemyObj.transform.localPosition);
			}
		}
	}

	private void Update()
	{
		transform.Translate(direction * moveSpeed * Time.deltaTime);
		if (transform.position.x < leftBound)
		{
			StepDownAndReverse();
		}
		else if (transform.position.x > rightBound)
		{
			StepDownAndReverse();
		}
	}

	private void StepDownAndReverse()
	{
		direction = -direction;
		transform.position += Vector3.down * moveDownAmount;
	}
}



