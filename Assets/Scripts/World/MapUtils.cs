using System.Collections.Generic;
using UnityEngine;

// MapUtils نگهدارندهٔ گرید فعلی است تا بقیهٔ کلاس‌ها بدون نیاز به پارامتر گرید کار کنند.
public static class MapUtils
{
    private static Tile[,] currentGrid = null;

    // باید توسط MapGenerator ست شود:
    public static void SetGrid(Tile[,] grid)
    {
        currentGrid = grid;
    }

    public static Tile GetTile(int x, int y)
    {
        if (currentGrid == null) return null;
        if (x < 0 || y < 0 || x >= currentGrid.GetLength(0) || y >= currentGrid.GetLength(1)) return null;
        return currentGrid[x, y];
    }

    public static Tile GetTile(Tile t)
    {
        if (t == null) return null;
        return GetTile(t.x, t.y);
    }

    public static List<Tile> GetNeighbors(Tile t)
    {
        var list = new List<Tile>();
        if (currentGrid == null || t == null) return list;
        int x = t.x;
        int y = t.y;
        int[,] dirs = new int[,] { {1,0},{-1,0},{0,1},{0,-1} };
        for (int i = 0; i < 4; i++)
        {
            var nb = GetTile(x + dirs[i,0], y + dirs[i,1]);
            if (nb != null) list.Add(nb);
        }
        return list;
    }

    // Optional: helper to find tiles by owner
    public static List<Tile> GetAllTilesOfCountry(Country country)
    {
        var res = new List<Tile>();
        if (currentGrid == null || country == null) return res;
        for (int x = 0; x < currentGrid.GetLength(0); x++)
            for (int y = 0; y < currentGrid.GetLength(1); y++)
            {
                var t = currentGrid[x, y];
                if (t != null && t.owner == country) res.Add(t);
            }
        return res;
    }
}


