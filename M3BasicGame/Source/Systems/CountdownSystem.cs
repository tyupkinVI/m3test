using System;
using M3BasicGame.Components;
using M3BasicGame.Ecs;

namespace M3BasicGame.Systems;

public sealed class CountdownSystem : IUpdateSystem
{
    public void Update(World world, in Frame frame)
    {
        foreach (var entity in world.Query<Countdown>())
        {
            ref var countdown = ref world.Get<Countdown>(entity);
            countdown.Remaining = Math.Max(countdown.Remaining - frame.Seconds, 0);

            if (countdown.Remaining == 0)
                world.Set(entity, new TimeUp());
        }
    }
}
