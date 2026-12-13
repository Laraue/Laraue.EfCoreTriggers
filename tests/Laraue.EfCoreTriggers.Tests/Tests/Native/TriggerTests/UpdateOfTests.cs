using System;
using System.Linq;
using Laraue.EfCoreTriggers.Common.Extensions;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Xunit;
using Xunit.Categories;

namespace Laraue.EfCoreTriggers.Tests.Tests.Native.TriggerTests
{
    /// <summary>
    /// Triggers restricted to the specific columns: BeforeUpdateOf, AfterUpdateOf.
    /// Each test also updates a column out of the list and checks that the trigger body was not executed.
    /// </summary>
    [IntegrationTest]
    [Collection("IntegrationTests")]
    public abstract class UpdateOfTests : BaseTriggerTests
    {
        protected UpdateOfTests(IContextOptionsFactory<DynamicDbContext> contextOptionsFactory)
            : base(contextOptionsFactory)
        {
        }

        [Fact]
        public void UpdateOfTrigger_ShouldInsertDataInNewTable_WhenListedColumnUpdated()
        {
            Action<EntityTypeBuilder<SourceEntity>> builder = x =>
                x.AfterUpdateOf(entity => entity.StringField, trigger => trigger
                    .Action(action => action
                        .Insert(tableRefs => new DestinationEntity
                        {
                            StringField = tableRefs.New.StringField + tableRefs.Old.StringField + "x"
                        })));

            using var dbContext = CreateDbContext(builder);
            dbContext.Save(new SourceEntity { StringField = "ab", IntValue = 1 });

            dbContext.Update(x => x.SourceEntities, x => x.IntValue = 2);
            Assert.Empty(dbContext.DestinationEntities);

            dbContext.Update(x => x.SourceEntities, x => x.StringField = "dc");
            var saved = Assert.Single(dbContext.DestinationEntities);
            Assert.Equal("dcabx", saved.StringField);
        }

        [Fact]
        public void UpdateOfTrigger_ShouldExecuteAction_WhenAnyOfListedColumnsUpdated()
        {
            Action<EntityTypeBuilder<SourceEntity>> builder = x =>
                x.AfterUpdateOf(entity => new { entity.StringField, entity.IntValue }, trigger => trigger
                    .Action(action => action
                        .Insert(tableRefs => new DestinationEntity
                        {
                            StringField = tableRefs.New.StringField,
                            IntValue = tableRefs.New.IntValue
                        })));

            using var dbContext = CreateDbContext(builder);
            dbContext.Save(new SourceEntity { StringField = "ab", IntValue = 1, DecimalValue = 1 });

            dbContext.Update(x => x.SourceEntities, x => x.DecimalValue = 2);
            Assert.Empty(dbContext.DestinationEntities);

            dbContext.Update(x => x.SourceEntities, x => x.IntValue = 5);
            dbContext.Update(x => x.SourceEntities, x => x.StringField = "cd");

            var result = dbContext.DestinationEntities.OrderBy(x => x.Id).ToArray();
            Assert.Equal(2, result.Length);
            Assert.Equal("ab", result[0].StringField);
            Assert.Equal(5, result[0].IntValue);
            Assert.Equal("cd", result[1].StringField);
            Assert.Equal(5, result[1].IntValue);
        }

        [Fact]
        public void UpdateOfTrigger_ShouldExecuteActionOnce_WhenSeveralListedColumnsUpdated()
        {
            Action<EntityTypeBuilder<SourceEntity>> builder = x =>
                x.AfterUpdateOf(entity => new { entity.StringField, entity.IntValue }, trigger => trigger
                    .Action(action => action
                        .Insert(tableRefs => new DestinationEntity { IntValue = tableRefs.New.IntValue })));

            using var dbContext = CreateDbContext(builder);
            dbContext.Save(new SourceEntity { StringField = "ab", IntValue = 1 });

            dbContext.Update(x => x.SourceEntities, x =>
            {
                x.StringField = "cd";
                x.IntValue = 2;
            });

            var saved = Assert.Single(dbContext.DestinationEntities);
            Assert.Equal(2, saved.IntValue);
        }

