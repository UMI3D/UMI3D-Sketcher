using System;
using System.Linq;

namespace Intraverse.GraphEditor.Common.Serializer
{
    /// <summary>
    /// Serializer for DropdownType.
    /// </summary>
    public class DropdownTypeSerializerModule : GraphObjectSerializerModule
    {
        public override bool CanHandle(Type type) => type == typeof(DropdownType);

        public override object Deserialize(Type type, string serializedData)
        {
            string[] datas = serializedData.Split(';');
            //serializedData should look like '<index>;<choice 0>;<choice 1>;<choice 2>...'
            DropdownType dropdownType = new();

            if (int.TryParse(datas[0], out int current))
                dropdownType.Index = current;

            if (datas.Length < 2)
                return dropdownType;

            foreach (string data in datas.Skip(1))
                dropdownType.Choices.Add(data);

            return dropdownType;
        }

        public override string Serialize(object obj)
        {
            if (obj is not DropdownType dd)
                return null;
            //result should look like '<index>;<choice 0>;<choice 1>;<choice 2>...'
            return $"{dd.Index}{dd.Choices.Aggregate("", (a, b) => $"{a};{b}")}";
        }
    }
}