using System.Collections.Generic;
using System.Linq;

namespace Intraverse.Common
{
    public class EntityCollection<E> : EntityCollection<ulong, E>
    {
        public const ulong STARTING_ID = 1;

        protected ulong idBuffer = STARTING_ID;

        public EntityCollection() : base()
        { }

        /// <summary>
        /// Generate a new key for a given <paramref name="entity"/>.
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override ulong GenerateUniqueKey()
        {
            while (this.entities.ContainsKey(this.idBuffer))
                this.idBuffer++;

            return this.idBuffer;
        }

        /// <summary>
        /// Generates a new unique id and make sur it will be reserved.
        /// </summary>
        /// <returns></returns>
        public ulong AllocateId()
        {
            ulong id = GenerateUniqueKey();
            this.idBuffer++;
            return id;
        }

        /// <summary>
        /// Clears all entries and reset id generation buffer.
        /// </summary>
        public virtual void Clear()
        {
            foreach (ulong id in this.entities.Keys.ToArray())
                Unregister(id);

            this.idBuffer = STARTING_ID;
        }
    }

    public abstract class EntityCollection<K, E>
    {
        /// <summary>
        /// Set of entity.
        /// </summary>
        protected Dictionary<K, E> entities;

        public EntityCollection()
        {
            this.entities = new();
        }

        #region Methods

        /// <summary>
        /// Register a new entity.
        /// </summary>
        /// <param name="entity"></param>
        public virtual K Register(E entity)
        {
            K key = GenerateUniqueKey();

            return Register(key, entity);
        }

        /// <summary>
        /// Register a new entity.
        /// </summary>
        /// <param name="key"></param>
        /// <param name="entity"></param>
        public virtual K Register(K key, E entity)
        {
            if (this.entities.ContainsKey(key))
            {
                throw new ImpossibleToRegisterEntityException(key);
            }
            else
            {
                this.entities.Add(key, entity);
                return key;
            }
        }

        /// <summary>
        /// Unregister a registered entity.
        /// </summary>
        /// <param name="key"></param>
        public virtual void Unregister(K key)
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
        public abstract K GenerateUniqueKey();

        /// <summary>
        /// Return all entities
        /// </summary>
        /// <returns></returns>
        public IEnumerable<E> GetEntities() => this.entities.Values;

        /// <summary>
        /// Return all entities
        /// </summary>
        /// <returns></returns>
        public IEnumerable<Ty> GetEntities<Ty>() where Ty : E => this.entities.Values.Where(e => e is Ty).Cast<Ty>();
        #endregion
    }

    public class ImpossibleToRegisterEntityException : System.Exception
    {
        private readonly object id;

        public ImpossibleToRegisterEntityException(object id) : base()
        {
            this.id = id;
        }

        public override string Message => "EntityCollection : Impossible to register entity, there is already an entity with id " + this.id?.ToString();
    }
}