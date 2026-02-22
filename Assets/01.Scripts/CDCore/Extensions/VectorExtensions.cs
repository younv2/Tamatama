using UnityEngine;


public static class VectorExtensions
{
    public static Vector2 ToVector2(this Vector3 vector3)
    {
        return new Vector2(vector3.x, vector3.y);
    }
    public static Vector3 ToVector3(this Vector2 vector2)
    {
        return new Vector3(vector2.x, vector2.y, 0);
    }
    public static Vector2Int ToVector2Int(this Vector3Int vector3)
    {
        return new Vector2Int(vector3.x, vector3.y);
    }
    public static Vector3Int ToVector3Int(this Vector2Int vector2)
    {
        return new Vector3Int(vector2.x, vector2.y, 0);
    }
    public static Vector2 CloneNewX(this Vector2 vector2, float x)
    {
        return new Vector2(x, vector2.y);
    }
    public static Vector3 CloneNewY(this Vector2 vector2, float y)
    {
        return new Vector2(vector2.y, y);
    }

    public static void SetX(this Vector2 vector2, float x)
    {
        vector2.x = x;
    }
    public static void SetY(this Vector2 vector2, float y)
    {
        vector2.y = y;
    }

}
