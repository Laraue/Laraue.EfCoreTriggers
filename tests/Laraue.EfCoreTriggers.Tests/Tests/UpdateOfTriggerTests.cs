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
            var plain = CreateTrigger();
            var restricted = CreateTrigger().UpdateOf(x => new { x.StringField, x.IntValue });

            Assert.NotEqual(plain.Name, restricted.Name);
            Assert.Matches("_OF_[0-9A-F]{8}$", restricted.Name);
            Assert.Equal(new[] { nameof(SourceEntity.StringField), nameof(SourceEntity.IntValue) }, restricted.UpdateOfMemberNames);
        }

        [Fact]
        public void UpdateOf_ShouldSelectSingleMember_WhenValueTypeMemberPassed()
        {
            var trigger = CreateTrigger().UpdateOf(x => x.IntValue);

            Assert.Equal(new[] { nameof(SourceEntity.IntValue) }, trigger.UpdateOfMemberNames);
        }

        [Fact]
        public void UpdateOf_ShouldThrow_WhenNotUpdateTrigger()
        {
            var trigger = new Trigger<SourceEntity, OldAndNewTableRefs<SourceEntity>>(
                TriggerEvent.Insert,
                TriggerTime.After);

            Assert.Throws<InvalidOperationException>(() => trigger.UpdateOf(x => x.StringField));
        }

        [Fact]
        public void UpdateOf_ShouldThrow_WhenExpressionIsNotMemberSelection()
        {
            Assert.Throws<ArgumentException>(() => CreateTrigger().UpdateOf(x => x.IntValue + 1));
        }

        [Fact]
        public void Name_ShouldHaveFixedSuffixLengthAndStayUnique_WhenMembersListIsLong()
        {
            var first = CreateTrigger().UpdateOf(x => new { x.StringField, x.IntValue, x.DecimalValue, x.DoubleValue, x.BooleanValue, x.GuidValue });
            var second = CreateTrigger().UpdateOf(x => new { x.StringField, x.IntValue, x.DecimalValue, x.DoubleValue, x.BooleanValue, x.DateTimeValue });
            var firstAgain = CreateTrigger().UpdateOf(x => new { x.StringField, x.IntValue, x.DecimalValue, x.DoubleValue, x.BooleanValue, x.GuidValue });
            var single = CreateTrigger().UpdateOf(x => x.IntValue);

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

                var trigger = CreateTrigger().UpdateOf(x => new { x.StringField, x.IntValue });

                Assert.Equal($"{Constants.AnnotationKey}SourceEntity_StringField_IntValue", trigger.Name);
            }
            finally
            {
                Constants.GetTriggerNameWithMembers = original;
            }
        }

        [Fact]
        public void SetTriggerName_ShouldWin_OverGeneratedSuffix_InAnyOrder()
        {
            var before = CreateTrigger().SetTriggerName("PostTitleChanged").UpdateOf(x => x.StringField);
            var after = CreateTrigger().UpdateOf(x => x.StringField).SetTriggerName("PostTitleChanged");

            Assert.Equal($"{Constants.AnnotationKey}PostTitleChanged", before.Name);
            Assert.Equal($"{Constants.AnnotationKey}PostTitleChanged", after.Name);
        }

        private static Trigger<SourceEntity, OldAndNewTableRefs<SourceEntity>> CreateTrigger()
        {
            return new Trigger<SourceEntity, OldAndNewTableRefs<SourceEntity>>(
                TriggerEvent.Update,
                TriggerTime.After);
        }
    }
}
