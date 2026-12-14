using System;
using System.Linq;
using Laraue.EfCoreTriggers.Common.Extensions;
using Laraue.EfCoreTriggers.Tests;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Xunit;
using Xunit.Categories;

namespace Laraue.EfCoreTriggers.SqlLiteTests.Native
{
    /// <summary>
    /// SQLite rebuilds a table to alter a column, which drops the triggers of the table.
    /// </summary>
    [IntegrationTest]
    [Collection(CollectionNames.Sqlite)]
    public class SqlLiteTableRebuildTests
    {
        private static void SetupTrigger(ModelBuilder builder)
        {
            builder.Entity<SourceEntity>()
                .AfterInsert(trigger => trigger
                    .Action(action => action
                        .Insert(tableRefs => new DestinationEntity { StringField = tableRefs.New.StringField })));
        }

        [Fact]
        public void Trigger_ShouldFire_AfterColumnAltered()
        {
            var optionsFactory = new ContextOptionsFactory<DynamicDbContext>();

            // Not disposed: its down migration describes the old schema and fails once the table is altered.
            // The new context drops the database.
            var oldContext = DynamicDbContextFactory.GetDbContext(optionsFactory, SetupTrigger);

            // The same trigger, but the column becomes required with a max length: SQLite has to rebuild the table.
            using var newContext = new DynamicDbContext(optionsFactory.CreateDbContextOptions(), builder =>
            {
                SetupTrigger(builder);
                builder.Entity<SourceEntity>().Property(x => x.StringField).IsRequired().HasMaxLength(50);
            });

            var differences = oldContext.GetService<IMigrationsModelDiffer>().GetDifferences(
                oldContext.GetService<IDesignTimeModel>().Model.GetRelationalModel(),
                newContext.GetService<IDesignTimeModel>().Model.GetRelationalModel());

            var commands = oldContext.GetService<IMigrationsSqlGenerator>()
                .Generate(differences, newContext.GetService<IDesignTimeModel>().Model);

            Assert.Contains(commands, x => x.CommandText.Contains("DROP TABLE", StringComparison.Ordinal));

            foreach (var command in commands)
            {
                oldContext.Database.ExecuteSqlRaw(command.CommandText);
            }

            newContext.Add(new SourceEntity { StringField = "value" });
            newContext.SaveChanges();

            var destination = Assert.Single(newContext.DestinationEntities.AsNoTracking().ToArray());
            Assert.Equal("value", destination.StringField);
        }
    }
}
