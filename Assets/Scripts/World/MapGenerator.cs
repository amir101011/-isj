using UnityEngine;
using System.Collections.Generic;

// این MapGenerator پیشرفته‌تر است؛ بعد از ساخته شدن گرید، آن را به MapUtils می‌سپارد.
public class MiddleEastMapGenerator : MonoBehaviour
{
    public int width = 40;
    public int height = 25;
    public GameObject tilePrefab;
    public Tile[,] grid;

    // در Inspector این Country ها را ست کنید (11 کشور اولیه)
    public Country iran, turkey, iraq, saudi, israel, egypt, syria, uae, qatar, pakistan, afghanistan;

    void Start()
    {
        if (tilePrefab == null) {
            Debug.LogError("MiddleEastMapGenerator: tilePrefab is null!");
            return;
        }
        Generate();
        ApplyBasicRegionLayout();
        MapUtils.SetGrid(grid); // خیلی مهم — MapUtils الان گرید را می‌شناسد
    }

    void Generate()
    {
        grid = new Tile[width, height];
        float spacing = 1.0f; // میتوانی تغییر دهی (برای فاصله بین کاشی‌ها)
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                var o = Instantiate(tilePrefab, new Vector3(x * spacing, 0, y * spacing), Quaternion.identity, transform);
                o.name = $"Tile_{x}_{y}";
                var t = o.GetComponent<Tile>();
                if (t == null) t = o.AddComponent<Tile>();
                t.x = x;
                t.y = y;
                grid[x, y] = t;
            }
        }
    }

    void ApplyBasicRegionLayout()
    {
        // یک چیدمان خیلی ساده و تقریبی برای 11 کشور؛ تو میتونی این محدوده‌ها رو دقیق‌تر کنی
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                var t = grid[x, y];
                if (x < 12) t.SetOwner(iran);
                else if (x < 16) t.SetOwner(iraq);
                else if (x < 18 && y > 10) t.SetOwner(turkey);
                else if (x < 22 && y < 10) t.SetOwner(saudi);
                else if (x < 20 && y > 14) t.SetOwner(syria);
                else if (x < 24 && y > 18) t.SetOwner(israel);
                else if (x < 28 && y < 6) t.SetOwner(uae);
                else if (x < 29 && y < 12) t.SetOwner(qatar);
                else if (x < 35 && y > 8) t.SetOwner(pakistan);
                else t.SetOwner(afghanistan);

                // رنگِ بصری اختیاری — اگر Country فیلد color دارد می‌توان رنگ ست کرد
                var rend = t.GetComponent<Renderer>();
                if (rend != null && t.owner != null)
                {
                    // اگر Country کلاس یک public Color color داشته باشد، این خط را فعال کن:
                    // rend.material.color = t.owner.color;
                }
            }
        }
    }

    // کمک‌کننده برای دسترسی از بیرون
    public Tile[,] GetGrid() { return grid; }
}
