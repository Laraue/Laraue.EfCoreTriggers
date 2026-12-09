using System;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Laraue.Linq2Triggers.Core.TriggerBuilders;
using Laraue.Linq2Triggers.Core.TriggerBuilders.TableRefs;
using Xunit;

namespace Laraue.EfCoreTriggers.Tests.Tests
{
    public class UpdateOfTriggerTests
    {
        [Fact]
        public void Name_ShouldDifferFromPlainUpdateTrigger_WhenMembersPassed()
        {
            var plain = new Trigger<SourceEntity, OldAndNewTableRefs<SourceEntity>>(
                TriggerEvent.Update,
                TriggerTime.After);

            var restricted = new Trigger<SourceEntity, OldAndNewTableRefs<SourceEntity>>(
                TriggerEvent.Update,
                TriggerTime.After,
                new[] { nameof(SourceEntity.StringField), nameof(SourceEntity.IntValue) });

            Assert.NotEqual(plain.Name, restricted.Name);
            Assert.EndsWith("_OF_STRINGFIELD_INTVALUE", restricted.Name);
        }

        [Fact]
        public void Constructor_ShouldThrow_WhenMembersPassedForNotUpdateTrigger()
        {
            Assert.Throws<ArgumentException>(() => new Trigger<SourceEntity, OldAndNewTableRefs<SourceEntity>>(
                TriggerEvent.Insert,
                TriggerTime.After,
                new[] { nameof(SourceEntity.StringField) }));
        }
    }
}
