using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Laraue.EfCoreTriggers.Common.Extensions;
using Laraue.EfCoreTriggers.Tests;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Xunit;

namespace Laraue.EfCoreTriggers.PostgreSqlTests.Unit
{
    [Collection(CollectionNames.PostgreSql)]
    public class PostgreSqlMigrationsModelDifferTests
    {
        [Fact]
        public void HasDifferences_IsTrue_WhenOnlyATriggerWasAdded()
        {
            var withoutTrigger = CreateContext(_ => { });
            var withTrigger = CreateContext(AddInsertTrigger);
            var differ = withTrigger.GetService<IMigrationsModelDiffer>();

            Assert.NotEmpty(differ.GetDifferences(withoutTrigger.GetRelationalModel(), withTrigger.GetRelationalModel()));
            Assert.True(differ.HasDifferences(withoutTrigger.GetRelationalModel(), withTrigger.GetRelationalModel()));
        }

        [Fact]
        public void HasDifferences_IsTrue_WhenOnlyATriggerWasRemoved()
        {
            var withTrigger = CreateContext(AddInsertTrigger);
            var withoutTrigger = CreateContext(_ => { });
            var differ = withoutTrigger.GetService<IMigrationsModelDiffer>();

            Assert.NotEmpty(differ.GetDifferences(withTrigger.GetRelationalModel(), withoutTrigger.GetRelationalModel()));
            Assert.True(differ.HasDifferences(withTrigger.GetRelationalModel(), withoutTrigger.GetRelationalModel()));
        }

        [Fact]
        public void HasDifferences_IsFalse_WhenTheTriggersAreTheSame()
        {
            var first = CreateContext(AddInsertTrigger);
            var second = CreateContext(AddInsertTrigger);
            var differ = second.GetService<IMigrationsModelDiffer>();

            Assert.Empty(differ.GetDifferences(first.GetRelationalModel(), second.GetRelationalModel()));
            Assert.False(differ.HasDifferences(first.GetRelationalModel(), second.GetRelationalModel()));
        }

        [Fact]
        public void HasDifferences_IsFalse_WhenTheUpdateOfTriggersAreTheSame()
        {
            var first = CreateContext(entity => AddUpdateOfTrigger(entity, x => new { x.StringField, x.IntValue }));
            var second = CreateContext(entity => AddUpdateOfTrigger(entity, x => new { x.StringField, x.IntValue }));
            var differ = second.GetService<IMigrationsModelDiffer>();

            Assert.False(differ.HasDifferences(first.GetRelationalModel(), second.GetRelationalModel()));
        }

        [Fact]
        public void HasDifferences_IsTrue_WhenTheUpdateOfMembersChanged()
        {
            var first = CreateContext(entity => AddUpdateOfTrigger(entity, x => x.StringField));
            var second = CreateContext(entity => AddUpdateOfTrigger(entity, x => new { x.StringField, x.IntValue }));
            var differ = second.GetService<IMigrationsModelDiffer>();

            Assert.True(differ.HasDifferences(first.GetRelationalModel(), second.GetRelationalModel()));
        }

        [Fact]
        public void HasDifferences_IsTrue_WhenThePlainUpdateTriggerBecameUpdateOf()
        {
            var first = CreateContext(entity => entity
                .AfterUpdate(trigger => trigger
                    .Action(action => action
                        .Insert(refs => new DestinationEntity { StringField = refs.New.StringField }))));
            var second = CreateContext(entity => AddUpdateOfTrigger(entity, x => x.StringField));
            var differ = second.GetService<IMigrationsModelDiffer>();

            Assert.True(differ.HasDifferences(first.GetRelationalModel(), second.GetRelationalModel()));
        }

        [Fact]
        public void GetDifferences_DoesNotThrow_WhenTheSameModelIsDiffedConcurrently()
        {
            // EF Core caches one model per context type, so parallel CreateTables() calls diff the same model.
            // The first diff converts the trigger annotations to SQL, all threads race on that conversion.
            const int triggersCount = 20;
            const int threadsCount = 8;

            for (var round = 0; round < 20; round++)
            {
                var context = CreateContext(entity =>
                {
                    for (var i = 0; i < triggersCount; i++)
                    {
                        var name = $"trigger_{i}";
                        entity.AfterInsert(trigger => trigger
                            .SetTriggerName(name)
                            .Action(action => action
                                .Insert(inserted => new DestinationEntity { StringField = "12" })));
                    }
                });
                var model = context.GetRelationalModel();
                var differ = context.GetService<IMigrationsModelDiffer>();

                using var barrier = new Barrier(threadsCount);
                var diffs = Enumerable.Range(0, threadsCount)
                    .Select(_ => Task.Factory.StartNew(() =>
                    {
                        barrier.SignalAndWait();
                        return differ.GetDifferences(null, model);
                    }, TaskCreationOptions.LongRunning))
                    .ToArray();

                Task.WaitAll(diffs);

                Assert.All(diffs, diff => Assert.Equal(triggersCount, diff.Result.OfType<SqlOperation>().Count()));
            }
        }

        private static void AddUpdateOfTrigger(
            EntityTypeBuilder<SourceEntity> entity,
            Expression<Func<SourceEntity, object>> members) => entity
            .AfterUpdateOf(members, trigger => trigger
                .Action(action => action
                    .Insert(refs => new DestinationEntity { StringField = refs.New.StringField })));

        private static void AddInsertTrigger(EntityTypeBuilder<SourceEntity> entity) => entity
            .AfterInsert(trigger => trigger
                .Action(action => action
                    .Insert(inserted => new DestinationEntity { StringField = "12" })));

        private static DynamicDbContext CreateContext(Action<EntityTypeBuilder<SourceEntity>> setupTrigger)
        {
            var options = new ContextOptionsFactory<DynamicDbContext>().CreateDbContextOptions();

            return new DynamicDbContext(options, modelBuilder => setupTrigger(modelBuilder.Entity<SourceEntity>()));
        }
    }

    internal static class DbContextRelationalModelExtensions
    {
        public static IRelationalModel GetRelationalModel(this DbContext context) =>
            context.GetService<IDesignTimeModel>().Model.GetRelationalModel();
    }
}
