namespace M3BasicGame.Ecs;

/// <summary>Сущность: только идентификатор. Все её данные лежат в компонентах.</summary>
public readonly record struct Entity(int Id);
