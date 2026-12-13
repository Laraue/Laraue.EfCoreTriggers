using Laraue.EfCoreTriggers.Tests;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Laraue.EfCoreTriggers.Tests.Tests.Native.TriggerTests;
using Xunit;

namespace Laraue.EfCoreTriggers.PostgreSqlTests.Native
{
    [Collection(CollectionNames.PostgreSql)]
    public class PostgreSqlNativeUpdateOfTests : UpdateOfTests
    {
        public PostgreSqlNativeUpdateOfTests() : base(new ContextOptionsFactory<DynamicDbContext>()){}
    }
}
