using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.PopUp
{

    public class DeleteModifierPopUp : AbstractPopUp
    {
        private System.Type componentTypeToDelete; //Used when several object are selected
        private AbstractComponent componentToDelete; //Used when only one object is selected
        public List<AssetGraphPanel> panelsWichHaveAcomponentToRemove = new List<AssetGraphPanel>();

        public DeleteModifierPopUp(VisualElement popUp) : base(popUp)
        {
            BindUI();
        }

        private void BindUI()
        {
            //Delete component pop up.

            popUp.Q<Button>("inspectorDeleteYes").clickable.clicked += () =>
            {
                ValidatePopUp();
            };

            popUp.Q<Button>("inspectorDeleteNo").clickable.clicked += () =>
            {
                ClosePopUp();
            };

            popUp.Q<Button>("closeDeletePopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };
        }

        /// <summary>
        /// Asks the SketchAPI to remove a component from an object. The case where only one object is selected must be processed 
        /// differently because this object can have this several component with the same type.
        /// </summary>
        public override void ValidatePopUp()
        {

            if (panelsWichHaveAcomponentToRemove.Count == 1)
            {
                SketchAPI.RemoveComponent(panelsWichHaveAcomponentToRemove[0], componentToDelete);
            }
            else
            {
                foreach (AssetGraphPanel panel in panelsWichHaveAcomponentToRemove)
                {
                    AbstractComponent component = panel.Components.Values.ToList().Find(c => c.GetType() == componentTypeToDelete);

                    if (component != null)
                        SketchAPI.RemoveComponent(panel, component);
                }
            }

            ClosePopUp();
        }

        public override void ClosePopUp()
        {
            base.ClosePopUp();

            componentTypeToDelete = null;
            componentToDelete = null;
            panelsWichHaveAcomponentToRemove.Clear();
        }

        public void OpenPopUp(AbstractComponent component, string componentName)
        {
            OpenPopUp();

            panelsWichHaveAcomponentToRemove.Clear();

            if (SketchAPI.CurrentItemsSelected.Count == 1)
            {
                panelsWichHaveAcomponentToRemove.Add(SketchAPI.CurrentItemsSelected[0]);
                componentToDelete = component;
            }
            else
            {
                foreach (AssetGraphPanel panel in SketchAPI.CurrentItemsSelected)
                {
                    panelsWichHaveAcomponentToRemove.Add(panel);
                }
                componentTypeToDelete = component.GetType();
            }

            popUp.Q<Label>("deletedLabel").text = componentName;
        }
    }
}