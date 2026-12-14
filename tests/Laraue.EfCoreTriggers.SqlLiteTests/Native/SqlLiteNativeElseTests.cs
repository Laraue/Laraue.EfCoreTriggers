using Laraue.EfCoreTriggers.Tests;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Laraue.EfCoreTriggers.Tests.Tests.Native.TriggerTests;
using Xunit;

namespace Laraue.EfCoreTriggers.SqlLiteTests.Native
{
    [Collection(CollectionNames.Sqlite)]
    public class SqlLiteNativeElseTests : ElseTests
    {
        public SqlLiteNativeElseTests() : base(new ContextOptionsFactory<DynamicDbContext>()){}

        [Fact(Skip = "NEW is read-only in SQLite triggers")]
        public override void ElseTrigger_ShouldSetNewInBothBranches_WhenBeforeInsert()
        {
        }
    }
}
