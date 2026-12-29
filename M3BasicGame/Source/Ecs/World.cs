using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace M3BasicGame.Ecs;

public sealed class World
{
    private readonly Dictionary<Type, IComponentStore> _stores = new();
    private readonly HashSet<Entity> _entities = new();
    private int _lastId;

    private interface IComponentStore
    {
        void Remove(Entity entity);
    }

    public Entity Create()
    {
        var entity = new Entity(++_lastId);
        _entities.Add(entity);
        return entity;
    }

    public bool Exists(Entity entity) => _entities.Contains(entity);

    public void Destroy(Entity entity)
    {
        if (!_entities.Remove(entity))
            return;

        foreach (var store in _stores.Values)
            store.Remove(entity);
    }

    public void Set<T>(Entity entity, T component) where T : struct
    {
        if (!Exists(entity))
            throw new InvalidOperationException(
                $"Нельзя добавить {typeof(T).Name}: {entity} не существует или уже уничтожена.");

        Store<T>().Components[entity] = component;
    }

    public ref T Get<T>(Entity entity) where T : struct
    {
        ref var component = ref CollectionsMarshal.GetValueRefOrNullRef(Store<T>().Components, entity);
        if (Unsafe.IsNullRef(ref component))
            throw new InvalidOperationException($"{entity} не имеет компонента {typeof(T).Name}.");

        return ref component;
    }

    public bool Has<T>(Entity entity) where T : struct => Store<T>().Components.ContainsKey(entity);

    public void Remove<T>(Entity entity) where T : struct => Store<T>().Remove(entity);

    public bool Any<T>() where T : struct => Store<T>().Components.Count > 0;

    public List<Entity> Query<T>() where T : struct => Store<T>().Components.Keys.ToList();

    public List<Entity> Query<T1, T2>() where T1 : struct where T2 : struct =>
        Store<T1>().Components.Keys.Where(Has<T2>).ToList();

    private ComponentStore<T> Store<T>() where T : struct
    {
        if (!_stores.TryGetValue(typeof(T), out var store))
            _stores.Add(typeof(T), store = new ComponentStore<T>());

        return (ComponentStore<T>)store;
    }

    private sealed class ComponentStore<T> : IComponentStore where T : struct
    {
        public Dictionary<Entity, T> Components { get; } = new();

        public void Remove(Entity entity) => Components.Remove(entity);
    }
}
