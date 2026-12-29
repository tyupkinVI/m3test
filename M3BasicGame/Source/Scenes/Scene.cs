using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using M3BasicGame.Components;
using M3BasicGame.Ecs;

namespace M3BasicGame.Scenes;

/// <summary>Экран игры: мир и системы, которые выполняются в порядке перечисления.</summary>
public sealed class Scene
{
    private readonly World _world;
    private readonly IReadOnlyList<IUpdateSystem> _updateSystems;
    private readonly IReadOnlyList<IDrawSystem> _drawSystems;

    public Scene(World world, IReadOnlyList<IUpdateSystem> updateSystems, IReadOnlyList<IDrawSystem> drawSystems)
    {
        _world = world;
        _updateSystems = updateSystems;
        _drawSystems = drawSystems;
    }

    /// <returns>Сцена, к которой нужно перейти, или null, если остаёмся в текущей.</returns>
    public SceneId? Update(in Frame frame)
    {
        foreach (var system in _updateSystems)
            system.Update(_world, frame);

        foreach (var entity in _world.Query<SceneRequest>())
            return _world.Get<SceneRequest>(entity).Target;

        return null;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        foreach (var system in _drawSystems)
            system.Draw(_world, spriteBatch);
    }
}
