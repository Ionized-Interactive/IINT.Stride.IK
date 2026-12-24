# Inverse Kinematics (6 DoF/4 DoF) for Stride

Trigonometric implementation for 6 or 4 DoF(Degrees of Freedom) (Z,Y -> 2 degrees) (X, Y, Z -> 3 degrees) for Stride 4.5.X.

(6 degrees of freedom demo screenshot)

<img width="1066" height="694" alt="image" src="https://github.com/user-attachments/assets/be4dc99d-0d7f-4f67-ace8-ba7dec93b00c" />

# Usage
The following entity tree is needed:
- Character entity with skeletal mesh
  - `IK.Chain` (position transform at left or right hip)
    - `IK.Hint` (Hint = `Knee`) position transform at knee
    - `IK.Hint` (Hint = `Ankle`) position transfor at ankle
    - Entity named `HintTarget` with only one `TransformComponent` that will serve as the target.

Fill the `IK.Chain` component as follows:
- Bone names from the skeletal mesh in the `Link(X) Node`, named `CATRigRLeg1` and `CATRigRLeg2` specifically.
- `SurfaceNormalAxis` if left `Unspecified` will use the 4DoF case. 
- Set the `Target` the fourth entiity named `HintTarget` previously.
- Fill `Static Nodes` with bones that should remain unaffected by animations, such as `CATRigHub001`, `CATRigRLegAnkle`.

At runtime, a `IK.ChainProcessor` is handling the unit quaternions and trigonometry needed to output the rotation matrices into the skeleton after Stride's `AnimationProcessor`.