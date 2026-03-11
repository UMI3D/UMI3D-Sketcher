using System;
using System.Collections.Generic;
using System.Linq;

namespace com.inetum.agent
{
    /// <summary>
    /// Class that provides a service provider for managing and instantiating services.
    /// </summary>
    /// Register your singletons here.
    /// Servcies could be registered directly with instanceds, or as types.
    /// It is required to build the services using the <see cref="BuildServices"/> method after registering expected types.
    [Singleton]
    public class ServicesProvider : IServiceProvider, IDisposable
    {
        public static ServicesProvider Instance
        {
            get
            {
                _instance ??= new ServicesProvider();
                return _instance;
            }
        }

        private static ServicesProvider _instance;

        private readonly Dictionary<Type, Type> _servicesToBuild = new();

        private readonly Dictionary<Type, Type> _servicesMapping = new();

        private readonly Dictionary<Type, (Type implType, object instance)> _services = new();

        private readonly Dictionary<Type, object> _servicesInstances = new();

        /// <summary>
        /// Registers a service instance.
        /// </summary>
        public void RegisterService<ServiceType, ImplType>() where ImplType : ServiceType
        {
            var type = typeof(ServiceType);
            if (_servicesToBuild.ContainsKey(type))
                throw new InvalidOperationException($"A service of type {type.Name} is already registered for building.");

            _servicesToBuild[type] = typeof(ImplType);
            _servicesMapping[type] = typeof(ImplType);
        }

        /// <summary>
        /// Builds all registered services and resolve dependencies.
        /// </summary>
        public void BuildServices()
        {
            Dictionary<Type, Type[]> dependenciesRegister = new();

            // look for dependencies
            foreach (var (serviceType, implType) in _servicesToBuild)
            {
                // Services with non-empty constructors require dependencies
                var ctorWithDependencies = implType.GetConstructors().FirstOrDefault(c => c.GetParameters().Length > 0);

                if (ctorWithDependencies == null) // No dependencies, we can instantiate directly
                {
                    RegisterInstance(implType, Instantiate(implType));
                    continue;
                }

                dependenciesRegister[implType] = ctorWithDependencies.GetParameters().Select(p => p.ParameterType).ToArray();
            }

            var instanciationOrder = GetInstantiationOrder(dependenciesRegister);

            // instanciate services in the correct order
            foreach (var toBuildType in instanciationOrder)
            {
                if (_services.ContainsKey(toBuildType) || _servicesInstances.ContainsKey(toBuildType))
                    continue; // already instantiated

                object implToBuildInstance;
                if (toBuildType.IsInterface || toBuildType.IsAbstract)
                {
                    if (!_servicesToBuild.TryGetValue(toBuildType, out Type implToBuildType))
                        throw new InvalidOperationException($"The type {toBuildType.Name} has no registered implementation.");
                    implToBuildInstance = Instantiate(implToBuildType);
                }
                else
                {
                    implToBuildInstance = Instantiate(toBuildType);
                }

                RegisterInstance(toBuildType, implToBuildInstance);
            }

            void RegisterInstance(Type implType, object instance)
            {
                _servicesInstances[implType] = instance;

                // consider all services using this implementation type as built
                var servicesToBuild = _servicesToBuild.Where(x => x.Value == implType).Select(x => x.Key);

                foreach (var serviceToBuildType in servicesToBuild)
                {
                    if (_services.ContainsKey(serviceToBuildType))
                        continue; // already instantiated

                    _services[serviceToBuildType] = (implType, instance);
                }
            }

            object Instantiate(Type implToBuildType)
            {
                object instance = null;
                if (dependenciesRegister.TryGetValue(implToBuildType, out Type[] dependencies))
                {
                    // Création d'un tableau d'arguments avec des valeurs par défaut (null), devrait être ok grâce au tri effectué précédemment
                    object[] args = new object[dependencies.Length];
                    for (int i = 0; i < args.Length; i++)
                    {
                        if (_services.TryGetValue(dependencies[i], out var service))
                            args[i] = service.instance;
                        else if (_servicesInstances.TryGetValue(dependencies[i], out var serviceInstance))
                            args[i] = serviceInstance;
                        else
                            throw new InvalidOperationException($"The service of type {dependencies[i].Name} is not registered and is required for the instantiation of {implToBuildType.Name}.");
                    }
                    var ctor = implToBuildType.GetConstructors().FirstOrDefault(x => x.GetParameters().Length == dependencies.Length);
                    instance = ctor.Invoke(args);
                }
                else // No dependencies, we can instantiate directly
                {
                    var instanceProperty = implToBuildType.GetProperty("Instance", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.FlattenHierarchy);
                    if (instanceProperty != null)
                    {
                        instance = instanceProperty.GetValue(null);
                    }
                    else
                    {
                        var ctor = implToBuildType.GetConstructors().FirstOrDefault(c => c.GetParameters().Length == 0);

                        if (ctor != null)
                            instance = ctor.Invoke(null);
                        else
                            throw new InvalidOperationException($"The type {implToBuildType.Name} is not a instantiable singleton and has no dependencies, it should not be registered as a service.");
                    }
                }
                return instance;
            }
        }

