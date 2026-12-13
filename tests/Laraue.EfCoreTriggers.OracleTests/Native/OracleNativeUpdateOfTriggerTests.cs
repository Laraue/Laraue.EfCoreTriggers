using Laraue.EfCoreTriggers.Tests;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Laraue.EfCoreTriggers.Tests.Tests.Native.TriggerTests;
using Xunit;

namespace Laraue.EfCoreTriggers.OracleTests.Native
{
    [Collection(CollectionNames.Oracle)]
    public class OracleNativeUpdateOfTriggerTests : UpdateOfTests
    {
        public OracleNativeUpdateOfTriggerTests() : base(new ContextOptionsFactory<DynamicDbContext>()){}
    }
}
