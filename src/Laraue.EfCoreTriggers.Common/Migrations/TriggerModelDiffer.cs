using System.Collections.Generic;
using System.Linq;
using Laraue.Linq2Triggers.Core;
using Laraue.Linq2Triggers.Core.Visitors.TriggerVisitors;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using ITrigger = Laraue.Linq2Triggers.Core.TriggerBuilders.Abstractions.ITrigger;

namespace Laraue.EfCoreTriggers.Common.Migrations
{
    /// <inheritdoc />
    public class TriggerModelDiffer : ITriggerModelDiffer
    {
        private readonly ITriggerVisitor _triggerVisitor;

        /// <summary>
        /// Initializes a new instance of <see cref="TriggerModelDiffer"/>.
        /// </summary>
        /// <param name="triggerVisitor"></param>
        public TriggerModelDiffer(ITriggerVisitor triggerVisitor) 
        {
            _triggerVisitor = triggerVisitor;
        }
        
        /// <inheritdoc />
        public IReadOnlyList<MigrationOperation> AddTriggerOperations(
            IEnumerable<MigrationOperation> operations,
            IRelationalModel? source,
            IRelationalModel? target)
        {
            var deleteTriggerOperations = new List<SqlOperation>();
            var createTriggerOperations = new List<SqlOperation>();

            var sourceModel = source?.Model;
            var targetModel = target?.Model;

            // EF Core caches and shares IModel instances between DbContexts. Trigger
            // annotations in a model hold ITrigger objects, while migration diffing needs
            // their generated SQL. Build a local snapshot instead of overwriting the
            // annotations on the shared model: mutating it makes concurrent diffs race
            // over the same annotations collection ("Collection was modified after the
            // enumerator was instantiated") and corrupts the cached model for all users.
            var sourceSql = _triggerVisitor.GetTriggerSqlByModel(sourceModel);
            var targetSql = _triggerVisitor.GetTriggerSqlByModel(targetModel);

            var oldEntityTypeNames = sourceSql.Keys.Select(x => x.Name).ToArray();
            var newEntityTypeNames = targetSql.Keys.Select(x => x.Name).ToArray();

            var commonEntityTypeNames = oldEntityTypeNames
                .Intersect(newEntityTypeNames)
                .ToArray();

            // Drop all triggers for deleted entities.
            foreach (var deletedTypeName in oldEntityTypeNames.Except(commonEntityTypeNames))
            {
                var deletedEntityType = sourceSql.Keys.First(x => x.Name == deletedTypeName);

                foreach (var annotationName in sourceSql[deletedEntityType].Keys)
                {
                    _triggerVisitor.AddDeleteTriggerSqlMigration(deleteTriggerOperations, annotationName, deletedEntityType);
                }
            }

            // Add all triggers to created entities.
            foreach (var newTypeName in newEntityTypeNames.Except(commonEntityTypeNames))
            {
                var newEntityType = targetSql.Keys.First(x => x.Name == newTypeName);

                foreach (var sql in targetSql[newEntityType].Values)
                {
                    createTriggerOperations.AddCreateTriggerSqlMigration(sql);
                }
            }
            
            // For existing entities.
            foreach (var entityTypeName in commonEntityTypeNames)
            {
                var oldEntityType = sourceSql.Keys.First(x => x.Name == entityTypeName);
                var newEntityType = targetSql.Keys.First(x => x.Name == entityTypeName);

                var oldAnnotations = sourceSql[oldEntityType];
                var newAnnotations = targetSql[newEntityType];

                var oldAnnotationNames = oldAnnotations.Keys.ToArray();
                var newAnnotationNames = newAnnotations.Keys.ToArray();

                var commonAnnotationNames = oldAnnotationNames
                    .Intersect(newAnnotationNames)
                    .ToArray();

                // If trigger was changed, recreate it.
                foreach (var commonAnnotationName in commonAnnotationNames)
                {
                    var oldSql = oldAnnotations[commonAnnotationName];
                    var newSql = newAnnotations[commonAnnotationName];
                    
                    if (oldSql == newSql)
                    {
                        continue;
                    }
                    
                    _triggerVisitor.AddDeleteTriggerSqlMigration(
                        deleteTriggerOperations,
                        commonAnnotationName,
                        newEntityType);
                    
                    createTriggerOperations.AddCreateTriggerSqlMigration(newSql);
                }

                // If trigger was removed, delete it.
                foreach (var oldTriggerName in oldAnnotationNames.Except(commonAnnotationNames))
                {
                    _triggerVisitor.AddDeleteTriggerSqlMigration(
                        deleteTriggerOperations,
                        oldTriggerName,
                        newEntityType);
                }

                // If trigger was added, create it.
                foreach (var newTriggerName in newAnnotationNames.Except(commonAnnotationNames))
                {
                    createTriggerOperations.AddCreateTriggerSqlMigration(newAnnotations[newTriggerName]);
                }
            }

            return MergeOperations(operations, createTriggerOperations, deleteTriggerOperations);
        }

