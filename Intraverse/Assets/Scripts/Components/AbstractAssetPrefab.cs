using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using Dreamtime.Modding.Import;
using System;
using System.Collections.Generic;
using System.Linq;
using umi3d.edk;
using UnityEngine;

namespace DigitalTwinMaker
{
    public class PrefabLabel : Attribute
    {
        private string label;

        public PrefabLabel(string label)
        {
            this.label = label;
        }

        public virtual string Label
        {
            get => label;
            set => label = value;
        }
    }

    public abstract class AbstractAssetPrefab : MonoBehaviour
    {
        #region Static field

        private static readonly Dictionary<Type, int> instanceCountByType = new Dictionary<Type, int>();

        #endregion

        #region Fields

        public bool PreviewInPrefab = false;

        public List<UMI3DModel> models;

        private AbstractAsset asset;

        private bool componentsGenerated = false;

        public List<ComponentPreLoader> componentsToLoad = new List<ComponentPreLoader>();

        private readonly List<AbstractComponent> componentsAddedByPreloader = new List<AbstractComponent>();

        #endregion

        #region Methods

        private void Awake()
        {
            Type type = GetType();

            if (instanceCountByType.ContainsKey(type))
            {
                instanceCountByType[type]++;
            }
            else
            {
                instanceCountByType.Add(type, 1);
            }
        }

        private void Start()
        {
            GenerateComponents(GetComponent<AbstractAsset>());
        }

        /// <summary>
        /// Returns the number of instances of the same type.
        /// </summary>
        /// <returns></returns>
        public int GetInstanceCount()
        {
            Type type = GetType();

            if (instanceCountByType.ContainsKey(type))
            {
                return instanceCountByType[type];
            }
            else
            {
                Debug.LogError("Interal error");
                return 0;
            }
        }

        public void StopGenerateComponents()
        {
            componentsGenerated = true;
        }

        public bool GenerateComponents(AbstractAsset asset)
        {
            if (!componentsGenerated && asset != null)
            {
                componentsGenerated = true;
                this.asset = asset;
                OnGenerateComponents(asset);

                LoadComponents();

                OnComponentsInitialized(asset);

                return true;
            }

            return false;
        }

        /// <summary>
        /// Creates components from <see cref="componentsToLoad"/>. If they already exists (created by <see cref="OnGenerateComponents"/>),
        /// only sends them information, otherwise, instantiates them before.
        /// </summary>
        private void LoadComponents()
        {
            //1. Sort components to load AbstractAsset which will receive components.
            var componentLoadersByAssets = new Dictionary<AbstractAsset, List<ComponentPreLoader>>();

            foreach (ComponentPreLoader componentLoader in componentsToLoad)
            {
                AbstractAsset a = componentLoader.asset.GetComponent<AbstractAsset>();
                if (a == null)
                {
                    Debug.Log("Impossible to add a component on " + componentLoader.asset.name + " because it is not an AbstractAsset");
                }
                else
                {
                    if (componentLoadersByAssets.ContainsKey(a))
                    {
                        componentLoadersByAssets[a].Add(componentLoader);
                    }
                    else
                    {
                        componentLoadersByAssets[a] = new List<ComponentPreLoader> { componentLoader };
                    }
                }
            }

            //2. Loads components on each asset
            foreach (KeyValuePair<AbstractAsset, List<ComponentPreLoader>> entry in componentLoadersByAssets)
            {
                //2.1 Associate each configuration to its component (if it doesn not exist, we instanciate it)
                var componentToConfig = new List<(AbstractComponent, ComponentPreLoader, bool)>(); //bool variable stores if the component has to be added
                var exsitingComponents = entry.Key.Components.ToList(); //Copy

                foreach (ComponentPreLoader componentLoader in entry.Value)
                {
                    AbstractComponent component = exsitingComponents.Find(c => c.GetType().ToString() == componentLoader.componentType);

                    bool addComponent = false;

                    if (component == null)
                    {
                        component = Activator.CreateInstance(componentLoader.componentAssembly, componentLoader.componentType).Unwrap() as AbstractComponent;
                        addComponent = true;

                        foreach (var connector in ConnectorManager.Instance.GetConnectors())
                        {
                            if (connector is Addon addon)
                            {
                                if (addon.IsComponentFromAddon(component))
                                {
                                    component.Connector = addon;
                                    break;
                                }
                            }
                        }

                        if (entry.Key == asset)
                            componentsAddedByPreloader.Add(component);
                        else if (this is AbstractHierarchicalAssetPrefab hierarchicalPrefab)
                        {
                            if (hierarchicalPrefab.componentsAddedByPreloaderOnPart.ContainsKey(entry.Key.Name))
                                hierarchicalPrefab.componentsAddedByPreloaderOnPart[entry.Key.Name].Add(component);
                            else
                                hierarchicalPrefab.componentsAddedByPreloaderOnPart[entry.Key.Name] = new List<AbstractComponent> { component };
                        }

                    }
                    else
                    {
                        exsitingComponents.Remove(component);
                    }
                    componentToConfig.Add((component, componentLoader, addComponent));
                }

                //2.2 Add components with its configuration
                foreach ((AbstractComponent, ComponentPreLoader, bool) compoToConfig in componentToConfig)
                {
                    try
                    {
                        AbstractComponent component = compoToConfig.Item1;
                        ComponentPreLoader componentLoader = compoToConfig.Item2;
                        var componentInformation = Activator.CreateInstance(componentLoader.componentAssembly, componentLoader.componentInformationType).Unwrap() as AbstractComponentMessage;

                        foreach (ComponentAttribute attribute in componentLoader.attributes)
                        {
                            System.Reflection.FieldInfo field = componentInformation.GetType().GetField(attribute.attributeName);
                            field.SetValue(componentInformation, attribute.GetValue(this));
                        }

                        if (compoToConfig.Item3)
                        {
                            entry.Key.AddComponent(component);
                        }

                        component.ReceiveMessage(componentInformation);
                    }
                    catch (Exception e)
                    {
                        Debug.Log("Impossible to load component. " + e);
                    }
                }
            }
        }

