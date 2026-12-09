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

        [Fact]
        public void Name_ShouldFitIdentifierLimitAndStayUnique_WhenMembersListIsLong()
        {
            var first = CreateTrigger("Property01", "Property02", "Property03", "Property04", "Property05", "Property06");
            var second = CreateTrigger("Property01", "Property02", "Property03", "Property04", "Property05", "Property07");
            var firstAgain = CreateTrigger("Property01", "Property02", "Property03", "Property04", "Property05", "Property06");

            Assert.True(first.Name.Length <= 63);
            Assert.True(second.Name.Length <= 63);
            Assert.NotEqual(first.Name, second.Name);
            Assert.Equal(first.Name, firstAgain.Name);
        }

        private static Trigger<SourceEntity, OldAndNewTableRefs<SourceEntity>> CreateTrigger(params string[] members)
        {
            return new Trigger<SourceEntity, OldAndNewTableRefs<SourceEntity>>(
                TriggerEvent.Update,
                TriggerTime.After,
                members);
        }
    }
}
