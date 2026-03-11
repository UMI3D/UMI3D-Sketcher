namespace Intraverse.Common.Common
{
    public struct Vector3
    {
        public static readonly Vector3 zero = new();
        public float x; public float y; public float z;
        public Vector3(float x, float y, float z)
        {

            this.x = x;
            this.y = y;
            this.z = z;
        }
        public static bool operator ==(Vector3 v, Vector3 vv)
        {
            return v.x == vv.x && v.y == vv.y && v.z == vv.z;
        }

        public static bool operator !=(Vector3 v, Vector3 vv)
        {
            return !(v == vv);
        }

        public static float Distance(Vector3 v1, Vector3 vv)
        {
            return 0;
        }

        public static implicit operator Vector3(Vector2 v) => new Vector2();
        public static implicit operator Vector3(Vector4 v) => new Vector4();
    }
}
