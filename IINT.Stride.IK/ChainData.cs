using Stride.Core.Mathematics;
using Stride.Engine;
using Stride.Rendering;

namespace IINT.Stride.IK;

public struct ChainData
{
    public SkeletonUpdater Skeleton;
    public int ThighIndex;
    public RotationAxis ThighAxis;
    public float ThighLength;
    public Quaternion ThighInitialPose;
    public int LegIndex;
    public RotationAxis LegAxis;
    public float LowerLegLength;
    public Quaternion LegInitialPose;
    public bool Other;
    public TransformComponent Target;
    public RotationAxis SurfaceNormalAxis;
    public List<StaticNodeEx> StaticNodes;

    public Vector3 TargetVec
    {
        get
        {
            if (Target == null) return Vector3.Zero;
            return Target.Position;
        }
    }
}
