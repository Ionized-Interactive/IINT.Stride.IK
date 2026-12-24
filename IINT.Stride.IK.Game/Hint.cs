using Stride.Core;
using Stride.Engine;

namespace IINT.Stride.IK;

[Display("IK Hint 6dof")] //6DoF: X+Y+Z --> angles α, β, ẟ
[ComponentCategory("Inverse Kinematics")]
[DataContract(nameof(Hint))]

public class Hint : EntityComponent
{
    public Hint()
    {
    }

    public HintType HintType;

    public RotationAxis RotationAxis = RotationAxis.Z;

    public override string ToString()
    {
        return $"IK Hint {HintType} {RotationAxis}";
    }
}
