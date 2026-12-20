using Stride.Engine;
using Stride.Input;

namespace IK
{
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
            DebugText.Print($"{Entity.Transform.Position}", new Stride.Core.Mathematics.Int2(40, 40));
        }
    }
}
