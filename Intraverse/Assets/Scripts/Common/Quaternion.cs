namespace Intraverse.Common.Common
{
    public struct Quaternion
    {
        public static readonly Quaternion zero = new();
        public float x; public float y; public float z; public float w;
        public Quaternion(float x, float y, float z, float w)
        {

            this.x = x;
            this.y = y;
            this.z = z;
            this.w = w;
            this.eulerAngles = Vector3.zero;
        }

        public static bool operator ==(Quaternion v, Quaternion vv)
        {
            return v.x == vv.x && v.y == vv.y && v.z == vv.z;
        }

        public static bool operator !=(Quaternion v, Quaternion vv)
        {
            return !(v == vv);
        }

        public static float Distance(Quaternion v1, Quaternion vv)
        {
            return 0;
        }

        public Vector3 eulerAngles;

        public static Quaternion Euler(Vector3 v)
        {
            return new Quaternion();
        }

        public static Quaternion Euler(Vector2 v)
        {
            return new Quaternion();
        }

        public static readonly Quaternion identity = new();

    }
}
