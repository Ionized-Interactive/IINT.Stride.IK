using Stride.Core;
using Stride.Engine;
using Stride.Engine.Design;

namespace IINT.Stride.IK
{
    [ComponentCategory("Inverse Kinematics")]
    [Display("IK Chain 4dof")]
    [DataContract]
    [DefaultEntityComponentProcessor(typeof(ChainProcessor))]
    public class Chain : EntityComponent
    {
        [Display("Link1 Node (Thigh)")]
        public string Link1NodeName;

        [Display("Link1 Node (Leg)")]
        public string Link2NodeName;

        public TransformComponent Target;

        public bool OtherSolution = false;
    }
}
