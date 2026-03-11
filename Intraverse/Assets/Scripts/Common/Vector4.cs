namespace Intraverse.Common.Common
{
    public struct Vector4
    {
        public static readonly Vector4 zero = new();
        public float x; public float y; public float z; public float w;
        public Vector4(float x, float y, float z, float w)
        {

            this.x = x;
            this.y = y;
            this.z = z;
            this.w = w;
        }

        public static bool operator ==(Vector4 v, Vector4 vv)
        {
            return v.x == vv.x && v.y == vv.y && v.z == vv.z;
        }

        public static bool operator !=(Vector4 v, Vector4 vv)
        {
            return !(v == vv);
        }

        public static float Distance(Vector4 v1, Vector4 vv)
        {
            return 0;
        }

        public static implicit operator Vector4(Vector2 v) => new Vector2();
        public static implicit operator Vector4(Vector3 v) => new Vector3();
    }
}
