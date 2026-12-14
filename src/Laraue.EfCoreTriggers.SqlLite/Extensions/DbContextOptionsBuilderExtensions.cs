using System;
using System.Linq;
using Laraue.EfCoreTriggers.Common.Extensions;
using Laraue.EfCoreTriggers.Common.Migrations;
using Laraue.EfCoreTriggers.Common.SqlGeneration;
using Laraue.EfCoreTriggers.SqlLite.Migrations;
using Laraue.Linq2Triggers.Providers.Sqlite.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Laraue.EfCoreTriggers.SqlLite.Extensions
{
    public static class DbContextOptionsBuilderExtensions
    {
        /// <summary>
        /// Add EF Core triggers SQLite provider.
        /// </summary>
        /// <param name="optionsBuilder"></param>
        /// <param name="modifyServices"></param>
        /// <typeparam name="TContext"></typeparam>
        /// <returns></returns>
        public static DbContextOptionsBuilder<TContext> UseSqlLiteTriggers<TContext>(
            this DbContextOptionsBuilder<TContext> optionsBuilder,
            Action<IServiceCollection> modifyServices = null)
            where TContext : DbContext
        {
            return optionsBuilder.UseEfCoreTriggers(AddSqliteServices, modifyServices);
        }

        /// <summary>
        /// Add EF Core triggers SQLite provider.
        /// </summary>
        /// <param name="optionsBuilder"></param>
        /// <param name="modifyServices"></param>
        /// <returns></returns>
        public static DbContextOptionsBuilder UseSqlLiteTriggers(
            this DbContextOptionsBuilder optionsBuilder,
            Action<IServiceCollection> modifyServices = null)
        {
            return optionsBuilder.UseEfCoreTriggers(AddSqliteServices, modifyServices);
        }

        /// <summary>
        /// Add EF Core triggers SQLite provider services.
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static void AddSqliteServices(this IServiceCollection services)
        {
            services
                .AddEfCoreTriggerAdapters()
                .AddBaseSqliteServices();

            services.Replace(ServiceDescriptor.Scoped<ITableRebuildDetector, SqliteTableRebuildDetector>());

            services.DecorateMigrationsSqlGeneratorForTriggers();
        }

        /// <summary>
        /// Wraps whichever <see cref="IMigrationsSqlGenerator"/> is currently registered with
        /// <see cref="TriggerSqlMigrationsSqlGenerator"/>, instead of replacing it outright.
        /// A generator the consumer installs later with <c>ReplaceService</c> wins and is used unmodified.
        /// </summary>
        private static IServiceCollection DecorateMigrationsSqlGeneratorForTriggers(this IServiceCollection services)
        {
            var descriptor = services.LastOrDefault(x => x.ServiceType == typeof(IMigrationsSqlGenerator));

            if (descriptor is null)
            {
                return services;
            }

            services.Remove(descriptor);

            services.Add(new ServiceDescriptor(
                typeof(IMigrationsSqlGenerator),
                provider => new TriggerSqlMigrationsSqlGenerator(CreateInnerMigrationsSqlGenerator(descriptor, provider)),
                descriptor.Lifetime));

            return services;
        }

        private static IMigrationsSqlGenerator CreateInnerMigrationsSqlGenerator(ServiceDescriptor descriptor, IServiceProvider provider)
        {
            if (descriptor.ImplementationInstance is IMigrationsSqlGenerator instance)
            {
                return instance;
            }

            if (descriptor.ImplementationFactory is not null)
            {
                return (IMigrationsSqlGenerator)descriptor.ImplementationFactory(provider);
            }

            return (IMigrationsSqlGenerator)ActivatorUtilities.CreateInstance(provider, descriptor.ImplementationType!);
        }
    }
}
