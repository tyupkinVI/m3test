using M3BasicGame.Components;
using M3BasicGame.Ecs;

namespace M3BasicGame.Systems;

/// <summary>Подсвечивает кнопку под курсором и по клику просит открыть её сцену.</summary>
public sealed class ButtonSystem : IUpdateSystem
{
    public void Update(World world, in Frame frame)
    {
        foreach (var entity in world.Query<Button>())
        {
            ref var button = ref world.Get<Button>(entity);
            if (button.ClickDelay > 0)
            {
                button.ClickDelay -= frame.Seconds;
                continue;
            }

            button.IsHovered = button.Bounds.Contains(frame.MousePosition);

            if (button.IsHovered && frame.IsClicked)
                world.Set(world.Create(), new SceneRequest(button.Target));
        }
    }
}
