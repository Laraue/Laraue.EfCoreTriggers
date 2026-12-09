using Laraue.EfCoreTriggers.PostgreSql.Extensions;
using Laraue.EfCoreTriggers.Tests;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Laraue.Linq2Triggers.Core.TriggerBuilders;
using Laraue.Linq2Triggers.Core.TriggerBuilders.TableRefs;
using Laraue.Linq2Triggers.Core.Visitors.TriggerVisitors;
using Xunit;

namespace Laraue.EfCoreTriggers.PostgreSqlTests.Unit
{
    [Collection(CollectionNames.PostgreSql)]
    public class PostgreSqlUpdateOfTriggerSqlTests
    {
        [Fact]
        public void CreateTriggerSql_ShouldRestrictTrigger_WhenMembersPassed()
        {
            var visitor = Helper.GetService<ITriggerVisitor>(
                new ContextFactory().CreateDbContext().Model,
                collection => collection.AddPostgreSqlServices());

            var innerTrigger = new Trigger<SourceEntity, OldAndNewTableRefs<SourceEntity>>(
                TriggerEvent.Update,
                TriggerTime.After)
                .Action(action => action.Insert(refs => new DestinationEntity { StringField = refs.New.StringField }));

            var trigger = new UpdateOfTrigger(
                innerTrigger,
                new[] { nameof(SourceEntity.StringField), nameof(SourceEntity.IntValue) },
                isNameSetExplicitly: false);

            var sql = visitor.GenerateCreateTriggerSql(trigger);

            Assert.Contains("AFTER UPDATE OF \"StringField\", \"IntValue\"", sql);
        }

        [Fact]
        public void CreateTriggerSql_ShouldNotRestrictTrigger_WhenMembersNotPassed()
        {
            var visitor = Helper.GetService<ITriggerVisitor>(
                new ContextFactory().CreateDbContext().Model,
                collection => collection.AddPostgreSqlServices());

            var trigger = new Trigger<SourceEntity, OldAndNewTableRefs<SourceEntity>>(
                TriggerEvent.Update,
                TriggerTime.After)
                .Action(action => action.Insert(refs => new DestinationEntity { StringField = refs.New.StringField }));

            var sql = visitor.GenerateCreateTriggerSql(trigger);

            Assert.DoesNotContain(" OF ", sql);
            Assert.DoesNotContain("UPDATE(", sql);
            Assert.DoesNotContain("<=>", sql);
        }
    }
}
