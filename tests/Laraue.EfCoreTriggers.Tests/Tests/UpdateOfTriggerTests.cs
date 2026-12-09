using System;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Laraue.Linq2Triggers.Core;
using Laraue.Linq2Triggers.Core.TriggerBuilders;
using Laraue.Linq2Triggers.Core.TriggerBuilders.TableRefs;
using Xunit;

namespace Laraue.EfCoreTriggers.Tests.Tests
{
    // Mutates static naming settings, so it must not run in parallel with the tests creating triggers.
    [Collection("IntegrationTests")]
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
            Assert.Matches("_OF_[0-9A-F]{8}$", restricted.Name);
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
        public void Name_ShouldHaveFixedSuffixLengthAndStayUnique_WhenMembersListIsLong()
        {
            var first = CreateTrigger("Property01", "Property02", "Property03", "Property04", "Property05", "Property06");
            var second = CreateTrigger("Property01", "Property02", "Property03", "Property04", "Property05", "Property07");
            var firstAgain = CreateTrigger("Property01", "Property02", "Property03", "Property04", "Property05", "Property06");
            var single = CreateTrigger("Property01");

            Assert.NotEqual(first.Name, second.Name);
            Assert.Equal(first.Name, firstAgain.Name);
            Assert.Equal(first.Name.Length, single.Name.Length);
        }

        [Fact]
        public void Name_ShouldUseCustomStrategy_WhenGetTriggerNameWithMembersSet()
        {
            var original = Constants.GetTriggerNameWithMembers;

            try
            {
                Constants.GetTriggerNameWithMembers = (_, _, type, members) => $"{type.Name}_{string.Join("_", members)}";

                var trigger = CreateTrigger("Title", "Body");

                Assert.Equal($"{Constants.AnnotationKey}SourceEntity_Title_Body", trigger.Name);
            }
            finally
            {
                Constants.GetTriggerNameWithMembers = original;
            }
        }

        [Fact]
        public void SetTriggerName_ShouldWin_OverGeneratedSuffix()
        {
            var trigger = CreateTrigger("Title").SetTriggerName("PostTitleChanged");

            Assert.Equal($"{Constants.AnnotationKey}PostTitleChanged", trigger.Name);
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
