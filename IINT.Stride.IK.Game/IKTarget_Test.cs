using Stride.Engine;
using Stride.Input;
using Stride.Core.Mathematics;

namespace IINT.Stride.IK;

public class IKTarget_Test : SyncScript
{
    public override void Update()
    {
        float dt = (float)Game.UpdateTime.Elapsed.TotalSeconds;

        if (Input.IsKeyDown(Keys.I))
            Entity.Transform.Position.Y += dt;
        if (Input.IsKeyDown(Keys.O))
            Entity.Transform.Position.Y -= dt;

        if (Input.IsKeyDown(Keys.K))
            Entity.Transform.Position.Z += dt;
        if (Input.IsKeyDown(Keys.L))
            Entity.Transform.Position.Z -= dt;

        DebugText.BeginDraw();
        DebugText.Print($"Target pos {Entity.Transform.Position}", new Int2(40, 40));
        DebugText.Print($"Move using I,O along Y axis and K,L along Z axis", new Int2(40, 60));
        DebugText.EndDraw();
    }
}
