using Laraue.EfCoreTriggers.Tests;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Laraue.EfCoreTriggers.Tests.Tests.Native.TriggerTests;
using Xunit;

namespace Laraue.EfCoreTriggers.SqlServerTests.Native
{
    [Collection(CollectionNames.SqlServer)]
    public class SqlServerNativeElseTests : ElseTests
    {
        public SqlServerNativeElseTests() : base(new ContextOptionsFactory<DynamicDbContext>()){}

        [Fact(Skip = "SQL Server has no BEFORE triggers")]
        public override void ElseTrigger_ShouldSetNewInBothBranches_WhenBeforeInsert()
        {
        }
    }
}
