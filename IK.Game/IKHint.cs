using Stride.Core;
using Stride.Engine;

namespace IK
{
    public enum IKType
    {
        Knee,
        Ankle,
    }

    public enum IKAxis
    {
        X,
        Y,
        Z
    }

    [Display("IK Hint 4dof")]
    [ComponentCategory("Inverse Kinematics")]
    [DataContract(nameof(IKHint))]

    public class IKHint : EntityComponent
    {
        public IKHint()
        {
        }

        public IKType HintType;

        public IKAxis RotationAxis = IKAxis.Z;

        public override string ToString()
        {
            return $"IK Hint {HintType} {RotationAxis}";
        }
    }
}
