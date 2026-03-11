using DigitalTwinMaker.UI;
using Intraverse.Common.Commands.Component;
using Intraverse.Front.Component;
using UnityEngine;

public class ComponentTextGizmo : AbstractComponentGizmo
{
    private Vector2 textSize = new();

    private readonly Transform childTransform;

    public ComponentTextGizmo(AssetGraphPanel asset, int componentId) : base(asset, componentId)
    {
        this.childTransform = asset.transform.GetChild(0);
    }

    protected internal override void OnComponentDataChanged(AbstractComponentMessage componentDescription)
    {
        if (componentDescription is not InformationGenericComponentMessage info)
            return;

        this.textSize.x = (int)info.properties[nameof(ComponentText.Width)].Value;
        this.textSize.y = (int)info.properties[nameof(ComponentText.Height)].Value;
    }

    /// <summary>
    /// Always drawn.
    /// </summary>
    protected internal override void DrawGizmoSelected()
    {
        Vector3 pos1 = this.childTransform.TransformPoint(new Vector3(-this.textSize.x * 5f, -this.textSize.y * 5f, 0f));
        Vector3 pos2 = this.childTransform.TransformPoint(new Vector3(this.textSize.x * 5f, -this.textSize.y * 5f, 0f));
        Vector3 pos3 = this.childTransform.TransformPoint(new Vector3(this.textSize.x * 5f, this.textSize.y * 5f, 0f));
        Vector3 pos4 = this.childTransform.TransformPoint(new Vector3(-this.textSize.x * 5f, this.textSize.y * 5f, 0f));

        LineGizmo.Draw(pos1, pos2);
        LineGizmo.Draw(pos2, pos3);
        LineGizmo.Draw(pos3, pos4);
        LineGizmo.Draw(pos4, pos1);
    }
}
