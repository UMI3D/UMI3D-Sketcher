using System;
using System.Threading.Tasks;

namespace Dreamtime.Security
{
    internal static class TokenManager
    {
        private static void ClearFile(string fileName)
        {

        }

        public static Task<Token> GetToken(string url)
        {
            return Task.FromResult(new Token());
        }


        public class Token
        {
            public readonly string url;
            public readonly string login;
            public readonly string licenseFile;
            public readonly string token;
            public readonly DateTime expirationDate;
            public readonly string licenseTest;
            public bool isValid { get; private set; } = true;

            public Token(string url, string token, string login, string licenseFile, DateTime expirationDate, string licenseTest)
            {
                this.url = url;
                this.token = token;
                this.login = login;
                this.licenseFile = licenseFile;
                this.expirationDate = expirationDate;
                this.licenseTest = licenseTest;
            }

            public Token(string url, string token, string login, DateTime expirationDate)
            {
                this.url = url;
                this.token = token;
                this.login = login;
                licenseFile = "";
                this.expirationDate = expirationDate;
            }

            public Token()
            {
                url = null;
                token = null;
                expirationDate = DateTime.UtcNow;
            }

            public override string ToString()
            {
                return token;
            }

            public void SetUnvalid() { isValid = false; }
        }

        public static void ClearToken()
        {

        }

        public static string GetIdentifier()
        {
            return "";
        }
    }

    public abstract class LicenseReason
    {
        public abstract string Message();
    }

    public enum LicenseType
    {
        Default = 0,
        Demo = 1
    }

    public class ValidLicense : LicenseReason
    {
        public readonly DateTime expiration;
        public readonly LicenseType type;

        internal ValidLicense(DateTime expiration, LicenseType type)
        {
            this.expiration = expiration;
            this.type = type;
        }

        public override string Message()
        {
            return $"this {(type != LicenseType.Default ? type.ToString() : "")} License is valid for this device until {expiration.ToString("yyyy/MM/dd")}";
        }
    }
}