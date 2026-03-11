using DigitalTwinMaker.Assets;
using DigitalTwinMaker.DragAndDrop;
using DigitalTwinMaker.UI;
using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

public class FoldoutAutoOpenManipulator : Manipulator
{
    private const float TIME_TO_HOVER_S = 1f;

    private CancellationTokenSource tokenSource;

    ~FoldoutAutoOpenManipulator()
    {
        this.tokenSource?.Dispose();
    }

    protected override void RegisterCallbacksOnTarget()
    {
        this.target.RegisterCallback<MouseEnterEvent>(async e =>
        {
            if (!DragAndDropRuntime.IsReallyDragging)
                return;

            if (this.target.userData is not AbstractFoldoutGraphPanel panel)
            {
                Debug.LogError("This manipulator is only made to be owned by a custom foldout which have an AbtractGraphPanel in their userData");
                return;
            }

            this.tokenSource?.Cancel();
            this.tokenSource?.Dispose();
            this.tokenSource = new();

            await StartChecking(this.target.userData as AbstractFoldoutGraphPanel, this.tokenSource.Token);
        });

        this.target.RegisterCallback<MouseLeaveEvent>(e =>
        {
            if (this.tokenSource != null)
            {
                this.tokenSource?.Cancel();
                this.tokenSource?.Dispose();
                this.tokenSource = null;
            }
        });
    }

    protected override void UnregisterCallbacksFromTarget()
    {

    }

    private async Task StartChecking(AbstractFoldoutGraphPanel panel, CancellationToken token)
    {
        try
        {
            token.ThrowIfCancellationRequested();
            await Task.Delay(TimeSpan.FromSeconds(TIME_TO_HOVER_S), token);
            token.ThrowIfCancellationRequested();

            if (this.target != DragAndDropRuntime.currentObjectDragged)
            {
                if (panel is AssetsLibraryItem && DragAndDropRuntime.currentDragTypes.Contains(DragType.HierarchyReorganization))
                    panel.OpenFolder();
                else
                    panel.OpenFolder();
            }
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception e)
        {
            Debug.LogError(e);
        }
    }
}
