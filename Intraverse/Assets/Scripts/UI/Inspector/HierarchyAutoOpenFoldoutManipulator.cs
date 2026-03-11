using DigitalTwinMaker.UI;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.DragAndDrop
{
    public class HierarchyAutoOpenFoldoutManipulator : Manipulator
    {
        private AssetGraphPanel panel;
        private bool isValid = false;
        private bool isMouseHovering = false;

        private float hoverTime;
        private readonly float hoverTimeToOpenFoldout = .8f;

        protected override void RegisterCallbacksOnTarget()
        {
            this.isValid = true;

            if (this.isValid)
            {
                this.target.schedule.Execute(() =>
                {
                    if (DragAndDropRuntime.IsReallyDragging)
                    {
                        this.panel = this.target.userData as AssetGraphPanel;

                        CheckIfOverlap();

                        if (this.isMouseHovering)
                        {
                            this.hoverTime += Time.deltaTime;
                        }
                        else
                        {
                            this.hoverTime = 0.0f;
                        }

                        if (this.target != DragAndDropRuntime.currentObjectDragged)
                        {
                            if (this.hoverTime > this.hoverTimeToOpenFoldout && !this.panel.isFoldoutOpen && DragAndDropRuntime.IsReallyDragging)
                            {
                                if (this.panel is not null && DragAndDropRuntime.currentDragTypes.Contains(DragType.HierarchyReorganization))
                                {
                                    this.panel.OpenFoldout();
                                    UIManager.StartCoroutine(UpdateDrag());
                                }
                                else
                                {
                                    this.panel.OpenFoldout();
                                    UIManager.StartCoroutine(UpdateDrag());
                                }
                            }
                        }
                    }
                }).Every(1 / 10);
            }
        }

        private IEnumerator UpdateDrag()
        {
            yield return new WaitForEndOfFrame();
            if (DragAndDropRuntime.IsReallyDragging)
                DragAndDropRuntime.UpdateDrag();
        }

        protected override void UnregisterCallbacksFromTarget()
        {

        }

        private void CheckIfOverlap()
        {
            this.isMouseHovering = false;

            var l1 = new Vector2(this.target.worldBound.x, this.target.worldBound.y); //Top left corner of drop zone
            var r1 = new Vector2(this.target.worldBound.x + this.target.worldBound.width, this.target.worldBound.y + this.target.worldBound.height); //bottom right corner of drop zone

            l1 /= ScreenScaler.WindowScale;
            r1 /= ScreenScaler.WindowScale;

            if (float.IsNaN(r1.x))
                return;

            if ((l1.x < Input.mousePosition.x) && (Input.mousePosition.x < r1.x)
                && (l1.y < (Screen.height - Input.mousePosition.y)) && (r1.y > (Screen.height - Input.mousePosition.y)))
            {
                this.isMouseHovering = true;
            }
        }
    }
}

