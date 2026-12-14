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
    /// The else-branch of a condition is performed when the condition is not passed.
    /// </summary>
    [IntegrationTest]
    [Collection("IntegrationTests")]
    public abstract class ElseTests : BaseTriggerTests
    {
        protected ElseTests(IContextOptionsFactory<DynamicDbContext> contextOptionsFactory)
            : base(contextOptionsFactory)
        {
        }

        [Fact]
        public void ElseTrigger_ShouldPerformOnlyOneBranch_ForEachRow()
        {
            Action<EntityTypeBuilder<SourceEntity>> builder = x =>
                x.AfterInsert(trigger => trigger
                    .Action(action => action
                        .Condition(tableRefs => tableRefs.New.IntValue > 10)
                        .Insert(tableRefs => new DestinationEntity { IntValue = 1 })
                        .Insert(tableRefs => new DestinationEntity { IntValue = 2 })
                        .Else()
                        .Insert(tableRefs => new DestinationEntity { IntValue = 3 })
                        .Insert(tableRefs => new DestinationEntity { IntValue = 4 })));

            using var dbContext = CreateDbContext(builder);

            dbContext.Save(new SourceEntity { IntValue = 20 });

            Assert.Equal(new[] { 1, 2 }, dbContext.DestinationEntities.Select(y => y.IntValue!.Value).OrderBy(y => y));

            dbContext.Save(new SourceEntity { IntValue = 5 });

            Assert.Equal(new[] { 1, 2, 3, 4 }, dbContext.DestinationEntities.Select(y => y.IntValue!.Value).OrderBy(y => y));
        }

        [Fact]
        public void ElseTrigger_ShouldNotAffectNextBlock_WhenConditionFollowsElseBranch()
        {
            Action<EntityTypeBuilder<SourceEntity>> builder = x =>
                x.AfterInsert(trigger => trigger
                    .Action(action => action
                        .Condition(tableRefs => tableRefs.New.IntValue > 10)
                        .Insert(tableRefs => new DestinationEntity { IntValue = 1 })
                        .Else()
                        .Insert(tableRefs => new DestinationEntity { IntValue = 2 })
                        .Condition(tableRefs => tableRefs.New.IntValue > 100)
                        .Insert(tableRefs => new DestinationEntity { IntValue = 3 })));

            using var dbContext = CreateDbContext(builder);

            dbContext.Save(new SourceEntity { IntValue = 5 });
            dbContext.Save(new SourceEntity { IntValue = 50 });
            dbContext.Save(new SourceEntity { IntValue = 500 });

            Assert.Equal(new[] { 1, 1, 2, 3 }, dbContext.DestinationEntities.Select(y => y.IntValue!.Value).OrderBy(y => y));
        }

        [Fact]
        public virtual void ElseTrigger_ShouldSetNewInBothBranches_WhenBeforeInsert()
        {
            Action<EntityTypeBuilder<SourceEntity>> builder = x =>
                x.BeforeInsert(trigger => trigger
                    .Action(action => action
                        .Condition(tableRefs => tableRefs.New.IntValue > 10)
                        .SetNew(tableRefs => new SourceEntity { StringField = "big" })
                        .Else()
                        .SetNew(tableRefs => new SourceEntity { StringField = "small" })));

            using var dbContext = CreateDbContext(builder);

            dbContext.Save(new SourceEntity { IntValue = 20, StringField = "none" });
            dbContext.Save(new SourceEntity { IntValue = 5, StringField = "none" });

            Assert.Equal(
                new[] { "big", "small" },
                dbContext.SourceEntities.OrderByDescending(y => y.IntValue).Select(y => y.StringField));
        }
    }
}
