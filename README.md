# Trigonometric Inverse Kinematics (6 DoF/4 DoF) for Stride

Trigonometric implementation for 6 or 4 DoF(Degrees of Freedom) (Z,Y -> 2 degrees) (X, Y, Z -> 3 degrees) for Stride 4.5.X.

(6 degrees of freedom demo screenshot, including a playing animation `Sword_R`.

<img width="805" height="623" alt="image" src="https://github.com/user-attachments/assets/ed531049-b7fe-47ca-a2a3-7e103d7dd2fa" />

# Usage
The following entity tree is needed:

<img width="379" height="152" alt="image" src="https://github.com/user-attachments/assets/eee04f77-ca68-4227-b2ed-69d501b07025" />

- Character entity with skeletal mesh
  - `IK.Chain` (position transform at left or right hip)
    - `IK.Hint` (Hint = `Knee`) position transform at knee
    - `IK.Hint` (Hint = `Ankle`) position transfor at ankle
    - Entity named `HintTarget` with only one `TransformComponent` that will serve as the target.

Fill the `IK.Chain` component as follows:

<img width="401" height="326" alt="image" src="https://github.com/user-attachments/assets/483c7f8e-d4c0-4917-8413-b4b22c952b84" />

- Bone names from the skeletal mesh in the `Link(X) Node`, named `CATRigRLeg1` and `CATRigRLeg2` specifically.
- `SurfaceNormalAxis` if left `Unspecified` will use the 4DoF case. 
- Set the `Target` the fourth entiity named `HintTarget` previously.
- Fill `Static Nodes` with bones that should remain unaffected by animations, such as `CATRigHub001`, `CATRigRLegAnkle`.

At runtime, a `IK.ChainProcessor` is handling the unit quaternions and trigonometry needed to output the rotation matrices into the skeleton after Stride's `AnimationProcessor`.
