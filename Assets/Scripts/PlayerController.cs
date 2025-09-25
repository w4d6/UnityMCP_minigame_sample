using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
	[SerializeField] private float moveSpeed = 6f;
	[SerializeField] private float xBounds = 7.5f;
	[SerializeField] private float fireCooldown = 0.25f;
	[SerializeField] private string bulletResourceName = "Sprites/Bullet";

	private float lastFire;
	private GameManager gameManager;

	public void Initialize(GameManager gm)
	{
		gameManager = gm;
		transform.position = new Vector3(0f, -4f, 0f);

		// 見た目と当たり判定を追加
		var sr = gameObject.AddComponent<SpriteRenderer>();
		sr.sprite = SpriteLoader.GetSprite(SpriteType.Player);
		var rb = gameObject.AddComponent<Rigidbody2D>();
		rb.gravityScale = 0f;
		rb.freezeRotation = true;
		var col = gameObject.AddComponent<BoxCollider2D>();
		col.isTrigger = false;

		// 全体サイズを約10%に縮小
		transform.localScale = new Vector3(0.1f, 0.1f, 1f);
	}

	private void Update()
	{
		float input = 0f;
		var keyboard = Keyboard.current;
		if (keyboard != null)
		{
			if (keyboard.leftArrowKey.isPressed || keyboard.aKey.isPressed) input -= 1f;
			if (keyboard.rightArrowKey.isPressed || keyboard.dKey.isPressed) input += 1f;
		}

		var pos = transform.position;
		pos.x += input * moveSpeed * Time.deltaTime;
		pos.x = Mathf.Clamp(pos.x, -xBounds, xBounds);
		transform.position = pos;

		if (keyboard != null && keyboard.spaceKey.isPressed && Time.time - lastFire > fireCooldown)
		{
			Fire();
			lastFire = Time.time;
		}
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.GetComponent<Enemy>() != null)
		{
			gameManager?.OnPlayerHit();
			Destroy(other.gameObject);
		}
	}

	private void Fire()
	{
		var bulletObj = new GameObject("Bullet");
		bulletObj.transform.position = transform.position + new Vector3(0f, 0.6f, 0f);
		var b = bulletObj.AddComponent<Bullet>();
		b.SetDirection(Vector2.up);
	}
}



