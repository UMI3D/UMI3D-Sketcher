namespace Intraverse.Common.Common
{
    [System.Serializable]
    public struct Color
    {
        public float r; public float g; public float b; public float a;

        public static readonly Color white = new(1f, 1f, 1f);
        public static readonly Color black = new(0f, 0f, 0f);
        public Color(float r, float g, float b, float a)
        {
            this.r = r;
            this.g = g;
            this.b = b;
            this.a = a;
        }
        public Color(float r, float g, float b)
        {
            this.r = r;
            this.g = g;
            this.b = b;
            this.a = 1f;
        }

        public static bool operator ==(Color c, Color cc)
        {
            return c.r == cc.r && c.g == cc.g && c.b == cc.b && c.a == cc.a;
        }

        public static bool operator !=(Color c, Color cc)
        {
            return !(c == cc);
        }
    }
}
