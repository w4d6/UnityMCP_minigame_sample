using UnityEngine;

public class Bullet : MonoBehaviour
{
	[SerializeField] private float speed = 12f;
	[SerializeField] private float lifetime = 4f;

	private Vector2 direction = Vector2.up;
	private GameManager gameManager;

	private void Start()
	{
		Destroy(gameObject, lifetime);
		var sr = gameObject.AddComponent<SpriteRenderer>();
		sr.sprite = SpriteLoader.GetSprite(SpriteType.Bullet);
		var rb = gameObject.AddComponent<Rigidbody2D>();
		rb.gravityScale = 0f;
		rb.bodyType = RigidbodyType2D.Kinematic;
		var col = gameObject.AddComponent<BoxCollider2D>();
		col.isTrigger = true;

		// 弾も約10%サイズ
		transform.localScale = new Vector3(0.1f, 0.1f, 1f);

		// Find GameManager in scene
		var gmObj = GameObject.Find("GameManager");
		if (gmObj != null) gameManager = gmObj.GetComponent<GameManager>();
	}

	public void SetDirection(Vector2 dir)
	{
		direction = dir.normalized;
	}

	private void Update()
	{
		transform.Translate(direction * speed * Time.deltaTime);
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.CompareTag("Enemy") || other.GetComponent<Enemy>() != null)
		{
			Destroy(other.gameObject);
			Destroy(gameObject);
			if (gameManager != null)
			{
				gameManager.OnEnemyDestroyed();
			}
		}
	}
}


