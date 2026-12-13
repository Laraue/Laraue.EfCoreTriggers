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
    /// SQL generated for the triggers configured via BeforeUpdateOf / AfterUpdateOf.
    /// Each scenario is described once, every provider defines the SQL expected for it.
    /// </summary>
    [UnitTest]
    public abstract class UnitUpdateOfTriggerTests
    {
        private readonly IContextOptionsFactory<DynamicDbContext> _contextOptionsFactory;

        protected UnitUpdateOfTriggerTests(IContextOptionsFactory<DynamicDbContext> contextOptionsFactory)
        {
            _contextOptionsFactory = contextOptionsFactory;
        }

        protected abstract string ExpectedAfterUpdateOfOneColumnSql { get; }

        [Fact]
        public void AfterUpdateOf_ShouldGenerateSql_WhenOneColumnPassed()
        {
            var sql = GenerateSql(entity => entity
                .AfterUpdateOf(x => x.StringField, trigger => trigger
                    .Action(action => action
                        .Insert(tableRefs => new DestinationEntity { StringField = tableRefs.New.StringField }))));

            Assert.Equal(ExpectedAfterUpdateOfOneColumnSql, sql);
        }

        protected abstract string ExpectedAfterUpdateOfSeveralColumnsSql { get; }

        [Fact]
        public void AfterUpdateOf_ShouldGenerateSql_WhenSeveralColumnsPassed()
        {
            var sql = GenerateSql(entity => entity
                .AfterUpdateOf(x => new { x.StringField, x.IntValue }, trigger => trigger
                    .Action(action => action
                        .Insert(tableRefs => new DestinationEntity { StringField = tableRefs.New.StringField }))));

            Assert.Equal(ExpectedAfterUpdateOfSeveralColumnsSql, sql);
        }

        protected abstract string ExpectedAfterUpdateOfSeveralActionsSql { get; }

        [Fact]
        public void AfterUpdateOf_ShouldGenerateSql_WhenSeveralActionsPassed()
        {
            var sql = GenerateSql(entity => entity
                .AfterUpdateOf(x => x.IntValue, trigger => trigger
                    .Action(action => action
                        .Condition(tableRefs => tableRefs.New.IntValue > 10)
                        .Insert(tableRefs => new DestinationEntity { IntValue = tableRefs.New.IntValue }))
                    .Action(action => action
                        .Insert(tableRefs => new DestinationEntity { IntValue = tableRefs.Old.IntValue }))));

            Assert.Equal(ExpectedAfterUpdateOfSeveralActionsSql, sql);
        }

        /// <summary>
        /// Null when the provider has no BEFORE triggers, then the generation should throw.
        /// </summary>
        protected abstract string ExpectedBeforeUpdateOfSql { get; }

        [Fact]
        public void BeforeUpdateOf_ShouldGenerateSql_WhenProviderSupportsBeforeTriggers()
        {
            string GenerateBeforeUpdateOfSql() => GenerateSql(entity => entity
                .BeforeUpdateOf(x => x.StringField, trigger => trigger
                    .Action(action => action
                        .Insert(tableRefs => new DestinationEntity { StringField = tableRefs.Old.StringField }))));

            if (ExpectedBeforeUpdateOfSql is null)
            {
                Assert.Throws<NotSupportedException>(GenerateBeforeUpdateOfSql);
                return;
            }

            Assert.Equal(ExpectedBeforeUpdateOfSql, GenerateBeforeUpdateOfSql());
        }

        [Fact]
        public void AfterUpdateOf_ShouldThrow_WhenMemberIsNotMappedProperty()
        {
            var exception = Assert.Throws<ArgumentException>(() => GenerateSql(entity => entity
                .AfterUpdateOf(x => x.RelatedEntities, trigger => trigger
                    .Action(action => action
                        .Insert(tableRefs => new DestinationEntity { StringField = tableRefs.New.StringField })))));

            Assert.Equal(
                "Member RelatedEntities is not a mapped property of SourceEntity, only columns can be passed. (Parameter 'members')",
                exception.Message);
        }

        /// <summary>
        /// Configures the trigger the way the user does and generates the SQL the migration would contain.
        /// </summary>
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
