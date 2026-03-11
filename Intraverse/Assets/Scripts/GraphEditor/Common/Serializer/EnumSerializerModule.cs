using System;

namespace Intraverse.GraphEditor.Common.Serializer
{
    public class EnumSerializerModule : GraphObjectSerializerModule
    {
        public override bool CanHandle(Type type) => type is not null && type.IsEnum;

        public override object Deserialize(Type type, string serializedData)
        {
            if (string.IsNullOrWhiteSpace(serializedData))
            {
                Array values = Enum.GetValues(type);
                if (values.Length == 0)
                    return null;
                else
                    return values.GetValue(0);
            }

            return Enum.Parse(type, serializedData);
        }

        public override string Serialize(object obj)
        {
            return Convert.ToInt32(obj).ToString();
        }
    }
}