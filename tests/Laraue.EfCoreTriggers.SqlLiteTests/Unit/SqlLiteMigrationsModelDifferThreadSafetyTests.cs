using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading.Tasks;
using Laraue.EfCoreTriggers.Common.Extensions;
using Laraue.Linq2Triggers.Core;
using Laraue.EfCoreTriggers.Tests;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Migrations;
using Xunit;
using ITrigger = Laraue.Linq2Triggers.Core.TriggerBuilders.Abstractions.ITrigger;

namespace Laraue.EfCoreTriggers.SqlLiteTests.Unit
{
    [Collection(CollectionNames.Sqlite)]
    public class SqlLiteMigrationsModelDifferThreadSafetyTests
    {
        // Regression for #88: EF Core caches and shares IModel instances. The migration
        // differ used to convert trigger annotations to SQL by overwriting them on the
        // shared model via reflection. That both corrupted the cached model and made
        // concurrent diffs race over the same annotations collection.
        private static DynamicDbContext CreateTriggerContext()
        {
            var options = new ContextOptionsFactory<DynamicDbContext>().CreateDbContextOptions();
            return new DynamicDbContext(options, model => AddInsertTrigger(model.Entity<SourceEntity>()));
        }

        private static void AddInsertTrigger(EntityTypeBuilder<SourceEntity> entity) => entity
            .AfterInsert(trigger => trigger
                .Action(action => action
                    .Insert(inserted => new DestinationEntity { StringField = "1" })));

        [Fact]
        public void GetDifferences_DoesNotReplaceTriggerAnnotationsOnSharedModel()
        {
            var context = CreateTriggerContext();
            var model = context.GetService<IDesignTimeModel>().Model;
            var differ = context.GetService<IMigrationsModelDiffer>();
            var relationalModel = model.GetRelationalModel();

            var triggerAnnotations = model.GetEntityTypes()
                .SelectMany(e => e.GetAnnotations())
                .Where(a => a.Name.StartsWith(Constants.AnnotationKey))
                .Where(a => a.Value is ITrigger)
                .ToArray();

            Assert.NotEmpty(triggerAnnotations);

            // Exercise the whole diff path against the same cached model.
            differ.GetDifferences(null, relationalModel);
            differ.GetDifferences(relationalModel, null);

            // The model must be unchanged: annotations still hold ITrigger, not generated SQL.
            var after = model.GetEntityTypes()
                .SelectMany(e => e.GetAnnotations())
                .Where(a => a.Name.StartsWith(Constants.AnnotationKey))
                .ToArray();
            Assert.Equal(triggerAnnotations.Length, after.Length);
            Assert.All(after, a => Assert.IsAssignableFrom<ITrigger>(a.Value));
        }

        [Fact]
        public async Task GetDifferences_ConcurrentOnSharedModel_DoesNotThrow()
        {
            var context = CreateTriggerContext();
            var model = context.GetService<IDesignTimeModel>().Model;
            var differ = context.GetService<IMigrationsModelDiffer>();
            var relationalModel = model.GetRelationalModel();

            var errors = new ConcurrentBag<Exception>();

            await Task.WhenAll(Enumerable.Range(0, 32).Select(_ => Task.Run(() =>
            {
                for (var i = 0; i < 25; i++)
                {
                    try
                    {
                        differ.GetDifferences(relationalModel, relationalModel);
                    }
                    catch (Exception ex)
                    {
                        errors.Add(ex);
                    }
                }
            })));

            Assert.Empty(errors);
        }
    }
}
