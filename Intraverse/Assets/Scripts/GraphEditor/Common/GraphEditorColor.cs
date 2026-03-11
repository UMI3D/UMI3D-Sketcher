using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using System.Linq;
#if UNITY_REFERENCES
using UnityEngine;
#else
using Intraverse.Common.Common;
#endif

namespace Intraverse.GraphEditor.Common
{
    public static class GraphEditorColor
    {
        public static Color NewColor(int r, int g, int b, int a = 255)
        {
            return new Color(r / 255f, g / 255f, b / 255f, a / 255f);
        }
        public static readonly (Color bckColor, Color hoverColor) defaultColor
            = new(NewColor(149, 165, 166), NewColor(127, 140, 141));

        public static readonly (Color bckColor, Color hoverColor) vectorColor
            = new(NewColor(155, 89, 182), NewColor(142, 68, 173));

        public static readonly (Color bckColor, Color hoverColor) stringColor
            = new(NewColor(230, 126, 34), NewColor(211, 84, 0));

        public static readonly (Color bckColor, Color hoverColor) numberColor
            = new(NewColor(46, 204, 113), NewColor(39, 174, 96));

        public static readonly (Color bckColor, Color hoverColor) booleanColor
            = new(NewColor(52, 152, 219), NewColor(41, 128, 185));

        public static readonly (Color bckColor, Color hoverColor) variableColor
            = new(NewColor(231, 76, 60), NewColor(192, 57, 43));

        public static readonly (Color bckColor, Color hoverColor) enumColor
            = new(NewColor(241, 196, 15), NewColor(243, 156, 18));

        public static readonly (Color bckColor, Color hoverColor) eventColor
            = new(NewColor(183, 21, 64), NewColor(235, 47, 6));

        public static readonly (Color bckColor, Color hoverColor) userColor
            = new(NewColor(30, 55, 153), NewColor(12, 36, 97));

        public static readonly (Color bckColor, Color hoverColor) objectColor
            = new(NewColor(250, 211, 144), NewColor(246, 185, 59));

        public static readonly (Color bckColor, Color hoverColor) resourceInformationColor
            = new(NewColor(237, 76, 103), NewColor(181, 52, 113));

        public static readonly (Color bckColor, Color hoverColor) interactionColor
            = new(NewColor(60, 99, 130), NewColor(10, 61, 98));

        public static readonly (Color bckColor, Color hoverColor) poseAnimationColor
            = new(NewColor(237, 76, 143), NewColor(181, 52, 153));

        public static readonly (Color bckColor, Color hoverColor) graphColor
            = new(NewColor(195, 154, 84), NewColor(236, 188, 106));

        public static readonly (Color bckColor, Color hoverColor) errorColor
            = new(NewColor(234, 32, 39), NewColor(238, 90, 36));

        public static readonly (Color bckColor, Color hoverColor) aiNodeColor
            = (new(0, 115f / 255f, 216f / 255f), new(0, 68f / 255f, 128f / 255f));

        /// <summary>
        /// Contains C# type and their associated uss class names.
        /// </summary>
        private static readonly Dictionary<Type, (Color bckColor, Color hoverColor)> colorByTypes = new()
        {
            { typeof(short) , numberColor },
            { typeof(int) , numberColor },
            { typeof(float) , numberColor },
            { typeof(long) , numberColor },
            { typeof(ushort) , numberColor },
            { typeof(uint) , numberColor },
            { typeof(ulong) , numberColor },

            { typeof(string) , stringColor },

            { typeof(bool) , booleanColor },

            { typeof(Vector2) , vectorColor },
            { typeof(Vector3) , vectorColor },
            { typeof(Vector4) , vectorColor },
            { typeof(Quaternion) , vectorColor },
            { typeof(Graph) , graphColor },

            { typeof(EventModule.Common.IntraverseEvent) , enumColor },
        };

        public static IReadOnlyDictionary<Type, (Color bckColor, Color hoverColor)> ColorByTypes => colorByTypes;

        /// <summary>
        /// Returns ussClassName associated to a C# type.
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static (Color bckColor, Color hoverColor) GetColorForType(Type type)
        {
            if (type is null)
                return defaultColor;

            if (type.IsEnum)
                return enumColor;

            if (colorByTypes.ContainsKey(type))
                return colorByTypes[type];

            if (type.IsGenericType)
            {
                Type genericType = type.GetGenericArguments().FirstOrDefault();

                if (genericType is not null)
                    return GetColorForType(genericType);
            }

            (Color bckColor, Color hoverColor) res = defaultColor;

            foreach ((Type t, (Color, Color) style) in colorByTypes)
            {
                if (type.IsSubclassOf(t) || t.IsAssignableFrom(type))
                    return style;
            }

            return res;
        }

        /// <summary>
        /// Add a style for a C# type.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="ussClassName"></param>
        public static void AddColorForType(Type type, (Color bckColor, Color hoverColor) color)
        {
            if (type == null)
            {
                throw new ArgumentException($"{nameof(GraphEditorColor)}.{nameof(AddColorForType)} null argument", nameof(type));
            }

            colorByTypes[type] = color;
        }

        public static void Clear() => colorByTypes.Clear();
    }
}