        [Fact]
        public void UpdateOfTrigger_ShouldDeleteDataInNewTable_WhenListedColumnUpdated()
        {
            Action<EntityTypeBuilder<SourceEntity>> builder = x =>
                x.AfterUpdateOf(entity => entity.StringField, trigger => trigger
                    .Action(action => action
                        .Delete<DestinationEntity>((tableRefs, entities)
                            => entities.StringField == tableRefs.New.StringField + tableRefs.Old.StringField)));

            using var dbContext = CreateDbContext(builder);
            dbContext.Save(new DestinationEntity { StringField = "dcab" });
            dbContext.Save(new DestinationEntity { StringField = "abab" });
            dbContext.Save(new SourceEntity { StringField = "ab", IntValue = 1 });

            // The condition matches "abab", but the column is not in the list.
            dbContext.Update(x => x.SourceEntities, x => x.IntValue = 2);
            Assert.Equal(2, dbContext.DestinationEntities.Count());

            dbContext.Update(x => x.SourceEntities, x => x.StringField = "dc");
            var left = Assert.Single(dbContext.DestinationEntities);
            Assert.Equal("abab", left.StringField);
        }

        [Fact]
        public void UpdateOfTrigger_ShouldUpdateDataInNewTable_WhenListedColumnUpdated()
        {
            Action<EntityTypeBuilder<SourceEntity>> builder = x =>
                x.AfterUpdateOf(entity => entity.IntValue, trigger => trigger
                    .Action(action => action
                        .Update<DestinationEntity>(
                            (tableRefs, destinationEntities)
                                => destinationEntities.StringField == tableRefs.New.StringField,
                            (tableRefs, destinationEntities)
                                => new DestinationEntity
                                {
                                    IntValue = destinationEntities.IntValue + tableRefs.New.IntValue - tableRefs.Old.IntValue
                                })));

            using var dbContext = CreateDbContext(builder);
            dbContext.Save(new DestinationEntity { StringField = "abc", IntValue = 10 });
            dbContext.Save(new SourceEntity { StringField = "abc", IntValue = 2, BooleanValue = false });

            dbContext.Update(x => x.SourceEntities, x => x.BooleanValue = true);
            Assert.Equal(10, Assert.Single(dbContext.DestinationEntities).IntValue);

            dbContext.Update(x => x.SourceEntities, x => x.IntValue = 7);
            Assert.Equal(15, Assert.Single(dbContext.DestinationEntities).IntValue);
        }

        [Fact]
        public void UpdateOfTrigger_ShouldUpsertDataInNewTable_WhenListedColumnUpdated()
        {
            Action<EntityTypeBuilder<SourceEntity>> builder = x =>
                x.AfterUpdateOf(entity => entity.DecimalValue, trigger => trigger
                    .Action(action => action
                        .Upsert(
                            (tableRefs, entities)
                                => entities.UniqueIdentifier == tableRefs.New.IntValue,
                            tableRefs
                                => new DestinationEntity
                                {
                                    DecimalValue = tableRefs.New.DecimalValue - tableRefs.Old.DecimalValue,
                                    UniqueIdentifier = tableRefs.New.IntValue
                                },
                            (tableRefs, oldEntity)
                                => new DestinationEntity
                                {
                                    DecimalValue = oldEntity.DecimalValue + tableRefs.New.DecimalValue - tableRefs.Old.DecimalValue
                                })));

            using var dbContext = CreateDbContext(builder);
            dbContext.Save(new SourceEntity { IntValue = 1, DecimalValue = 10, StringField = "a" });

            dbContext.Update(x => x.SourceEntities, x => x.StringField = "b");
            Assert.Empty(dbContext.DestinationEntities);

            dbContext.Update(x => x.SourceEntities, x => x.DecimalValue = 15);
            var saved = Assert.Single(dbContext.DestinationEntities);
            Assert.Equal(5, saved.DecimalValue);
            Assert.Equal(1, saved.UniqueIdentifier);

            dbContext.Update(x => x.SourceEntities, x => x.DecimalValue = 18);
            saved = Assert.Single(dbContext.DestinationEntities);
            Assert.Equal(8, saved.DecimalValue);
        }

