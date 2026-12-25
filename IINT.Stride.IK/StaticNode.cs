using Stride.Core;

namespace IINT.Stride.IK;

[DataContract]
public struct StaticNode
{
    public StaticNode()
    {
        Bone = "";
        Type = StaticNodeType.Rotation;
    }

    public string Bone;
    public StaticNodeType Type;
}
