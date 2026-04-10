using UnityEngine;

/// <summary>
/// Bullet Prefab Generator - creates bullet objects
/// </summary>
public static class BulletFactory
{
    public static GameObject CreateBulletPrefab()
    {
        GameObject bullet = new GameObject("Bullet");
        bullet.layer = LayerMask.NameToLayer("Default");

        // Add renderer
        SpriteRenderer renderer = bullet.AddComponent<SpriteRenderer>();
        renderer.sprite = CreateSimpleBulletSprite();
        renderer.color = Color.white;

        // Add physics
        Rigidbody2D rb = bullet.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        // Add collider
        CircleCollider2D collider = bullet.AddComponent<CircleCollider2D>();
        collider.radius = 0.1f;

        return bullet;
    }

    private static Sprite CreateSimpleBulletSprite()
    {
        Texture2D texture = new Texture2D(8, 8);
        Color[] pixels = new Color[64];

        // Simple dot
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = Color.yellow;
        }

        texture.SetPixels(pixels);
        texture.Apply();

        return Sprite.Create(texture, new Rect(0, 0, 8, 8), new Vector2(0.5f, 0.5f), 8f);
    }
}