        [Fact]
        public void UpdateOfTrigger_ShouldInsertIfNotExistsDataInNewTable_WhenListedColumnUpdated()
        {
            Action<EntityTypeBuilder<SourceEntity>> builder = x =>
                x.AfterUpdateOf(entity => entity.DecimalValue, trigger => trigger
                    .Action(action => action
                        .InsertIfNotExists(
                            (tableRefs, entities)
                                => entities.UniqueIdentifier == tableRefs.New.IntValue,
                            tableRefs
                                => new DestinationEntity
                                {
                                    DecimalValue = tableRefs.New.DecimalValue,
                                    UniqueIdentifier = tableRefs.New.IntValue
                                })));

            using var dbContext = CreateDbContext(builder);
            dbContext.Save(new SourceEntity { IntValue = 1, DecimalValue = 10, StringField = "a" });

            dbContext.Update(x => x.SourceEntities, x => x.StringField = "b");
            Assert.Empty(dbContext.DestinationEntities);

            dbContext.Update(x => x.SourceEntities, x => x.DecimalValue = 15);
            dbContext.Update(x => x.SourceEntities, x => x.DecimalValue = 20);

            var saved = Assert.Single(dbContext.DestinationEntities);
            Assert.Equal(1, saved.UniqueIdentifier);
            Assert.Equal(15, saved.DecimalValue);
        }

        [Fact]
        public void UpdateOfTrigger_ShouldExecuteAction_OnlyWhenConditionIsPassed()
        {
            Action<EntityTypeBuilder<SourceEntity>> builder = x =>
                x.AfterUpdateOf(entity => entity.IntValue, trigger => trigger
                    .Action(action => action
                        .Condition(tableRefs => tableRefs.New.IntValue > 10)
                        .Insert(tableRefs => new DestinationEntity { IntValue = tableRefs.New.IntValue })));

            using var dbContext = CreateDbContext(builder);
            dbContext.Save(new SourceEntity { IntValue = 1 });

            dbContext.Update(x => x.SourceEntities, x => x.IntValue = 5);
            Assert.Empty(dbContext.DestinationEntities);

            dbContext.Update(x => x.SourceEntities, x => x.IntValue = 12);
            var saved = Assert.Single(dbContext.DestinationEntities);
            Assert.Equal(12, saved.IntValue);
        }

        [Fact]
        public void UpdateOfTrigger_ShouldExecuteActionSequence()
        {
            Action<EntityTypeBuilder<SourceEntity>> builder = x =>
                x.AfterUpdateOf(entity => entity.StringField, trigger => trigger
                    .Action(action => action
                        .Insert(tableRefs => new DestinationEntity
                        {
                            StringField = tableRefs.New.StringField + "Bob"
                        }))
                    .Action(action => action
                        .Insert(tableRefs => new DestinationEntity
                        {
                            StringField = tableRefs.New.StringField + "John"
                        })));

            using var dbContext = CreateDbContext(builder);
            dbContext.Save(new SourceEntity { StringField = "Bye, ", IntValue = 1 });

            dbContext.Update(x => x.SourceEntities, x => x.IntValue = 2);
            Assert.Empty(dbContext.DestinationEntities);

            dbContext.Update(x => x.SourceEntities, x => x.StringField = "Hi, ");
            var result = dbContext.DestinationEntities.OrderBy(x => x.Id).ToArray();
            Assert.Equal(2, result.Length);
            Assert.Equal("Hi, Bob", result[0].StringField);
            Assert.Equal("Hi, John", result[1].StringField);
        }

