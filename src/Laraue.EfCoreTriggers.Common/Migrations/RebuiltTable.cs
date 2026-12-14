namespace Laraue.EfCoreTriggers.Common.Migrations;

/// <summary>
/// A table which a migration drops and creates again under the same name.
/// </summary>
/// <param name="Name">Table name.</param>
/// <param name="Schema">Table schema, if any.</param>
public sealed record RebuiltTable(string Name, string? Schema);
