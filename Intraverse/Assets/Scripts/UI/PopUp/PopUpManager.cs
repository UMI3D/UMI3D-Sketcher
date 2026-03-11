using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.UI
{
    /// <summary>
    /// This class manages pop ups and give them an access to date (VisualTreeAsset for instance).
    /// </summary>
    public class PopUpManager : inetum.unityUtils.SingleBehaviour<PopUpManager>
    {

        #region Fields

        private readonly List<AbstractPopUp> currentPopUps = new(); // the last element is the last pop up displayed

        public List<PopUpResource> resources = new();

        #endregion

        #region Methods

        #region Management

        /// <summary>
        /// Returns true if at least one pop up is open.
        /// </summary>
        public bool IsPopUpOpen => this.currentPopUps.Count > 0;

        /// <summary>
        /// If a pop up is open, validates and closes it.
        /// </summary>
        public void ValidateCurrentPopUp()
        {
            if (this.currentPopUps.Count > 0)
                this.currentPopUps.Last().ValidatePopUp();
        }

        /// <summary>
        /// Closes the current pop and a a menu if opens
        /// </summary>
        public void CloseCurrentPopUp()
        {
            if (this.currentPopUps.Count > 0)
                this.currentPopUps.Last().ClosePopUp();

            if (UIManager.Instance.IsMenuOpen)
            {
                UIManager.Instance.CloseFileMenu();

                if (ContextualMenu.Instance.isMenuOpened)
                    ContextualMenu.Instance.CloseMenu();
            }

            if (UIManager.Instance.IsAccountFactoryMenuOpened)
                UIManager.Instance.CloseAccountFactoryMenu();
        }

        /// <summary>
        /// Signals to this manager that a pop up is open.
        /// </summary>
        /// <param name="popUp"></param>
        public void AddPopUp(AbstractPopUp popUp)
        {
            if (!this.currentPopUps.Contains(popUp))
                this.currentPopUps.Add(popUp);
        }

        /// <summary>
        /// Signals to this manager that a pop up has been closed.
        /// </summary>
        /// <param name="popUp"></param>
        public void RemovePopUp(AbstractPopUp popUp)
        {
            if (this.currentPopUps.Contains(popUp))
                this.currentPopUps.Remove(popUp);
        }

        /// <summary>
        /// Closes all popups open.
        /// </summary>
        public void CloseAllPopUps()
        {
            foreach (AbstractPopUp popUp in this.currentPopUps.ToList())
                popUp.ClosePopUp();

            this.currentPopUps.Clear();
        }

        /// <summary>
        /// When a pop up is brought to front, brings it on to to <see cref="currentPopUps"/>.
        /// </summary>
        public void BringPopUpActionToFront(AbstractPopUp popUp)
        {
            if (this.currentPopUps.Contains(popUp))
            {
                this.currentPopUps.Remove(popUp);
                this.currentPopUps.Add(popUp);
            }
        }

        #endregion

        #region Resource management

        /// <summary>
        /// Return a PopUpResouce associated to an AbractPopUp.
        /// </summary>
        /// <param name="popUpType"></param>
        /// <returns></returns>
        public PopUpResource GetResource(System.Type popUpType)
        {
            string type = popUpType.ToString().Split('.').Last();

            return this.resources.Find(r => r.popUpType == type);
        }

        #endregion

        #endregion
    }

    /// <summary>
    /// Classe to store pop up resources.
    /// </summary>
    [System.Serializable]
    public class PopUpResource
    {
        /// <summary>
        /// Type of the pop up without namespaces.
        /// </summary>
        public string popUpType;

        /// <summary>
        /// List of UXML templates.
        /// </summary>
        public List<VisualTreeAssetResource> visualTeeAssetResources;

        /// <summary>
        /// List of icons.
        /// </summary>
        public List<SpriteResource> spriteResources;

        public VisualTreeAsset GetVisualTreeAsset(string resourceName)
        {
            VisualTreeAssetResource resource = this.visualTeeAssetResources.Find(r => r.name.Trim() == resourceName.Trim());

            if (resource != null)
                return resource.asset;

            Debug.LogError(resourceName + " : no VisualTreeAsset resource found.");

            return null;
        }

        public Sprite GetSprite(string resourceName)
        {
            SpriteResource resource = this.spriteResources.Find(r => r.name == resourceName);

            if (resource != null)
                return resource.asset;

            Debug.LogError(resourceName + " : no Sprite resource found.");

            return null;
        }
    }

    [System.Serializable]
    public class VisualTreeAssetResource
    {
        public string name;
        public VisualTreeAsset asset;
    }

    [System.Serializable]
    public class SpriteResource
    {
        public string name;
        public Sprite asset;
    }
}