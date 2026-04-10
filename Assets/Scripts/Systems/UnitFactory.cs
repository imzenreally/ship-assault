using UnityEngine;

/// <summary>
/// Factory for creating unit prefabs programmatically
/// </summary>
public static class UnitFactory
{
    public static GameObject CreateAssaultUnitPrefab()
    {
        GameObject unit = new GameObject("AssaultUnit");
        unit.layer = LayerMask.NameToLayer("Default");

        // Unit collider
        CircleCollider2D collider = unit.AddComponent<CircleCollider2D>();
        collider.radius = 0.5f;
        collider.isTrigger = false;

        // Unit body (square)
        GameObject body = CreateSprite("Body", Color.red, new Vector2(1f, 1f));
        body.transform.SetParent(unit.transform);

        // Weapon mount point
        Transform weaponMount = new GameObject("WeaponMount").transform;
        weaponMount.SetParent(unit.transform);
        weaponMount.localPosition = new Vector3(0, 0.5f, 0);

        // Components
        Unit unitComponent = unit.AddComponent<Unit>();
        Shooter shooter = unit.AddComponent<Shooter>();
        shooter.weaponMount = weaponMount;

        return unit;
    }

    public static GameObject CreateDefenseUnitPrefab()
    {
        GameObject unit = new GameObject("DefenseUnit");
        unit.layer = LayerMask.NameToLayer("Default");

        // Unit collider
        CircleCollider2D collider = unit.AddComponent<CircleCollider2D>();
        collider.radius = 0.5f;
        collider.isTrigger = false;

        // Unit body (hexagon-ish - circle for simplicity)
        GameObject body = CreateSprite("Body", Color.blue, new Vector2(1f, 1f));
        body.transform.SetParent(unit.transform);

        // Weapon mount point
        Transform weaponMount = new GameObject("WeaponMount").transform;
        weaponMount.SetParent(unit.transform);
        weaponMount.localPosition = new Vector3(0, 0.5f, 0);

        // Components
        Unit unitComponent = unit.AddComponent<Unit>();
        Shooter shooter = unit.AddComponent<Shooter>();
        shooter.weaponMount = weaponMount;

        return unit;
    }

    private static GameObject CreateSprite(string name, Color color, Vector2 size)
    {
        GameObject go = new GameObject(name);
        go.layer = LayerMask.NameToLayer("Default");

        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = CreateSimpleSprite(size.x, size.y, color);
        renderer.sortingOrder = 10;

        return go;
    }

    private static Sprite CreateSimpleSprite(float width, float height, Color color)
    {
        // Create a texture
        Texture2D texture = new Texture2D(64, 64);
        Color[] pixels = new Color[64 * 64];

        for (int y = 0; y < 64; y++)
        {
            for (int x = 0; x < 64; x++)
            {
                // Simple square shape
                float u = (float)x / 64f - 0.5f;
                float v = (float)y / 64f - 0.5f;

                if (Mathf.Abs(u) < width / 2f && Mathf.Abs(v) < height / 2f)
                {
                    pixels[y * 64 + x] = color;
                }
                else
                {
                    pixels[y * 64 + x] = Color.clear;
                }
            }
        }

        texture.SetPixels(pixels);
        texture.Apply();

        return Sprite.Create(texture, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f), 64f);
    }
}
