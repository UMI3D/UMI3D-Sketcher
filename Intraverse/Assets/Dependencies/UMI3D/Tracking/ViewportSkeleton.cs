using umi3d.cdk.userCapture;
using umi3d.cdk.utils.extrapolation;
using umi3d.common.userCapture.tracking;

/// <summary>
/// Representation of a user skeleton in the Sketcher.
/// </summary>
public class ViewportSkeleton : AbstractSkeleton
{
    protected Vector3LinearDelayedExtrapolator posExtrapolator = new();
    protected QuaternionLinearDelayedExtrapolator rotExtrapolator = new();

    private void Update()
    {
        transform.position = posExtrapolator.Extrapolate();
        transform.rotation = rotExtrapolator.Extrapolate();
        this.Compute();
    }

    public override void UpdateBones(UserTrackingFrameDto frame)
    {
        foreach (ISubskeleton skeleton in Subskeletons)
        {
            if (skeleton is IWritableSubskeleton writableSubskeleton)
                writableSubskeleton.UpdateBones(frame);
        }

        posExtrapolator.AddMeasure(frame.position.Struct());
        rotExtrapolator.AddMeasure(frame.rotation.Quaternion());
    }
}
