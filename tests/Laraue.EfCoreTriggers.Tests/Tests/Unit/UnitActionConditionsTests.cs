using System;
using System.Linq;
using Laraue.EfCoreTriggers.Common.Extensions;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Laraue.Linq2Triggers.Core;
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
    /// SQL generated for the actions with their own conditions.
    /// Each scenario is described once, every provider defines the SQL expected for it.
    /// </summary>
    [UnitTest]
    public abstract class UnitActionConditionsTests
    {
        private readonly IContextOptionsFactory<DynamicDbContext> _contextOptionsFactory;

        protected UnitActionConditionsTests(IContextOptionsFactory<DynamicDbContext> contextOptionsFactory)
        {
            _contextOptionsFactory = contextOptionsFactory;
        }

        protected abstract string ExpectedSeparateConditionsSql { get; }

        /// <summary>
        /// Each condition must guard only the action after it, not all the actions of the group.
        /// </summary>
        [Fact]
        public void AfterInsert_ShouldGuardEachActionWithOwnCondition()
        {
            var sql = GenerateSql(entity => entity
                .AfterInsert(trigger => trigger
                    .Action(action => action
                        .Condition(tableRefs => tableRefs.New.IntValue > 10)
                        .Insert(tableRefs => new DestinationEntity { IntValue = 1 })
                        .Condition(tableRefs => tableRefs.New.IntValue < 5)
                        .Insert(tableRefs => new DestinationEntity { IntValue = 2 }))));

            Assert.Equal(ExpectedSeparateConditionsSql, sql);
        }

        protected abstract string ExpectedSeveralConditionsOneActionSql { get; }

        /// <summary>
        /// Conditions before the first action are still combined by AND.
        /// </summary>
        [Fact]
        public void AfterInsert_ShouldCombineConditions_WhenTheyPrecedeTheAction()
        {
            var sql = GenerateSql(entity => entity
                .AfterInsert(trigger => trigger
                    .Action(action => action
                        .Condition(tableRefs => tableRefs.New.IntValue > 10)
                        .Condition(tableRefs => tableRefs.New.IntValue < 20)
                        .Insert(tableRefs => new DestinationEntity { IntValue = 1 }))));

            Assert.Equal(ExpectedSeveralConditionsOneActionSql, sql);
        }

        protected abstract string ExpectedOneConditionSeveralActionsSql { get; }

        /// <summary>
        /// The condition guards all the actions after it.
        /// </summary>
        [Fact]
        public void AfterInsert_ShouldGuardSeveralActionsWithOneCondition()
        {
            var sql = GenerateSql(entity => entity
                .AfterInsert(trigger => trigger
                    .Action(action => action
                        .Condition(tableRefs => tableRefs.New.IntValue > 10)
                        .Insert(tableRefs => new DestinationEntity { IntValue = 1 })
                        .Insert(tableRefs => new DestinationEntity { IntValue = 2 }))));

            Assert.Equal(ExpectedOneConditionSeveralActionsSql, sql);
        }

        private string GenerateSql(Action<EntityTypeBuilder<SourceEntity>> setupTrigger)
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

            return dbContext.GetService<ITriggerVisitor>().GenerateCreateTriggerSql(trigger);
        }
    }
}
