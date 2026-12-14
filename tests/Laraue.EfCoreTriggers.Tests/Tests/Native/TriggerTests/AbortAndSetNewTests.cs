using System;
using System.Linq;
using Laraue.EfCoreTriggers.Common.Extensions;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Xunit;
using Xunit.Categories;

namespace Laraue.EfCoreTriggers.Tests.Tests.Native.TriggerTests
{
    /// <summary>
    /// Abort raises an error in the trigger, SetNew changes the row inserted or updated in a BEFORE trigger.
    /// </summary>
    [IntegrationTest]
    [Collection("IntegrationTests")]
    public abstract class AbortAndSetNewTests : BaseTriggerTests
    {
        protected AbortAndSetNewTests(IContextOptionsFactory<DynamicDbContext> contextOptionsFactory)
            : base(contextOptionsFactory)
        {
        }

        [Fact]
        public void AbortTrigger_ShouldRollbackInsert_WhenConditionIsPassed()
        {
            Action<EntityTypeBuilder<SourceEntity>> builder = x =>
                x.AfterInsert(trigger => trigger
                    .Action(action => action
                        .Condition(tableRefs => tableRefs.New.IntValue < 0)
                        .Abort("Negative values are not allowed")));

            using var dbContext = CreateDbContext(builder);

            dbContext.Save(new SourceEntity { IntValue = 5 });

            var exception = Assert.Throws<DbUpdateException>(() => dbContext.Save(new SourceEntity { IntValue = -1 }));
            dbContext.ChangeTracker.Clear();

            // The driver wraps the message, so it can't be compared as a whole.
            Assert.Contains("Negative values are not allowed", exception.InnerException!.Message);
            Assert.Equal(new[] { 5 }, dbContext.SourceEntities.Select(y => y.IntValue));
        }

        [Fact]
        public void AbortTrigger_ShouldRollbackUpdate_WhenConditionIsPassed()
        {
            Action<EntityTypeBuilder<SourceEntity>> builder = x =>
                x.AfterUpdate(trigger => trigger
                    .Action(action => action
                        .Condition(tableRefs => tableRefs.New.IntValue < tableRefs.Old.IntValue)
                        .Abort("Value can't decrease")));

            using var dbContext = CreateDbContext(builder);

            dbContext.Save(new SourceEntity { IntValue = 5 });

            dbContext.Update(x => x.SourceEntities, x => x.IntValue = 7);
            Assert.Equal(7, Assert.Single(dbContext.SourceEntities).IntValue);

            var exception = Assert.Throws<DbUpdateException>(
                () => dbContext.Update(x => x.SourceEntities, x => x.IntValue = 3));
            dbContext.ChangeTracker.Clear();

            Assert.Contains("Value can't decrease", exception.InnerException!.Message);
            Assert.Equal(7, Assert.Single(dbContext.SourceEntities).IntValue);
        }

        [Fact]
        public virtual void SetNewTrigger_ShouldChangeInsertedRow_WhenBeforeInsert()
        {
            Action<EntityTypeBuilder<SourceEntity>> builder = x =>
                x.BeforeInsert(trigger => trigger
                    .Action(action => action
                        .SetNew(tableRefs => new SourceEntity
                        {
                            IntValue = tableRefs.New.IntValue + 100,
                            StringField = "set by trigger",
                        })));

            using var dbContext = CreateDbContext(builder);

            dbContext.Save(new SourceEntity { IntValue = 1, StringField = "original" });

            var saved = Assert.Single(dbContext.SourceEntities);
            Assert.Equal(101, saved.IntValue);
            Assert.Equal("set by trigger", saved.StringField);
        }

        [Fact]
        public virtual void SetNewTrigger_ShouldChangeUpdatedRow_WhenBeforeUpdate()
        {
            Action<EntityTypeBuilder<SourceEntity>> builder = x =>
                x.BeforeUpdate(trigger => trigger
                    .Action(action => action
                        .SetNew(tableRefs => new SourceEntity { IntValue = tableRefs.Old.IntValue + 1 })));

            using var dbContext = CreateDbContext(builder);

            dbContext.Save(new SourceEntity { IntValue = 10, StringField = "a" });

            dbContext.Update(x => x.SourceEntities, x => x.StringField = "b");

            var saved = Assert.Single(dbContext.SourceEntities);
            Assert.Equal("b", saved.StringField);
            Assert.Equal(11, saved.IntValue);
        }
    }
}
