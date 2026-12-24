using UnityEngine;

namespace Zigurous.Architecture
{
    /// <summary>
    /// Lazy loads a Unity resource from a given path.
    /// </summary>
    /// <typeparam name="T">The type of object to load.</typeparam>
    public class LazyLoadResource<T> where T : Object
    {
        /// <summary>
        /// The path to the target resource.
        /// </summary>
        public readonly string path;

        private T m_Resource;

        /// <summary>
        /// The loaded resource (Read only).
        /// </summary>
        public T Resource
        {
            get
            {
                if (m_Resource == null) {
                    m_Resource = Resources.Load<T>(path);
                }
                return m_Resource;
            }
        }

        /// <summary>
        /// Whether the resource is currently loaded.
        /// </summary>
        public bool IsLoaded => m_Resource != null;

        private LazyLoadResource() {}

        /// <summary>
        /// Creates a new lazy resource for the given path.
        /// </summary>
        /// <param name="resourcePath">The path to the target resource.</param>
        public LazyLoadResource(string resourcePath)
        {
            path = resourcePath;
        }

        /// <summary>
        /// Loads the resource immediately, if not already loaded.
        /// </summary>
        public void Load()
        {
            if (!IsLoaded) {
                m_Resource = Resources.Load<T>(path);
            }
        }

        /// <summary>
        /// Implicitly converts the property to the resource type.
        /// </summary>
        /// <param name="property">The property containing the resource.</param>
        /// <returns>The resource as its provided type.</returns>
        public static implicit operator T(LazyLoadResource<T> property) => property?.Resource;

    }

}
