using Laraue.EfCoreTriggers.Tests;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Laraue.EfCoreTriggers.Tests.Tests.Native.TriggerTests;
using Xunit;

namespace Laraue.EfCoreTriggers.OracleTests.Native
{
    [Collection(CollectionNames.Oracle)]
    public class OracleNativeAbortAndSetNewTests : AbortAndSetNewTests
    {
        public OracleNativeAbortAndSetNewTests() : base(new ContextOptionsFactory<DynamicDbContext>()){}
    }
}
