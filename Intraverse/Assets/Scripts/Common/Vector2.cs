namespace Intraverse.Common.Common
{
    public struct Vector2
    {
        public static readonly Vector2 zero = new();
        public static readonly Vector2 one = new(1, 1);
        public static readonly Vector2 right = new(1, 0);
        public float x; public float y;
        public Vector2(float x, float y)
        {

            this.x = x;
            this.y = y;
        }

        public static bool operator ==(Vector2 v, Vector2 v2)
        {
            return v.x == v2.x && v.y == v2.y;
        }

        public static bool operator !=(Vector2 v, Vector2 v2)
        {
            return !(v == v2);
        }

        public static Vector2 operator +(Vector2 a, Vector2 b) =>
            new
            (
                a.x + b.x,
                a.y + b.y
            );

        public static Vector2 operator /(Vector2 a, float b) =>
            new
            (
                a.x / b,
                a.y / b
            );

        public static Vector2 operator -(Vector2 a, Vector2 b) =>
            new
            (
                a.x - b.x,
                a.y - b.y
            );

        public static float Distance(Vector2 v1, Vector2 v2)
        {
            return 0;
        }

        public static Vector2 Scale(Vector2 vector2, float scale) => new();

        public static implicit operator Vector2(Vector3 v) => new Vector3();
        public static implicit operator Vector2(Vector4 v) => new Vector4();

    }
}
