using Laraue.EfCoreTriggers.SqlLite.Extensions;
using Laraue.EfCoreTriggers.Tests;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Laraue.Linq2Triggers.Core.TriggerBuilders;
using Laraue.Linq2Triggers.Core.TriggerBuilders.TableRefs;
using Laraue.Linq2Triggers.Core.Visitors.TriggerVisitors;
using Xunit;

namespace Laraue.EfCoreTriggers.SqlLiteTests.Unit
{
    [Collection(CollectionNames.Sqlite)]
    public class SqliteUpdateOfTriggerSqlTests
    {
        [Fact]
        public void CreateTriggerSql_ShouldRestrictTrigger_WhenMembersPassed()
        {
            var visitor = Helper.GetService<ITriggerVisitor>(
                new ContextFactory().CreateDbContext().Model,
                collection => collection.AddSqliteServices());

            var innerTrigger = new Trigger<SourceEntity, OldAndNewTableRefs<SourceEntity>>(
                TriggerEvent.Update,
                TriggerTime.After)
                .Action(action => action.Insert(refs => new DestinationEntity { StringField = refs.New.StringField }));

            var trigger = new UpdateOfTrigger(
                innerTrigger,
                new[] { nameof(SourceEntity.StringField), nameof(SourceEntity.IntValue) },
                isNameSetExplicitly: false);

            var sql = visitor.GenerateCreateTriggerSql(trigger);

            Assert.Contains("AFTER UPDATE OF \"StringField\", \"IntValue\" ON", sql);
        }

        [Fact]
        public void CreateTriggerSql_ShouldNotRestrictTrigger_WhenMembersNotPassed()
        {
            var visitor = Helper.GetService<ITriggerVisitor>(
                new ContextFactory().CreateDbContext().Model,
                collection => collection.AddSqliteServices());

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
