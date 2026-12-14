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

        [Fact]
        public void SetNew_ShouldThrow_WhenTriggerIsAfter()
        {
            var trigger = new Trigger<SourceEntity, NewTableRef<SourceEntity>>(TriggerEvent.Insert, TriggerTime.After);

            var exception = Assert.Throws<InvalidOperationException>(() => trigger
                .Action(action => action.SetNew(tableRefs => new SourceEntity { IntValue = 1 })));

            Assert.Equal(
                "SetNew is available in BEFORE INSERT and BEFORE UPDATE triggers only, but the trigger is After Insert.",
                exception.Message);
        }

        [Fact]
        public void SetNew_ShouldThrow_WhenTriggerIsBeforeDelete()
        {
            var trigger = new Trigger<SourceEntity, OldTableRef<SourceEntity>>(TriggerEvent.Delete, TriggerTime.Before);

            var exception = Assert.Throws<InvalidOperationException>(() => trigger
                .Action(action => action.SetNew(tableRefs => new SourceEntity { IntValue = 1 })));

            Assert.Equal(
                "SetNew is available in BEFORE INSERT and BEFORE UPDATE triggers only, but the trigger is Before Delete.",
                exception.Message);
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
            // Not disposed: disposing DynamicDbContext deletes the database.
            var dbContext = new DynamicDbContext(
                _contextOptionsFactory.CreateDbContextOptions(),
                modelBuilder => setupTrigger(modelBuilder.Entity<SourceEntity>()));

            var entityType = dbContext.GetService<IDesignTimeModel>().Model.FindEntityType(typeof(SourceEntity))!;

            var trigger = Assert.Single(entityType.GetAnnotations()
                .Where(x => x.Name.StartsWith(Constants.AnnotationKey))
                .Select(x => x.Value)
                .OfType<ITrigger>());

            return dbContext.GetService<ITriggerVisitor>().GenerateCreateTriggerSql(trigger);
        }
    }
}