        [Fact]
        public void UpdateOfTrigger_ShouldWorkAlongWithPlainUpdateTrigger()
        {
            Action<EntityTypeBuilder<SourceEntity>> builder = x => x
                .AfterUpdate(trigger => trigger
                    .Action(action => action
                        .Insert(tableRefs => new DestinationEntity { StringField = "any" })))
                .AfterUpdateOf(entity => entity.StringField, trigger => trigger
                    .Action(action => action
                        .Insert(tableRefs => new DestinationEntity { StringField = "of" })));

            using var dbContext = CreateDbContext(builder);
            dbContext.Save(new SourceEntity { StringField = "a", IntValue = 1 });

            dbContext.Update(x => x.SourceEntities, x => x.IntValue = 2);
            Assert.Equal(new[] { "any" }, GetDestinationStrings(dbContext));

            dbContext.Update(x => x.SourceEntities, x => x.StringField = "b");
            Assert.Equal(new[] { "any", "any", "of" }, GetDestinationStrings(dbContext));
        }

        [Fact]
        public void UpdateOfTriggers_ShouldWorkTogether_WhenRestrictedToDifferentColumns()
        {
            Action<EntityTypeBuilder<SourceEntity>> builder = x => x
                .AfterUpdateOf(entity => entity.StringField, trigger => trigger
                    .Action(action => action
                        .Insert(tableRefs => new DestinationEntity { StringField = "string" })))
                .AfterUpdateOf(entity => entity.IntValue, trigger => trigger
                    .Action(action => action
                        .Insert(tableRefs => new DestinationEntity { StringField = "int" })));

            using var dbContext = CreateDbContext(builder);
            dbContext.Save(new SourceEntity { StringField = "a", IntValue = 1, BooleanValue = false });

            dbContext.Update(x => x.SourceEntities, x => x.BooleanValue = true);
            Assert.Empty(dbContext.DestinationEntities);

            dbContext.Update(x => x.SourceEntities, x => x.IntValue = 2);
            Assert.Equal(new[] { "int" }, GetDestinationStrings(dbContext));

            dbContext.Update(x => x.SourceEntities, x => x.StringField = "b");
            Assert.Equal(new[] { "int", "string" }, GetDestinationStrings(dbContext));
        }

        [Fact]
        public virtual void BeforeUpdateOfTrigger_ShouldInsertDataInNewTable_WhenListedColumnUpdated()
        {
            Action<EntityTypeBuilder<SourceEntity>> builder = x =>
                x.BeforeUpdateOf(entity => entity.StringField, trigger => trigger
                    .Action(action => action
                        .Insert(tableRefs => new DestinationEntity
                        {
                            StringField = tableRefs.New.StringField + tableRefs.Old.StringField
                        })));

            using var dbContext = CreateDbContext(builder);
            dbContext.Save(new SourceEntity { StringField = "ab", IntValue = 1 });

            dbContext.Update(x => x.SourceEntities, x => x.IntValue = 2);
            Assert.Empty(dbContext.DestinationEntities);

            dbContext.Update(x => x.SourceEntities, x => x.StringField = "dc");
            var saved = Assert.Single(dbContext.DestinationEntities);
            Assert.Equal("dcab", saved.StringField);

            var source = Assert.Single(dbContext.SourceEntities);
            Assert.Equal("dc", source.StringField);
        }

        /// <summary>
        /// Sorted by value: the order of the triggers on the same event differs between databases.
        /// </summary>
        private static string[] GetDestinationStrings(DynamicDbContext dbContext)
        {
            return dbContext.DestinationEntities
                .OrderBy(x => x.StringField)
                .Select(x => x.StringField)
                .ToArray();
        }
    }
}
