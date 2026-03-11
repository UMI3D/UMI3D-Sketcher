using System.Collections.Generic;

namespace Intraverse.Common
{
    public abstract class AbstractEntityCollection<K, E>
    {
        /// <summary>
        /// Set of entity.
        /// </summary>
        protected Dictionary<K, E> entities;

        public AbstractEntityCollection()
        {
            this.entities = new();
        }

        #region Methods

        /// <summary>
        /// Register a new entity.
        /// </summary>
        /// <param name="entity"></param>
        public void Register(E entity)
        {
            K key = GenerateUniqueKey(entity);

            Register(key, entity);
        }

        /// <summary>
        /// Register a new entity.
        /// </summary>
        /// <param name="key"></param>
        /// <param name="entity"></param>
        public virtual void Register(K key, E entity)
        {
            if (this.entities.ContainsKey(key))
            {
#if UNITY_REFERENCES
                UnityEngine.Debug.LogError("Impossible to register entity " + entity + " with key " + key);
#endif
            }
            else
            {
                this.entities.Add(key, entity);
            }
        }

        /// <summary>
        /// Unregister a registered entity.
        /// </summary>
        /// <param name="key"></param>
        public void Unregister(K key)
        {
            if (this.entities.ContainsKey(key))
            {
                this.entities.Remove(key);
            }
            else
            {
#if UNITY_REFERENCES
                UnityEngine.Debug.LogError("Impossible to unregister entity with key " + key);
#endif
            }
        }

        /// <summary>
        /// Get an entity with a given key.
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public E GetEntity(K key) => !this.entities.ContainsKey(key) ? default : this.entities[key];

        public T GetEntity<T>(K key) where T : E => GetEntity(key) is T res ? res : default;

        /// <summary>
        /// Generate a new key for a given <paramref name="entity"/>.
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected abstract K GenerateUniqueKey(E entity);

        #endregion
    }
}