        public virtual bool HasComponent(string componentName)
        {
            return componentsAddedByPreloader.Find(c => c.GetType().ToString() == componentName) != null;
        }

        public virtual AbstractComponent GetAbstractComponent(string componentName)
        {
            return componentsAddedByPreloader.Find(c => c.GetType().ToString() == componentName);
        }

        public abstract void OnGenerateComponents(AbstractAsset asset);

        public virtual List<AbstractComponent> GetComponentAdded()
        {
            return componentsAddedByPreloader;
        }

        /// <summary>
        /// Called when all components from <see cref="OnGenerateComponents(AbstractAsset)"/> and <see cref="LoadComponents"/> are initialized.
        /// </summary>
        /// <param name="asset"></param>
        public virtual void OnComponentsInitialized(AbstractAsset asset)
        {

        }
        #endregion
    }

    public abstract class AbstractHierarchicalAssetPrefab : AbstractAssetPrefab
    {
        public Dictionary<string, List<AbstractComponent>> componentsAddedByPreloaderOnPart = new Dictionary<string, List<AbstractComponent>>();

        public virtual bool HasPartComponent(string partName, string componentName)
        {
            if (componentsAddedByPreloaderOnPart.ContainsKey(partName))
            {
                return componentsAddedByPreloaderOnPart[partName].Find(c => c.GetType().ToString() == componentName) != null;
            }
            else
            {
                return false;
            }
        }

        public virtual AbstractComponent GetAbstractComponentFromPart(string partName, string componentName)
        {
            if (componentsAddedByPreloaderOnPart.ContainsKey(partName))
            {
                return componentsAddedByPreloaderOnPart[partName].Find(c => c.GetType().ToString() == componentName);
            }
            else
            {
                Debug.LogError(partName + " part has no " + componentName);
                return null;
            }
        }

        public virtual List<AbstractComponent> GetAbstractComponentsFromPart(string partName)
        {
            if (componentsAddedByPreloaderOnPart.ContainsKey(partName))
            {
                return componentsAddedByPreloaderOnPart[partName];
            }
            else
            {
                Debug.LogError(partName + " part has no components");
                return null;
            }
        }

        public virtual Dictionary<string, List<AbstractComponent>> GetComponentsAddedByPreloaderOnPart()
        {
            return componentsAddedByPreloaderOnPart;
        }
    }
    public abstract class AbstractHiddenHierarchicalAssetPrefab : AbstractHierarchicalAssetPrefab
    {

    }
    public abstract class AbstractHiddenAssetPrefab : AbstractAssetPrefab
    {

    }
}
