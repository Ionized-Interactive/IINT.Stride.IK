using Stride.Core;
using Stride.Core.Annotations;
using Stride.Core.Mathematics;
using Stride.Engine;
using Stride.Engine.Design;
using Stride.Games;
using Stride.Rendering;

namespace IINT.Stride.IK;

public class ChainProcessor : EntityProcessor<Chain, ChainData>
{
    public ChainProcessor() : base(typeof(Chain))
    {
        
    }

    void _findLink(SkeletonUpdater skeleton, string name, out int index)
    {
        for (int i = 0; i < skeleton.Nodes.Length; ++i)
        {
            if (skeleton.Nodes[i].Name == name)
            {
                index = i;
                return;
            }
        }
        throw new ArgumentException($"There is no bone called {name}");
    }
    Hint _findHint(Entity ent, HintType type)
    {
        foreach (Entity e in ent.GetChildren())
        {
            var h = e.Get<Hint>();
            if (h == null) continue;

            if (h.HintType == type) return h;
        }
        throw new NullReferenceException($"Unable to find IKHint type {type}");
    }

    protected override ChainData GenerateComponentData([NotNull] Entity entity, [NotNull] Chain component)
    {
        ChainData data;

        var _model = entity.GetParent().Get<ModelComponent>();
        data.Skeleton = _model.Skeleton;

        _findLink(data.Skeleton, component.Link1NodeName, out data.ThighIndex);
        _findLink(data.Skeleton, component.Link2NodeName, out data.LegIndex);

        Hint knee = _findHint(entity, HintType.Knee);
        Hint ankle = _findHint(entity, HintType.Ankle);

        data.ThighAxis = knee.RotationAxis;
        data.LegAxis = ankle.RotationAxis;

        data.ThighLength = knee.Entity.Transform.Position.Length();
        data.LowerLegLength = Vector3.Distance(ankle.Entity.Transform.Position, knee.Entity.Transform.Position);

        data.ThighInitialPose = _node(data.Skeleton, data.ThighIndex).Transform.Rotation;
        data.LegInitialPose = _node(data.Skeleton, data.LegIndex).Transform.Rotation;

        data.Other = component.OtherSolution;
        data.Target = component.Target;

        return data;
    }

    ref ModelNodeTransformation _node(SkeletonUpdater skeleton, int index)
    {
        return ref skeleton.NodeTransformations[index];
    }

    void Update(ref ChainData chain)
    {
        //https://www.alanzucconi.com/2018/05/02/ik-2d-1/
        float gamma = MathF.Atan2(-chain.TargetVec.Z, -chain.TargetVec.Y); //Legs move in the YZ plane.
                                                           //law of cosines
        float a2 = chain.LowerLegLength * chain.LowerLegLength;
        float b2 = chain.TargetVec.LengthSquared();
        float c2 = chain.ThighLength * chain.ThighLength;

        float cos_alpha = (b2 + c2 - a2) / (2 * chain.TargetVec.Length() * chain.ThighLength);
        cos_alpha = MathUtil.Clamp(cos_alpha, -1, 1);
        float alpha = !chain.Other ? gamma - MathF.Acos(cos_alpha) : gamma + MathF.Acos(cos_alpha);

        float cos_beta = (a2 + c2 - b2) / (2 * chain.LowerLegLength * chain.ThighLength);
        cos_beta = MathUtil.Clamp(cos_beta, -1, 1);
        float beta = MathF.PI - MathF.Acos(cos_beta);

        _setTransform(ref _node(chain.Skeleton, chain.ThighIndex), chain.ThighAxis, ref chain.ThighInitialPose, alpha);
        _setTransform(ref _node(chain.Skeleton, chain.LegIndex), chain.LegAxis, ref chain.LegInitialPose, (chain.Other ? 1 : -1) * beta);
    }

    public override void Update(GameTime time)
    {
        //TODO: Use Dispatcher.ForBatched<??>
        foreach(var pair in ComponentDatas)
        {
            var p = pair.Value;
            Update(ref p);
        }
    }

    void _setTransform(ref ModelNodeTransformation node, RotationAxis axis, ref Quaternion initial, float angle)
    {
        switch (axis)
        {
            case RotationAxis.X:
                node.Transform.Rotation = initial * Quaternion.RotationX(angle);
                break;
            case RotationAxis.Y:
                node.Transform.Rotation = initial * Quaternion.RotationY(angle);
                break;
            case RotationAxis.Z:
                node.Transform.Rotation = initial * Quaternion.RotationZ(angle);
                break;
            default: break;
        }
    }

    protected override bool IsAssociatedDataValid([NotNull] Entity entity, [NotNull] Chain component, [NotNull] ChainData associatedData)
    {
        return true;
    }
}
