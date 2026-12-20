using Stride.Core;
using Stride.Engine;
using Stride.Rendering;
using Stride.Core.Mathematics;
using BulletSharp.SoftBody;

namespace IK
{
    [ComponentCategory("Inverse Kinematics")]
    [Display("IK Chain 4dof")]
    public class IKChain : SyncScript
    {
        ModelComponent _model;
        SkeletonUpdater _skeleton;
        int index1;
        int index2;

        //Distance between knee and base/hips
        float l1;
        //Distance between knee and ankle
        float l2;

        ref ModelNodeTransformation _thigh
        {
            get
            {
                return ref _skeleton.NodeTransformations[index1];
            }
        }

        ref ModelNodeTransformation _leg
        {
            get
            {
                return ref _skeleton.NodeTransformations[index2];
            }
        }

        [Display("Link1 Node (Thigh)")]
        public string Link1NodeName;

        [Display("Link1 Node (Leg)")]
        public string Link2NodeName;
        IKAxis _axis1;
        IKAxis _axis2;

        Quaternion _thighPose;
        Quaternion _legPose;

        void _findLink(string name, ref int index)
        {
            for (int i = 0; i < _skeleton.Nodes.Length; ++i)
            {
                if (_skeleton.Nodes[i].Name == name)
                {
                    index = i;
                    return;
                }
            }
            throw new ArgumentException($"There is no bone called {name}");
        }
        IKHint _findHint(IKType type)
        {
            foreach(Entity e in Entity.GetChildren())
            {
                var h = e.Get<IKHint>();
                if (h == null) continue;

                if (h.HintType == type) return h;
            }
            throw new NullReferenceException($"Unable to find IKHint type {type}");
        }

        public override void Start()
        {
            _model = Entity.GetParent().Get<ModelComponent>();
            _skeleton = _model.Skeleton;

            _findLink(Link1NodeName, ref index1);
            _findLink(Link2NodeName, ref index2);

            IKHint knee = _findHint(IKType.Knee);
            IKHint ankle = _findHint(IKType.Ankle);

            _axis1 = knee.RotationAxis;
            _axis2 = ankle.RotationAxis;

            l1 = knee.Entity.Transform.Position.Length();
            l2 = Vector3.Distance(ankle.Entity.Transform.Position, knee.Entity.Transform.Position);

            _thighPose = _thigh.Transform.Rotation;
            _legPose = _leg.Transform.Rotation; 
        }

        void _setTransform(ref ModelNodeTransformation node, IKAxis axis, ref Quaternion initial, float angle)
        {
            switch(axis)
            {
                case IKAxis.X:
                    node.Transform.Rotation = initial * Quaternion.RotationX(angle);
                    break;
                case IKAxis.Y:
                    node.Transform.Rotation = initial * Quaternion.RotationY(angle);
                    break;
                case IKAxis.Z:
                    node.Transform.Rotation = initial * Quaternion.RotationZ(angle);
                    break;
                default: break;
            }
        }

        public override void Update()
        {
            //https://www.alanzucconi.com/2018/05/02/ik-2d-1/
            float gamma = MathF.Atan2(-_target.Z, -_target.Y); //Legs move in the YZ plane.
            //law of cosines
            float a2 = l2 * l2;
            float b2 = _target.LengthSquared();
            float c2 = l1 * l1;

            float cos_alpha = (b2 + c2 - a2) / (2 * _target.Length() * l1);
            cos_alpha = MathUtil.Clamp(cos_alpha, -1, 1);
            float alpha = !OtherSolution ? gamma - MathF.Acos(cos_alpha) : gamma + MathF.Acos(cos_alpha);

            float cos_beta = (a2 + c2 - b2) / (2 * l2 * l1);
            cos_beta = MathUtil.Clamp(cos_beta, -1, 1);
            float beta = MathF.PI - MathF.Acos(cos_beta);

            _setTransform(ref _thigh, _axis1, ref _thighPose, alpha);
            _setTransform(ref _leg, _axis2, ref _legPose, (OtherSolution ? 1 : -1) * beta);
        }

        public TransformComponent Target;

        Vector3 _target
        {
            get
            {
                if (Target == null) return Vector3.Zero;
                return Target.Position;
            }
        }

        public bool OtherSolution = false;
    }
}