        /// <summary>
        /// Topological sort to determine the order of instantiation based on dependencies.
        /// </summary>
        /// <param name="dependencies"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        private List<Type> GetInstantiationOrder(Dictionary<Type, Type[]> dependencies)
        {
            var result = new List<Type>();
            var visited = new HashSet<Type>();
            var visiting = new HashSet<Type>();

            void Visit(Type type) // topological sort
            {
                if (visited.Contains(type))
                    return;

                if (visiting.Contains(type))
                    throw new InvalidOperationException($"Circular dependency detected at {type.Name}");

                visiting.Add(type);

                if (dependencies.TryGetValue(type, out var deps))
                {
                    foreach (var dep in deps)
                    {
                        if (_servicesMapping.TryGetValue(dep, out Type implDep)) // if type is a service, get its implementation type
                            Visit(implDep);
                        else
                            Visit(dep);
                    }
                }

                visiting.Remove(type);
                visited.Add(type);
                result.Add(type);
            }

            foreach (var type in dependencies.Keys)
                Visit(type);

            return result;
        }

        /// <summary>
        /// Registers a service instance.
        /// </summary>
        public void RegisterServiceInstance<ServiceType, ImplType>(ImplType instance) where ImplType : ServiceType
        {
            var serviceType = typeof(ServiceType);
            if (_services.ContainsKey(serviceType))
                throw new InvalidOperationException($"A service of type {serviceType.Name} is already registered.");

            _services.Add(serviceType, (typeof(ImplType), instance));
            _servicesInstances[typeof(ImplType)] = instance;
            _servicesMapping[typeof(ServiceType)] = typeof(ImplType);
        }

        /// <summary>
        /// Registers a service instance.
        /// </summary>
        public void RegisterServiceInstance<ServiceType>(ServiceType instance)
        {
            var serviceType = typeof(ServiceType);
            if (_services.ContainsKey(serviceType))
                throw new InvalidOperationException($"A service of type {serviceType.Name} is already registered.");

            _services.Add(serviceType, (instance.GetType(), instance));
            _servicesInstances[instance.GetType()] = instance;
            _servicesMapping[typeof(ServiceType)] = instance.GetType();
        }

        /// <summary>
        /// Retrieves the unique instance of a service.
        /// </summary>
        public ServiceType GetService<ServiceType>()
        {
            var type = typeof(ServiceType);
            if (_services.TryGetValue(type, out var service))
                return (ServiceType)service.instance;
            else
                throw new InvalidOperationException($"No service of type {type.Name} is registered.");
        }

        public object GetService(Type serviceType)
        {
            if (_services.TryGetValue(serviceType, out var service))
                return service.instance;
            else
                throw new InvalidOperationException($"No service of type {serviceType.Name} is registered.");
        }

        public bool IsServiceRegistered<ServiceType>()
        {
            var type = typeof(ServiceType);
            return _services.ContainsKey(type) || _servicesToBuild.ContainsKey(type);
        }

        public bool IsServiceBuilt<ServiceType>()
        {
            var type = typeof(ServiceType);
            return _services.ContainsKey(type);
        }

        /// <summary>
        /// Disposes all disposable services and and clear all provider data. Next call to <see cref="ServicesProvider.Instance"/> will provide a new provider.
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        public void Dispose()
        {
            foreach ((Type _, object instance) in _services.Values)
            {
                if (instance is IDisposable disposable)
                {
                    disposable.Dispose();
                }
            }

            _services.Clear();
            _servicesInstances.Clear();
            _servicesToBuild.Clear();
            _servicesMapping.Clear();
            _instance = null;
        }
    }
}