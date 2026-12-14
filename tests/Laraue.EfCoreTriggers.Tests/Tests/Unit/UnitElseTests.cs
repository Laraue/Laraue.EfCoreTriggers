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
    /// SQL generated for the else-branch of a condition.
    /// Each scenario is described once, every provider defines the SQL expected for it.
    /// </summary>
    [UnitTest]
    public abstract class UnitElseTests
    {
        private readonly IContextOptionsFactory<DynamicDbContext> _contextOptionsFactory;

        protected UnitElseTests(IContextOptionsFactory<DynamicDbContext> contextOptionsFactory)
        {
            _contextOptionsFactory = contextOptionsFactory;
        }

        protected abstract string ExpectedElseSql { get; }

        [Fact]
        public void AfterInsert_ShouldGenerateElseBranch()
        {
            var sql = GenerateSql(entity => entity
                .AfterInsert(trigger => trigger
                    .Action(action => action
                        .Condition(tableRefs => tableRefs.New.IntValue > 10)
                        .Insert(tableRefs => new DestinationEntity { IntValue = 1 })
                        .Else()
                        .Insert(tableRefs => new DestinationEntity { IntValue = 2 }))));

            Assert.Equal(ExpectedElseSql, sql);
        }

        protected abstract string ExpectedElseFollowedByConditionSql { get; }

        /// <summary>
        /// Both branches have several actions, a condition after the else-branch starts a new block.
        /// </summary>
        [Fact]
        public void AfterInsert_ShouldStartNewBlock_WhenConditionFollowsElseBranch()
        {
            var sql = GenerateSql(entity => entity
                .AfterInsert(trigger => trigger
                    .Action(action => action
                        .Condition(tableRefs => tableRefs.New.IntValue > 10)
                        .Insert(tableRefs => new DestinationEntity { IntValue = 1 })
                        .Insert(tableRefs => new DestinationEntity { IntValue = 2 })
                        .Else()
                        .Insert(tableRefs => new DestinationEntity { IntValue = 3 })
                        .Insert(tableRefs => new DestinationEntity { IntValue = 4 })
                        .Condition(tableRefs => tableRefs.New.IntValue < 5)
                        .Insert(tableRefs => new DestinationEntity { IntValue = 5 }))));

            Assert.Equal(ExpectedElseFollowedByConditionSql, sql);
        }

        /// <summary>
        /// Null when the provider can't set values of the NEW row, then the generation should throw.
        /// </summary>
        protected abstract string ExpectedSetNewInElseSql { get; }

        /// <summary>
        /// SetNew stays available in both branches of a BEFORE trigger.
        /// </summary>
        [Fact]
        public void BeforeInsert_ShouldGenerateSetNew_InBothBranches()
        {
            string Generate() => GenerateSql(entity => entity
                .BeforeInsert(trigger => trigger
                    .Action(action => action
                        .Condition(tableRefs => tableRefs.New.IntValue > 10)
                        .SetNew(tableRefs => new SourceEntity { IntValue = 10 })
                        .Else()
                        .SetNew(tableRefs => new SourceEntity { IntValue = 0 }))));

            if (ExpectedSetNewInElseSql is null)
            {
                Assert.Throws<NotSupportedException>(Generate);
                return;
            }

            Assert.Equal(ExpectedSetNewInElseSql, Generate());
        }

        /// <summary>
        /// The type does not allow the else-branch without a condition, but it does not see
        /// that no action precedes it.
        /// </summary>
        [Fact]
        public void Else_ShouldThrow_WhenNoActionPrecedesIt()
        {
            var exception = Assert.Throws<InvalidOperationException>(() => GenerateSql(entity => entity
                .AfterInsert(trigger => trigger
                    .Action(action => action
                        .Condition(tableRefs => tableRefs.New.IntValue > 10)
                        .Else()
                        .Insert(tableRefs => new DestinationEntity { IntValue = 2 })))));

            Assert.Equal("Else should follow a condition and at least one action guarded by it.", exception.Message);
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
