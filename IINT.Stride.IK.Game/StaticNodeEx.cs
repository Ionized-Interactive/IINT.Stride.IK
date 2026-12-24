using Stride.Core.Mathematics;
using Stride.Rendering;

namespace IINT.Stride.IK;

public struct StaticNodeEx
{
    public StaticNodeEx(SkeletonUpdater skeleton, StaticNode node)
    {
        for(int i = 0; i < skeleton.Nodes.Length; i++)
        {
            if(node.Bone == skeleton.Nodes[i].Name)
            {
                Index = i;
                break;
            }
        }
        Type = node.Type;

        if (Type.HasFlag(StaticNodeType.Translation))
        {
            Position = skeleton.NodeTransformations[Index].Transform.Position;
        }
        if(Type.HasFlag(StaticNodeType.Rotation))
        {
            Rotation = skeleton.NodeTransformations[Index].Transform.Rotation;
        }
    }

    public int Index;
    public StaticNodeType Type;
    public Vector3 Position;
    public Quaternion Rotation;
}
