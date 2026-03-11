using System.Globalization;

namespace DigitalTwinMaker.Inspector
{
    public static class InputValidator
    {
        public static (bool, float) ValidateFloat(string input)
        {
            if (string.IsNullOrEmpty(input))
                return (false, -1);

            if (float.TryParse(input.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture.NumberFormat, out float f))
                return (true, f);
            else
                return (false, -1);
        }

        public static (bool, int) ValidateInt(string input)
        {
            if (string.IsNullOrEmpty(input))
                return (false, -1);

            if (int.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture.NumberFormat, out int i))
                return (true, i);
            else
                return (false, -1);
        }
    }
}