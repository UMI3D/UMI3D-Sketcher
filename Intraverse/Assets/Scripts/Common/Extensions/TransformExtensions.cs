#if UNITY_REFERENCES
using UnityEngine;

namespace Intraverse.Common.Extensions
{
    public static class TransformExtensions
    {
        /// <summary>
        /// Transform point but without using object scale.
        /// </summary>
        /// <param name="transform"></param>
        /// <param name="position"></param>
        /// <returns></returns>
        public static Vector3 TransformPointUnscaled(this Transform transform, Vector3 position)
        {
            Matrix4x4 localToWorldMatrix = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one);
            return localToWorldMatrix.MultiplyPoint3x4(position);
        }

        /// <summary>
        /// InverseTransformPointTransform point without using object scale.
        /// </summary>
        /// <param name="transform"></param>
        /// <param name="position"></param>
        /// <returns></returns>
        public static Vector3 InverseTransformPointUnscaled(this Transform transform, Vector3 position)
        {
            Matrix4x4 worldToLocalMatrix = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one).inverse;
            return worldToLocalMatrix.MultiplyPoint3x4(position);
        }
    }
}
#endif