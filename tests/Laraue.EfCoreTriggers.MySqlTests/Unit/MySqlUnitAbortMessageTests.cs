using System;
using Laraue.EfCoreTriggers.MySql.Extensions;
using Laraue.EfCoreTriggers.Tests;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Laraue.Linq2Triggers.Core.SqlGeneration;
using Laraue.Linq2Triggers.Core.TriggerBuilders.Actions;
using Laraue.Linq2Triggers.Core.Visitors.TriggerVisitors;
using Xunit;
using Xunit.Categories;

namespace Laraue.EfCoreTriggers.MySqlTests.Unit
{
    /// <summary>
    /// MySQL specifics of the Abort action: MESSAGE_TEXT is limited and a backslash is an escape character.
    /// </summary>
    [UnitTest]
    [Collection(CollectionNames.MySql)]
    public class MySqlUnitAbortMessageTests
    {
        private readonly ITriggerActionVisitorFactory _factory = Helper.GetTriggerActionFactory(
            new ContextFactory().CreateDbContext().Model,
            collection => collection.AddMySqlServices());

        [Fact]
        public void Abort_ShouldDoubleBackslashes()
        {
            var sql = _factory.Visit(new TriggerAbortAction(@"a\b'c"), new VisitedMembers());

            Assert.Equal(@"SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'a\\b''c';", sql);
        }

        [Fact]
        public void Abort_ShouldThrow_WhenMessageIsLongerThanMessageTextLimit()
        {
            var exception = Assert.Throws<ArgumentException>(
                () => _factory.Visit(new TriggerAbortAction(new string('x', 129)), new VisitedMembers()));

            Assert.Equal(
                "MySQL allows an error message of up to 128 characters, but the message has 129. (Parameter 'message')",
                exception.Message);
        }
    }
}
