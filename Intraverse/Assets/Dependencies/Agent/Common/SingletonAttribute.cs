using System;

namespace com.inetum.agent
{
    /// <summary>
    /// Specifies that the attributed class should follow the Singleton design pattern.
    /// </summary>
    /// <remarks>This attribute is used to indicate that a class is intended to be instantiated only once  and
    /// provides a single shared instance throughout the application. It is typically used  for classes that manage
    /// shared resources or provide global services.</remarks>
    [AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
    public sealed class SingletonAttribute : Attribute
    {
        public SingletonAttribute() { }
    }
}