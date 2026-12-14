using System;
using System.Linq;
using Laraue.EfCoreTriggers.Common.Extensions;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Laraue.Linq2Triggers.Core;
using Laraue.Linq2Triggers.Core.TriggerBuilders;
using Laraue.Linq2Triggers.Core.TriggerBuilders.TableRefs;
using Laraue.Linq2Triggers.Core.Visitors.TriggerVisitors;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Xunit;
using Xunit.Categories;
using ITrigger = Laraue.Linq2Triggers.Core.TriggerBuilders.Abstractions.ITrigger;

namespace Laraue.EfCoreTriggers.Tests.Tests.Unit
{
    /// <summary>
    /// SQL generated for the Abort and SetNew actions.
    /// Each scenario is described once, every provider defines the SQL expected for it.
    /// </summary>
    [UnitTest]
    public abstract class UnitAbortAndSetNewTests
    {
        private readonly IContextOptionsFactory<DynamicDbContext> _contextOptionsFactory;

        protected UnitAbortAndSetNewTests(IContextOptionsFactory<DynamicDbContext> contextOptionsFactory)
        {
            _contextOptionsFactory = contextOptionsFactory;
        }

        protected abstract string ExpectedAbortSql { get; }

        /// <summary>
        /// The message has an apostrophe to check that it is escaped.
        /// </summary>
        [Fact]
        public void Abort_ShouldGenerateSql_WhenConditionPassed()
        {
            var sql = GenerateSql(entity => entity
                .AfterUpdate(trigger => trigger
                    .Action(action => action
                        .Condition(tableRefs => tableRefs.New.IntValue < tableRefs.Old.IntValue)
                        .Abort("Value can't decrease"))));

            Assert.Equal(ExpectedAbortSql, sql);
        }

        /// <summary>
        /// Null when the provider can't set values of the NEW row, then the generation should throw.
        /// </summary>
        protected abstract string ExpectedSetNewOnInsertSql { get; }

        [Fact]
        public void SetNew_ShouldGenerateSql_WhenBeforeInsert()
        {
            string Generate() => GenerateSql(entity => entity
                .BeforeInsert(trigger => trigger
                    .Action(action => action
                        .SetNew(tableRefs => new SourceEntity
                        {
                            IntValue = tableRefs.New.IntValue + 1,
                            StringField = "set",
                        }))));

            if (ExpectedSetNewOnInsertSql is null)
            {
                Assert.Throws<NotSupportedException>(Generate);
                return;
            }

            Assert.Equal(ExpectedSetNewOnInsertSql, Generate());
        }

        protected abstract string ExpectedSetNewOnUpdateSql { get; }

        [Fact]
        public void SetNew_ShouldGenerateSql_WhenBeforeUpdateAndConditionPassed()
        {
            string Generate() => GenerateSql(entity => entity
                .BeforeUpdate(trigger => trigger
                    .Action(action => action
                        .Condition(tableRefs => tableRefs.New.IntValue == tableRefs.Old.IntValue)
                        .SetNew(tableRefs => new SourceEntity { IntValue = tableRefs.Old.IntValue + 1 }))));

            if (ExpectedSetNewOnUpdateSql is null)
            {
                Assert.Throws<NotSupportedException>(Generate);
                return;
            }

            Assert.Equal(ExpectedSetNewOnUpdateSql, Generate());
        }

        /// <summary>
        /// A callback written for the base trigger type is accepted by the triggers of any time.
        /// </summary>
        [Fact]
        public void SharedCallback_ShouldBeAccepted_ByBeforeAndAfterTriggers()
        {
            Action<Trigger<SourceEntity, NewTableRef<SourceEntity>>> shared = trigger => trigger
                .Action(action => action
                    .Insert(tableRefs => new DestinationEntity { IntValue = tableRefs.New.IntValue }));

            var before = GetTrigger(entity => entity.BeforeInsert(shared));
            var after = GetTrigger(entity => entity.AfterInsert(shared));

            Assert.IsType<BeforeTrigger<SourceEntity, NewTableRef<SourceEntity>>>(before);
            Assert.Equal(TriggerTime.Before, before.TriggerTime);
            Assert.IsType<AfterTrigger<SourceEntity, NewTableRef<SourceEntity>>>(after);
            Assert.Equal(TriggerTime.After, after.TriggerTime);
        }

        /// <summary>
        /// SetNew stays available after the methods that return the trigger or the group.
        /// </summary>
        [Fact]
        public void BeforeTrigger_ShouldKeepSetNewAvailable_AfterSetTriggerNameAndCondition()
        {
            var trigger = GetTrigger(entity => entity
                .BeforeUpdate(trigger => trigger
                    .SetTriggerName("Custom")
                    .Action(action => action
                        .Condition(tableRefs => tableRefs.New.IntValue > 0)
                        .Insert(tableRefs => new DestinationEntity { IntValue = 1 })
                        .Abort("never")
                        .SetNew(tableRefs => new SourceEntity { IntValue = 2 }))));

            Assert.Equal("LC_TRIGGER_Custom", trigger.Name);
            Assert.IsType<BeforeTrigger<SourceEntity, OldAndNewTableRefs<SourceEntity>>>(trigger);
        }

        [Fact]
        public void SetNew_ShouldThrow_WhenExpressionIsNotObjectInitializer()
        {
            string Generate() => GenerateSql(entity => entity
                .BeforeInsert(trigger => trigger
                    .Action(action => action
                        .SetNew(tableRefs => tableRefs.New))));

            // Providers without SetNew support throw before the expression is checked.
            if (ExpectedSetNewOnInsertSql is null)
            {
                Assert.Throws<NotSupportedException>(Generate);
                return;
            }

            var exception = Assert.Throws<ArgumentException>(Generate);

            Assert.Equal(
                "Expression should be an object initializer, e.g. refs => new Entity { Value = 1 }.",
                exception.Message);
        }

        private string GenerateSql(Action<EntityTypeBuilder<SourceEntity>> setupTrigger)
        {
            var (dbContext, trigger) = BuildTrigger(setupTrigger);

            return dbContext.GetService<ITriggerVisitor>().GenerateCreateTriggerSql(trigger);
        }

        private ITrigger GetTrigger(Action<EntityTypeBuilder<SourceEntity>> setupTrigger)
        {
            return BuildTrigger(setupTrigger).Trigger;
        }

        private (DynamicDbContext DbContext, ITrigger Trigger) BuildTrigger(
            Action<EntityTypeBuilder<SourceEntity>> setupTrigger)
        {
            // Not disposed: disposing DynamicDbContext deletes the database.
            var dbContext = new DynamicDbContext(
                _contextOptionsFactory.CreateDbContextOptions(),
                modelBuilder => setupTrigger(modelBuilder.Entity<SourceEntity>()));

            // EF Core 5 has no IDesignTimeModel, the model keeps the trigger annotations.
            var entityType = dbContext.Model.FindEntityType(typeof(SourceEntity).FullName!)!;

            var trigger = Assert.Single(entityType.GetAnnotations()
                .Where(x => x.Name.StartsWith(Constants.AnnotationKey))
                .Select(x => x.Value)
                .OfType<ITrigger>());

            return (dbContext, trigger);
        }
    }
}
