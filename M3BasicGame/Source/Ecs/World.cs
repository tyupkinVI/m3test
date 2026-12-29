using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace M3BasicGame.Ecs;

/// <summary>Хранилище сущностей и их компонентов.</summary>
public sealed class World
{
    private readonly Dictionary<Type, IComponentStore> _stores = new();
    private readonly HashSet<Entity> _entities = new();
    private int _lastId;

    private interface IComponentStore
    {
        void Remove(Entity entity);
    }

    /// <summary>Создаёт сущность без компонентов. Идентификаторы не используются повторно.</summary>
    public Entity Create()
    {
        var entity = new Entity(++_lastId);
        _entities.Add(entity);
        return entity;
    }

    /// <summary>Сущность создана и ещё не уничтожена.</summary>
    public bool Exists(Entity entity) => _entities.Contains(entity);

    /// <summary>Уничтожает сущность вместе с компонентами. Повторный вызов ничего не делает.</summary>
    public void Destroy(Entity entity)
    {
        if (!_entities.Remove(entity))
            return;

        foreach (var store in _stores.Values)
            store.Remove(entity);
    }

    /// <summary>Добавляет компонент или заменяет существующий.</summary>
    /// <exception cref="InvalidOperationException">Сущность уже уничтожена.</exception>
    public void Set<T>(Entity entity, T component) where T : struct
    {
        if (!Exists(entity))
            throw new InvalidOperationException(
                $"Нельзя добавить {typeof(T).Name}: {entity} не существует или уже уничтожена.");

        Store<T>().Components[entity] = component;
    }

    /// <summary>Ссылка на компонент. Действительна, пока компоненты этого типа не добавляются и не удаляются.</summary>
    public ref T Get<T>(Entity entity) where T : struct
    {
        ref var component = ref CollectionsMarshal.GetValueRefOrNullRef(Store<T>().Components, entity);
        if (Unsafe.IsNullRef(ref component))
            throw new InvalidOperationException($"{entity} не имеет компонента {typeof(T).Name}.");

        return ref component;
    }

    public bool Has<T>(Entity entity) where T : struct => Store<T>().Components.ContainsKey(entity);

    public void Remove<T>(Entity entity) where T : struct => Store<T>().Remove(entity);

    /// <summary>Есть ли хотя бы одна сущность с таким компонентом.</summary>
    public bool Any<T>() where T : struct => Store<T>().Components.Count > 0;

    /// <summary>Сущности с компонентом. Возвращает копию списка, поэтому при обходе мир можно менять.</summary>
    public List<Entity> Query<T>() where T : struct => Store<T>().Components.Keys.ToList();

    /// <summary>Сущности, у которых есть оба компонента. Тоже копия списка.</summary>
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
