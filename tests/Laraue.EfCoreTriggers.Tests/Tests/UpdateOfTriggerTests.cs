using System;
using System.Globalization;
using Laraue.EfCoreTriggers.Common.Extensions;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Laraue.Linq2Triggers.Core;
using Laraue.Linq2Triggers.Core.TriggerBuilders;
using Laraue.Linq2Triggers.Core.TriggerBuilders.TableRefs;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Laraue.EfCoreTriggers.Tests.Tests
{
    // Mutates static naming settings, so it must not run in parallel with the tests creating triggers.
    [Collection("IntegrationTests")]
    public class UpdateOfTriggerTests
    {
        [Fact]
        public void Name_ShouldHaveMembersHashSuffix()
        {
            var plain = CreateTrigger();
            var restricted = Restrict(CreateTrigger(), "StringField", "IntValue");

            Assert.Equal("LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY", plain.Name);
            Assert.Equal("LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY_OF_2462591B", restricted.Name);
            Assert.Equal(new[] { "StringField", "IntValue" }, restricted.UpdateOfMemberNames);
        }

        [Fact]
        public void Name_ShouldHaveFixedSuffixLength_WhenMembersListIsLong()
        {
            var first = Restrict(CreateTrigger(), "Property01", "Property02", "Property03", "Property04", "Property05", "Property06");
            var second = Restrict(CreateTrigger(), "Property01", "Property02", "Property03", "Property04", "Property05", "Property07");
            var single = Restrict(CreateTrigger(), "Property01");

            Assert.Equal("LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY_OF_1EC72D8B", first.Name);
            Assert.Equal("LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY_OF_1DC72BF8", second.Name);
            Assert.Equal("LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY_OF_FD67EF5B", single.Name);
        }

        [Fact]
        public void Name_ShouldUseCustomStrategy_WhenGetTriggerNameWithMembersSet()
        {
            var original = Constants.GetTriggerNameWithMembers;

            try
            {
                Constants.GetTriggerNameWithMembers = (_, _, type, members) => $"{type.Name}_{string.Join("_", members)}";

                var trigger = Restrict(CreateTrigger(), "StringField", "IntValue");

                Assert.Equal("LC_TRIGGER_SourceEntity_StringField_IntValue", trigger.Name);
            }
            finally
            {
                Constants.GetTriggerNameWithMembers = original;
            }
        }

        [Fact]
        public void Name_ShouldBeBasedOnGetTriggerName_WhenGetTriggerNameWithMembersNotChanged()
        {
            var original = Constants.GetTriggerName;

            try
            {
                Constants.GetTriggerName = (_, _, type) => $"custom_{type.Name}";

                var trigger = Restrict(CreateTrigger(), "StringField");

                Assert.Equal("LC_TRIGGER_custom_SourceEntity_OF_567E1714", trigger.Name);
            }
            finally
            {
                Constants.GetTriggerName = original;
            }
        }

        [Fact]
        public void Name_ShouldNotDependOnCurrentCulture()
        {
            var originalCulture = CultureInfo.CurrentCulture;
            var originalGetTriggerName = Constants.GetTriggerName;

            try
            {
                // The base name is fixed to check only the members hash.
                Constants.GetTriggerName = (_, _, _) => "T";

                // "i".ToUpper() is "İ" in Turkish, member names contain "i".
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                var trigger = Restrict(CreateTrigger(), "StringField", "IntValue");

                Assert.Equal("LC_TRIGGER_T_OF_2462591B", trigger.Name);
            }
            finally
            {
                CultureInfo.CurrentCulture = originalCulture;
                Constants.GetTriggerName = originalGetTriggerName;
            }
        }

        [Fact]
        public void Name_ShouldBeKept_WhenSetExplicitly()
        {
            var inner = CreateTrigger().SetTriggerName("PostTitleChanged");

            var trigger = new UpdateOfTrigger(inner, new[] { "StringField" }, isNameSetExplicitly: true);

            Assert.Equal("LC_TRIGGER_PostTitleChanged", trigger.Name);
        }

        [Fact]
        public void Constructor_ShouldThrow_WhenNotUpdateTrigger()
        {
            var inner = new Trigger<SourceEntity, OldAndNewTableRefs<SourceEntity>>(
                TriggerEvent.Insert,
                TriggerTime.After);

            var exception = Assert.Throws<ArgumentException>(() => new UpdateOfTrigger(inner, new[] { "StringField" }, false));

            Assert.Equal("Members can be specified only for update triggers. (Parameter 'trigger')", exception.Message);
        }

        [Fact]
        public void Constructor_ShouldThrow_WhenNoMembersPassed()
        {
            var exception = Assert.Throws<ArgumentException>(() =>
                new UpdateOfTrigger(CreateTrigger(), Array.Empty<string>(), false));

            Assert.Equal("At least one member should be passed. (Parameter 'updateOfMemberNames')", exception.Message);
        }

        [Fact]
        public void AfterUpdateOf_ShouldThrow_WhenExpressionIsNotMemberSelection()
        {
            var entityBuilder = new ModelBuilder().Entity<SourceEntity>();

            var exception = Assert.Throws<ArgumentException>(() =>
                entityBuilder.AfterUpdateOf(x => x.IntValue + 1, trigger => { }));

            Assert.Equal(
                "Expression should select entity members, like x => x.Title or x => new { x.Title, x.Body }. (Parameter 'members')",
                exception.Message);
        }

        private static UpdateOfTrigger Restrict(
            Trigger<SourceEntity, OldAndNewTableRefs<SourceEntity>> trigger,
            params string[] members)
        {
            return new UpdateOfTrigger(trigger, members, isNameSetExplicitly: false);
        }

        private static Trigger<SourceEntity, OldAndNewTableRefs<SourceEntity>> CreateTrigger()
        {
            return new Trigger<SourceEntity, OldAndNewTableRefs<SourceEntity>>(
                TriggerEvent.Update,
                TriggerTime.After);
        }
    }
}
