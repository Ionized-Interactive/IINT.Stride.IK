using Stride.Animations;
using Stride.Core;
using Stride.Core.Annotations;
using Stride.Core.Mathematics;
using Stride.Engine;
using Stride.Engine.Design;
using Stride.Games;
using Stride.Rendering;
using System.Runtime.CompilerServices;

namespace IINT.Stride.IK;

public class ChainProcessor : EntityProcessor<Chain, ChainData>
{
    public ChainProcessor() : base(typeof(Chain))
    {
        Order = -499;
    }

    int _findLink(SkeletonUpdater skeleton, string name)
    {
        for (int i = 0; i < skeleton.Nodes.Length; ++i)
        {
            if (skeleton.Nodes[i].Name == name)
            {
                return i;
            }
        }
        return 0;
        //throw new ArgumentException($"There is no bone called {name}");
    }
    Hint _findHint(Entity ent, HintType type)
    {
        foreach (Entity e in ent.GetChildren())
        {
            var h = e.Get<Hint>();
            if (h == null) continue;

            if (h.HintType == type) return h;
        }
        return null;
        //throw new NullReferenceException($"Unable to find IKHint type {type}");
    }

    protected override ChainData GenerateComponentData([NotNull] Entity entity, [NotNull] Chain component)
    {
        ChainData data = new ChainData();

        var parent = entity.GetParent();
        ModelComponent _model = null;
        if (parent != null)
        {
            _model = parent.Get<ModelComponent>();
        }
        if (_model != null)
        {
            data.Skeleton = _model.Skeleton;

            if (data.Skeleton != null)
            {
                data.ThighIndex = _findLink(data.Skeleton, component.Link1NodeName);
                data.LegIndex = _findLink(data.Skeleton, component.Link2NodeName);

                data.ThighInitialPose = _node(data.Skeleton, data.ThighIndex).Transform.Rotation;
                data.LegInitialPose = _node(data.Skeleton, data.LegIndex).Transform.Rotation;
            }
        }

        Hint knee = _findHint(entity, HintType.Knee);
        Hint ankle = _findHint(entity, HintType.Ankle);

        if (knee != null)
        {
            data.ThighAxis = knee.RotationAxis;
            data.ThighLength = knee.Entity.Transform.Position.Length();

            if(ankle != null)
            {
                data.LegAxis = ankle.RotationAxis;
                data.LowerLegLength = Vector3.Distance(ankle.Entity.Transform.Position, knee.Entity.Transform.Position);
            }
        }

        data.Other = component.OtherSolution;
        data.Target = component.Target;
        data.SurfaceNormalAxis = component.SurfaceNormalAxis;

        data.StaticNodes = new();
        foreach(var node in component.StaticNodes)
        {
            data.StaticNodes.Add(new StaticNodeEx(data.Skeleton, node));
        }

        return data;
    }

    ref ModelNodeTransformation _node(SkeletonUpdater skeleton, int index)
    {
        return ref skeleton.NodeTransformations[index];
    }

    static float YZLength(Vector3 v)
    {
        return new Vector2(v.Z, v.Y).Length();
    }

    static float YZLengthSq(Vector3 v)
    {
        return new Vector2(v.Z, v.Y).LengthSquared();
    }

    void Update(ref ChainData chain)
    {
        if (chain.Skeleton == null) return;

        //https://www.alanzucconi.com/2018/05/02/ik-2d-1/
        float gamma = MathF.Atan2(-chain.TargetVec.Z, -chain.TargetVec.Y); //Legs vertically move in the YZ plane.
        float delta = -MathF.Atan2(-chain.TargetVec.X, -chain.TargetVec.Y);
        //float delta = 0.0f;
        //law of cosines
        float a2 = chain.LowerLegLength * chain.LowerLegLength;
        float b2 = YZLengthSq(chain.TargetVec);
        float c2 = chain.ThighLength * chain.ThighLength;

        float cos_alpha = (b2 + c2 - a2) / (2 * YZLength(chain.TargetVec) * chain.ThighLength);
        cos_alpha = MathUtil.Clamp(cos_alpha, -1, 1);
        float alpha = !chain.Other ? gamma - MathF.Acos(cos_alpha) : gamma + MathF.Acos(cos_alpha);

        float cos_beta = (a2 + c2 - b2) / (2 * chain.LowerLegLength * chain.ThighLength);
        cos_beta = MathUtil.Clamp(cos_beta, -1, 1);
        float beta = MathF.PI - MathF.Acos(cos_beta);

        _setTransform(ref _node(chain.Skeleton, chain.ThighIndex), chain.ThighAxis, chain.SurfaceNormalAxis, ref chain.ThighInitialPose, alpha, delta);
        _setTransform(ref _node(chain.Skeleton, chain.LegIndex), chain.LegAxis, ref chain.LegInitialPose, (chain.Other ? 1 : -1) * beta);

        foreach(var nullNode in chain.StaticNodes)
        {
            if (nullNode.Type.HasFlag(StaticNodeType.Rotation))
                chain.Skeleton.NodeTransformations[nullNode.Index].Transform.Rotation = nullNode.Rotation;
            if(nullNode.Type.HasFlag(StaticNodeType.Translation))
                chain.Skeleton.NodeTransformations[nullNode.Index].Transform.Position = nullNode.Position;
        }

        chain.Skeleton.UpdateMatrices();
    }

    public override void Draw(RenderContext context)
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

    void _setTransform(ref ModelNodeTransformation node, RotationAxis axis1, RotationAxis axis2, ref Quaternion initial, float theta, float phi)
    {
        switch (axis1)
        {
            case RotationAxis.X:
                node.Transform.Rotation = initial * Quaternion.RotationX(theta);
                break;
            case RotationAxis.Y:
                node.Transform.Rotation = initial * Quaternion.RotationY(theta);
                break;
            case RotationAxis.Z:
                node.Transform.Rotation = initial * Quaternion.RotationZ(theta);
                break;
            default: break;
        }

        switch (axis2)
        {
            case RotationAxis.X:
                node.Transform.Rotation *= Quaternion.RotationX(phi);
                break;
            case RotationAxis.Y:
                node.Transform.Rotation *= Quaternion.RotationY(phi);
                break;
            case RotationAxis.Z:
                node.Transform.Rotation *= Quaternion.RotationZ(phi);
                break;
            default: break;
        }
    }

    protected override bool IsAssociatedDataValid([NotNull] Entity entity, [NotNull] Chain component, [NotNull] ChainData associatedData)
    {
        return true;
    }
}
