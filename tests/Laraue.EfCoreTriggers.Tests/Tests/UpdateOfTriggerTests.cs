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
        public void Name_ShouldDifferFromPlainUpdateTrigger()
        {
            var plain = CreateTrigger();
            var restricted = Restrict(CreateTrigger(), "StringField", "IntValue");

            Assert.NotEqual(plain.Name, restricted.Name);
            Assert.Matches("_OF_[0-9A-F]{8}$", restricted.Name);
            Assert.Equal(new[] { "StringField", "IntValue" }, restricted.UpdateOfMemberNames);
        }

        [Fact]
        public void Name_ShouldHaveFixedSuffixLengthAndStayUnique_WhenMembersListIsLong()
        {
            var first = Restrict(CreateTrigger(), "Property01", "Property02", "Property03", "Property04", "Property05", "Property06");
            var second = Restrict(CreateTrigger(), "Property01", "Property02", "Property03", "Property04", "Property05", "Property07");
            var firstAgain = Restrict(CreateTrigger(), "Property01", "Property02", "Property03", "Property04", "Property05", "Property06");
            var single = Restrict(CreateTrigger(), "Property01");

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

                var trigger = Restrict(CreateTrigger(), "StringField", "IntValue");

                Assert.Equal($"{Constants.AnnotationKey}SourceEntity_StringField_IntValue", trigger.Name);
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

                Assert.Matches($"^{Constants.AnnotationKey}custom_SourceEntity_OF_[0-9A-F]{{8}}$", trigger.Name);
            }
            finally
            {
                Constants.GetTriggerName = original;
            }
        }

        [Fact]
        public void Name_ShouldBeKept_WhenSetExplicitly()
        {
            var inner = CreateTrigger().SetTriggerName("PostTitleChanged");

            var trigger = new UpdateOfTrigger(inner, new[] { "StringField" }, isNameSetExplicitly: true);

            Assert.Equal($"{Constants.AnnotationKey}PostTitleChanged", trigger.Name);
        }

        [Fact]
        public void Constructor_ShouldThrow_WhenNotUpdateTrigger()
        {
            var inner = new Trigger<SourceEntity, OldAndNewTableRefs<SourceEntity>>(
                TriggerEvent.Insert,
                TriggerTime.After);

            Assert.Throws<ArgumentException>(() => new UpdateOfTrigger(inner, new[] { "StringField" }, false));
        }

        [Fact]
        public void Constructor_ShouldThrow_WhenNoMembersPassed()
        {
            Assert.Throws<ArgumentException>(() => new UpdateOfTrigger(CreateTrigger(), Array.Empty<string>(), false));
        }

        [Fact]
        public void AfterUpdateOf_ShouldThrow_WhenExpressionIsNotMemberSelection()
        {
            var entityBuilder = new ModelBuilder().Entity<SourceEntity>();

            Assert.Throws<ArgumentException>(() =>
                entityBuilder.AfterUpdateOf(x => x.IntValue + 1, trigger => { }));
        }

        [Fact]
        public void Name_ShouldNotDependOnCurrentCulture()
        {
            var originalCulture = CultureInfo.CurrentCulture;
            string invariantName;
            string turkishName;

            try
            {
                CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
                invariantName = Restrict(CreateTrigger(), "StringField", "IntValue").Name;

                // "i".ToUpper() is "İ" in Turkish.
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");
                turkishName = Restrict(CreateTrigger(), "StringField", "IntValue").Name;
            }
            finally
            {
                CultureInfo.CurrentCulture = originalCulture;
            }

            Assert.EndsWith(invariantName[invariantName.IndexOf("_OF_", StringComparison.Ordinal)..], turkishName);
        }

        [Fact]
        public void AfterUpdateOf_ShouldThrow_WhenMemberIsNotMappedProperty()
        {
            var entityBuilder = new ModelBuilder().Entity<SourceEntity>();

            var exception = Assert.Throws<ArgumentException>(() =>
                entityBuilder.AfterUpdateOf(x => x.RelatedEntities, trigger => { }));

            Assert.Contains(nameof(SourceEntity.RelatedEntities), exception.Message);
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