        private IReadOnlyList<MigrationOperation> MergeOperations(
            IEnumerable<MigrationOperation> migrationOperations,
            IEnumerable<MigrationOperation> createTriggersOperations,
            IEnumerable<MigrationOperation> deleteTriggersOperation)
        {
            return new List<MigrationOperation>(deleteTriggersOperation)
                .Concat(migrationOperations)
                .Concat(createTriggersOperations)
                .ToList();
        }
    }

    /// <summary>
    /// Helpers for turning trigger model annotations into migration SQL without mutating
    /// the shared, cached EF Core model.
    /// </summary>
    public static class MigrationsExtensions
    {
        /// <summary>
        /// Build a local snapshot of the SQL generated for every trigger annotation in
        /// <paramref name="model"/>. The model itself is never modified, which keeps EF
        /// Core's cached model immutable and makes concurrent migration diffing safe.
        /// </summary>
        /// <param name="triggerVisitor"></param>
        /// <param name="model"></param>
        /// <returns>
        /// A mapping from each entity type to its trigger annotation names and the SQL
        /// generated for the corresponding <see cref="ITrigger"/>.
        /// </returns>
        public static IReadOnlyDictionary<IEntityType, IReadOnlyDictionary<string, string>>
            GetTriggerSqlByModel(this ITriggerVisitor triggerVisitor, IModel? model)
        {
            var result = new Dictionary<IEntityType, IReadOnlyDictionary<string, string>>();

            foreach (var entityType in model?.GetEntityTypes() ?? [])
            {
                Dictionary<string, string>? entityTriggers = null;

                foreach (var annotation in entityType.GetAnnotations())
                {
                    if (!annotation.Name.StartsWith(Constants.AnnotationKey))
                    {
                        continue;
                    }

                    if (annotation.Value is not ITrigger trigger)
                    {
                        continue;
                    }

                    entityTriggers ??= new Dictionary<string, string>();
                    entityTriggers[annotation.Name] = triggerVisitor.GenerateCreateTriggerSql(trigger);
                }

                if (entityTriggers is not null)
                {
                    result[entityType] = entityTriggers;
                }
            }

            return result;
        }
        
        /// <summary>
        /// Get names of entities in <see cref="IModel"/>.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static string[] GetEntityTypeNames(this IModel? model)
        {
            return model?
                .GetEntityTypes()
                .Select(x => x.Name)
                .ToArray()
                   ?? [];
        }
        
        /// <summary>
        /// Get all trigger annotations from <see cref="IEntityType"/>. 
        /// </summary>
        /// <param name="entityType"></param>
        /// <returns></returns>
        public static IEnumerable<IAnnotation> GetTriggerAnnotations(this IEntityType? entityType)
        {
            return entityType?.GetAnnotations()
                .Where(x => x.Name.StartsWith(Constants.AnnotationKey))
                    ?? [];
        }

        /// <summary>
        /// Adds sql operations necessary to create triggers.
        /// </summary>
        /// <param name="list"></param>
        /// <param name="createSql"></param>
        public static void AddCreateTriggerSqlMigration(this IList<SqlOperation> list, string createSql)
        {
            list.Add(new SqlOperation
            {
                Sql = createSql,
            });
        }

        /// <summary>
        /// Adds sql operations necessary to drop triggers.
        /// </summary>
        /// <param name="triggerVisitor"></param>
        /// <param name="list"></param>
        /// <param name="annotationName"></param>
        /// <param name="entityType"></param>
        /// <returns></returns>
        public static void AddDeleteTriggerSqlMigration(
            this ITriggerVisitor triggerVisitor,
            IList<SqlOperation> list,
            string annotationName,
            IEntityType entityType)
        {
            list.Add(new SqlOperation
            {
                Sql = triggerVisitor.GenerateDeleteTriggerSql(annotationName, new EfCoreTriggerEntityType(entityType)),
            });
        }
    }
}
