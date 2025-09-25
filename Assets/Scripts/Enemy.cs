using UnityEngine;

public class Enemy : MonoBehaviour
{
	[SerializeField] private float moveSpeed = 1f;
	private Vector3 moveDir = Vector3.right;

	private void Start()
	{
		// タグ未定義エラー回避: タグが存在しない場合は設定しない
		try
		{
			gameObject.tag = "Enemy";
		}
		catch
		{
			// 無視: タグ未定義でもゲーム進行に致命的ではない
		}
		var sr = gameObject.AddComponent<SpriteRenderer>();
		sr.sprite = SpriteLoader.GetSprite(SpriteType.Enemy);
		var col = gameObject.AddComponent<BoxCollider2D>();
		col.isTrigger = true;

		// 約10%サイズ
		transform.localScale = new Vector3(0.1f, 0.1f, 1f);
	}

	public void Initialize(Vector3 pos)
	{
		transform.position = pos;
	}

	public void SetDirection(Vector3 dir)
	{
		moveDir = dir.normalized;
	}

	// 隊列（Spawner）が移動を司るため、個別移動は行わない
	private void Update() { }
}



