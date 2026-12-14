using Laraue.EfCoreTriggers.Tests;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Laraue.EfCoreTriggers.Tests.Tests.Native.TriggerTests;
using Xunit;

namespace Laraue.EfCoreTriggers.SqlLiteTests.Native
{
    [Collection(CollectionNames.Sqlite)]
    public class SqlLiteNativeAbortAndSetNewTests : AbortAndSetNewTests
    {
        public SqlLiteNativeAbortAndSetNewTests() : base(new ContextOptionsFactory<DynamicDbContext>()){}

        [Fact(Skip = "NEW is read-only in SQLite triggers")]
        public override void SetNewTrigger_ShouldChangeInsertedRow_WhenBeforeInsert()
        {
        }

        [Fact(Skip = "NEW is read-only in SQLite triggers")]
        public override void SetNewTrigger_ShouldChangeUpdatedRow_WhenBeforeUpdate()
        {
        }
    }
}
