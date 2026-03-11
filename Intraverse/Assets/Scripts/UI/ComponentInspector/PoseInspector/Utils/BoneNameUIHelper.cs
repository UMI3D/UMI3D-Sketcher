/*
Copyright 2019 - 2024 Inetum

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

using System.Collections.Generic;
using System.Linq;
using System.Text;
using umi3d.common.userCapture.description;

namespace DigitalTwinMaker.ComponentInspector
{
    public static class BoneNameUIHelper
    {
        public static Dictionary<string, string> BoneNamesToReadableBoneNames
        {
            get
            {
                if (boneNamesToReadableBoneNames == null)
                    boneNamesToReadableBoneNames = Bones.ToDictionary(x => x.name, y => y.readableName);
                return boneNamesToReadableBoneNames;
            }
        }

        public static string GetReadableBoneName(string boneName) => BoneNamesToReadableBoneNames[boneName];

        public static string GetRealBoneName(string boneName) => ReadableBoneNamesToBoneNames[boneName];

        public static string GetCoupleName(string boneName) => Bones.Find(x => x.name == boneName).coupleName;

        private static Dictionary<string, string> boneNamesToReadableBoneNames;

        public static Dictionary<string, string> ReadableBoneNamesToBoneNames
        {
            get
            {
                if (readableBoneNamesToBoneNames == null)
                    readableBoneNamesToBoneNames = BoneNamesToReadableBoneNames.ToDictionary(x => x.Value, y => y.Key);
                return readableBoneNamesToBoneNames;
            }
        }

        private static Dictionary<string, string> readableBoneNamesToBoneNames;

        private static string SeparateWords(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }

            StringBuilder output = new StringBuilder();
            for (int i = 0; i < input.Length; i++)
            {
                if (char.IsUpper(input[i]) && i > 0 && !char.IsUpper(input[i - 1]))
                {
                    output.Append(' ');
                }
                output.Append(input[i]);
            }

            return output.ToString();
        }

        public struct UIBone
        {
            public uint boneType;
            public string name;
            public string readableName;
            public string coupleName;
        }

        public static List<UIBone> Bones
        {
            get
            {
                if (bones.Count == 0)
                {
                    foreach (var (boneType, boneName) in BoneTypeHelper.GetBoneNames())
                    {
                        var bone = new UIBone()
                        {
                            boneType = boneType,
                            name = boneName,
                            readableName = SeparateWords(boneName),
                            coupleName = !BoneTypeHelper.Symmetries.ContainsKey(boneType) ? boneName : SeparateWords(boneName.Replace("Left", "").Replace("Right", ""))
                        };
                        bones.Add(bone);
                    }
                }
                return bones;
            }
        }

        private static List<UIBone> bones = new();
    }
}