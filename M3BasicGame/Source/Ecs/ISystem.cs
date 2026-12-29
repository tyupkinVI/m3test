using Microsoft.Xna.Framework.Graphics;

namespace M3BasicGame.Ecs;

/// <summary>Логика, которая каждый кадр обрабатывает сущности с нужными компонентами.</summary>
public interface IUpdateSystem
{
    void Update(World world, in Frame frame);
}

/// <summary>Отрисовка сущностей. Мир не меняет.</summary>
public interface IDrawSystem
{
    void Draw(World world, SpriteBatch spriteBatch);
}
