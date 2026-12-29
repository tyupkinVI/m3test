using Microsoft.Xna.Framework.Graphics;

namespace M3BasicGame.Ecs;

public interface IUpdateSystem
{
    void Update(World world, in Frame frame);
}

public interface IDrawSystem
{
    void Draw(World world, SpriteBatch spriteBatch);
}
