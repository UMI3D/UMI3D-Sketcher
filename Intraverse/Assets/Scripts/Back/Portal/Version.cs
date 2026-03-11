using Gfi.Utils.Json;

namespace DigitalTwinMaker.Factory
{

    public class Version : JsonEntity
    {
        public int major = 0;
        public int minor = 0;
        public int build = 0;

        public Version(int major = 0, int minor = 0, int build = 0)
        {
            this.major = major;
            this.minor = minor;
            this.build = build;
        }

        public override bool Equals(object obj)
        {
            if (obj != null && obj is Version v)
                return this == v;
            return false;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public override string ToString()
        {
            return this.major + "." + this.minor + "." + this.build;
        }

        #region Operators

        public static bool operator ==(Version a, Version b)
        {
            if (a is null || b is null)
                return (a is null && b is null);

            return (a.major == b.major && a.minor == b.minor && a.build == b.build);
        }

        public static bool operator !=(Version a, Version b)
        {
            return !(a == b);
        }

        public static bool operator <(Version a, Version b)
        {
            if (a is null || b is null)
                return false;

            if (a.major < b.major)
                return true;
            else if (a.major == b.major)
            {
                if (a.minor < b.minor)
                    return true;
                else if (a.minor == b.minor && a.build < b.build)
                    return true;
            }

            return false;
        }

        public static bool operator >(Version a, Version b)
        {
            return !(a < b) && (a != b);
        }

        public static bool operator <=(Version a, Version b)
        {
            return (a < b) || (a == b);
        }

        public static bool operator >=(Version a, Version b)
        {
            return (a > b) || (a == b);
        }

        #endregion
    }
}