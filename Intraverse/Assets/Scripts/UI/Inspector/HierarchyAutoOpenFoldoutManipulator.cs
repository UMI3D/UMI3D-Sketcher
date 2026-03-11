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
            isValid = true;

            if (isValid)
            {
                target.schedule.Execute(() =>
                {
                    if (DragAndDropRuntime.IsReallyDragging)
                    {
                        panel = target.userData as AssetGraphPanel;

                        CheckIfOverlap();

                        if (isMouseHovering)
                        {
                            hoverTime += Time.deltaTime;
                        }
                        else
                        {
                            hoverTime = 0.0f;
                        }
                        if (target != DragAndDropRuntime.currentObjectDragged)
                        {
                            if (hoverTime > hoverTimeToOpenFoldout && !panel.isFoldoutOpen && DragAndDropRuntime.IsReallyDragging)
                            {
                                if (panel is AssetGraphPanel && DragAndDropRuntime.currentDragTypes.Contains(DragType.HierarchyReorganization))
                                {
                                    panel.OpenFoldout();
                                    UIManager.StartCoroutine(UpdateDrag());
                                }
                                else
                                {
                                    panel.OpenFoldout();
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
            isMouseHovering = false;

            var l1 = new Vector2(target.worldBound.x, target.worldBound.y); //Top left corner of drop zone
            var r1 = new Vector2(target.worldBound.x + target.worldBound.width, target.worldBound.y + target.worldBound.height); //bottom right corner of drop zone

            l1 /= ScreenScaler.WindowScale;
            r1 /= ScreenScaler.WindowScale;

            if (float.IsNaN(r1.x))
                return;

            if ((l1.x < Input.mousePosition.x) && (Input.mousePosition.x < r1.x)
                && (l1.y < (Screen.height - Input.mousePosition.y)) && (r1.y > (Screen.height - Input.mousePosition.y)))
            {
                isMouseHovering = true;
            }
        }
    }
}

