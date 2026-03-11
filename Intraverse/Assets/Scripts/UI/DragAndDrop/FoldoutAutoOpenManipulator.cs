using DigitalTwinMaker.Assets;
using DigitalTwinMaker.DragAndDrop;
using DigitalTwinMaker.UI;
using UnityEngine;
using UnityEngine.UIElements;


public class FoldoutAutoOpenManipulator : Manipulator
{
    private AbstractFoldoutGraphPanel panel;
    private bool isValid = false;
    private bool isMouseHovering = false;

    private float hoverTime;
    private readonly float hoverTimeToOpenFoldout = .8f;


    protected override void RegisterCallbacksOnTarget()
    {

        panel = target.userData as AbstractFoldoutGraphPanel;
        if (panel == null)
        {
            Debug.LogError("This manipulator is only made to be owned by a custom foldout which have an AbtractGraphPanel in their userData");
        }
        else
        {
            isValid = true;
        }


        if (isValid)
        {
            target.schedule.Execute(() =>
            {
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
                        if (panel is AssetsLibraryItem && DragAndDropRuntime.currentDragTypes.Contains(DragType.HierarchyReorganization))
                            panel.OpenFolder();
                        else
                            panel.OpenFolder();
                    }
                }

            }).Every(1 / 10);
        }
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
