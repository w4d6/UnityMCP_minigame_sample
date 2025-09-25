using UnityEngine;

public enum SpriteType
{
	Player,
	Enemy,
	Bullet
}

public static class SpriteLoader
{
	public static Sprite GetSprite(SpriteType type)
	{
		// dummy_images_colored から A〜T を割当。最低限必要な3種のみ使用
		string name = type switch
		{
			SpriteType.Player => "A",
			SpriteType.Enemy => "B",
			SpriteType.Bullet => "C",
			_ => "A"
		};
		var tex = Resources.Load<Texture2D>("Sprites/" + name);
		if (tex == null)
		{
			// フォールバック: 単色テクスチャ生成
			tex = new Texture2D(16, 16);
			var cols = tex.GetPixels();
			for (int i = 0; i < cols.Length; i++) cols[i] = Color.white;
			tex.SetPixels(cols);
			tex.Apply();
		}
		return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 32f);
	}
}



