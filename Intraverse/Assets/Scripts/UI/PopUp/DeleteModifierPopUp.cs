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
        public List<AssetGraphPanel> panelsWichHaveAcomponentToRemove = new();

        public DeleteModifierPopUp(VisualElement popUp) : base(popUp)
        {
            BindUI();
        }

        private void BindUI()
        {
            //Delete component pop up.

            this.popUp.Q<Button>("inspectorDeleteYes").clickable.clicked += () =>
            {
                ValidatePopUp();
            };

            this.popUp.Q<Button>("inspectorDeleteNo").clickable.clicked += () =>
            {
                ClosePopUp();
            };

            this.popUp.Q<Button>("closeDeletePopUp").clickable.clicked += () =>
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

            if (this.panelsWichHaveAcomponentToRemove.Count == 1)
            {
                SketchAPI.RemoveComponent(this.panelsWichHaveAcomponentToRemove[0], this.componentToDelete);
            }
            else
            {
                foreach (AssetGraphPanel panel in this.panelsWichHaveAcomponentToRemove)
                {
                    AbstractComponent component = panel.Components.Values.ToList().Find(c => c.GetType() == this.componentTypeToDelete);

                    if (component != null)
                        SketchAPI.RemoveComponent(panel, component);
                }
            }

            ClosePopUp();
        }

        public override void ClosePopUp()
        {
            base.ClosePopUp();

            this.componentTypeToDelete = null;
            this.componentToDelete = null;
            this.panelsWichHaveAcomponentToRemove.Clear();
        }

        public void OpenPopUp(AbstractComponent component, string componentName)
        {
            OpenPopUp();

            this.panelsWichHaveAcomponentToRemove.Clear();

            if (SketchAPI.CurrentItemsSelected.Count == 1)
            {
                this.panelsWichHaveAcomponentToRemove.Add(SketchAPI.CurrentItemsSelected[0]);
                this.componentToDelete = component;
            }
            else
            {
                foreach (AssetGraphPanel panel in SketchAPI.CurrentItemsSelected)
                {
                    this.panelsWichHaveAcomponentToRemove.Add(panel);
                }

                this.componentTypeToDelete = component.GetType();
            }

            this.popUp.Q<Label>("deletedLabel").text = componentName;
        }
    }
}