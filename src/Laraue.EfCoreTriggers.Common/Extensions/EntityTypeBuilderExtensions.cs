using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using Laraue.EfCoreTriggers.Common.Migrations;
using Laraue.EfCoreTriggers.Common.SqlGeneration;
using Laraue.Linq2Triggers.Core.TriggerBuilders;
using Laraue.Linq2Triggers.Core.TriggerBuilders.Abstractions;
using Laraue.Linq2Triggers.Core.TriggerBuilders.TableRefs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Laraue.EfCoreTriggers.Common.Extensions
{
    /// <summary>
    /// Extensions to configure triggers.
    /// </summary>
    public static class EntityTypeBuilderExtensions
    {
        /// <summary>
        /// Generate SQL for configured via <see cref="EntityTypeBuilder{T}"/> <see cref="ITrigger"/>
        /// and append it as annotation to the entity.
        /// </summary>
        /// <param name="entityTypeBuilder"></param>
        /// <param name="configuredTrigger"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        private static EntityTypeBuilder<T> AddTriggerAnnotation<T>(
            this EntityTypeBuilder<T> entityTypeBuilder,
            ITrigger configuredTrigger) where T : class
        {
            var entityTypeName = typeof(T).FullName!;
            var entityType = entityTypeBuilder.Metadata.Model.FindEntityType(entityTypeName)
                ?? throw new InvalidOperationException($"Entity {entityTypeName} metadata was not found");

            entityTypeBuilder.ToTable(tb => tb.HasTrigger(configuredTrigger.Name));
            entityType.AddAnnotation(configuredTrigger.Name, configuredTrigger);
            
            return entityTypeBuilder;
        }

        /// <summary>
        /// Execute SQL before entity will be updated.
        /// </summary>
        /// <param name="entityTypeBuilder">Entity builder.</param>
        /// <param name="configuration">Action to execute.</param>
        /// <typeparam name="T">Entity should be updated.</typeparam>
        /// <returns></returns>
        public static EntityTypeBuilder<T> BeforeUpdate<T>(
            this EntityTypeBuilder<T> entityTypeBuilder,
            Action<Trigger<T, OldAndNewTableRefs<T>>> configuration)
            where T : class
        {
            return entityTypeBuilder.AddTrigger(
                TriggerEvent.Update,
                TriggerTime.Before,
                configuration);
        }

        /// <summary>
        /// Execute SQL before the passed members of entity will be updated.
        /// </summary>
        /// <param name="entityTypeBuilder">Entity builder.</param>
        /// <param name="members">
        /// Members the trigger is restricted to, like <c>x => x.Title</c> or <c>x => new { x.Title, x.Body }</c>.
        /// </param>
        /// <param name="configuration">Action to execute.</param>
        /// <typeparam name="T">Entity should be updated.</typeparam>
        /// <returns></returns>
        public static EntityTypeBuilder<T> BeforeUpdateOf<T>(
            this EntityTypeBuilder<T> entityTypeBuilder,
            Expression<Func<T, object?>> members,
            Action<Trigger<T, OldAndNewTableRefs<T>>> configuration)
            where T : class
        {
            return entityTypeBuilder.AddUpdateOfTrigger(TriggerTime.Before, members, configuration);
        }

        /// <summary>
        /// Execute SQL after the passed members of entity were updated.
        /// SQL Server and MySQL have no native support of it, for them the trigger body is executed
        /// when the column is in the SET list (SQL Server) or when its value has changed (MySQL).
        /// </summary>
        /// <param name="entityTypeBuilder">Entity builder.</param>
        /// <param name="members">
        /// Members the trigger is restricted to, like <c>x => x.Title</c> or <c>x => new { x.Title, x.Body }</c>.
        /// </param>
        /// <param name="configuration">Action to execute.</param>
        /// <typeparam name="T">Entity that was updated.</typeparam>
        /// <returns></returns>
        public static EntityTypeBuilder<T> AfterUpdateOf<T>(
            this EntityTypeBuilder<T> entityTypeBuilder,
            Expression<Func<T, object?>> members,
            Action<Trigger<T, OldAndNewTableRefs<T>>> configuration)
            where T : class
        {
            return entityTypeBuilder.AddUpdateOfTrigger(TriggerTime.After, members, configuration);
        }

        /// <summary>
        /// Execute SQL after entity updated.
        /// </summary>
        /// <param name="entityTypeBuilder">Entity builder.</param>
        /// <param name="configuration">Action to execute.</param>
        /// <typeparam name="T">Entity that was updated.</typeparam>
        /// <returns></returns>
        public static EntityTypeBuilder<T> AfterUpdate<T>(
            this EntityTypeBuilder<T> entityTypeBuilder,
            Action<Trigger<T, OldAndNewTableRefs<T>>> configuration) 
            where T : class
        {
            return entityTypeBuilder.AddTrigger(
                TriggerEvent.Update,
                TriggerTime.After,
                configuration);
        }
        
        /// <summary>
        /// Execute SQL instead of entity update.
        /// </summary>
        /// <param name="entityTypeBuilder">Entity builder.</param>
        /// <param name="configuration">Action to execute.</param>
        /// <typeparam name="T">Entity should be updated.</typeparam>
        /// <returns></returns>
        public static EntityTypeBuilder<T> InsteadOfUpdate<T>(
            this EntityTypeBuilder<T> entityTypeBuilder,
            Action<Trigger<T, OldAndNewTableRefs<T>>> configuration) 
            where T : class
        {
            return entityTypeBuilder.AddTrigger(
                TriggerEvent.Update,
                TriggerTime.InsteadOf,
                configuration);
        }
        
        /// <summary>
        /// Execute SQL before entity delete.
        /// </summary>
        /// <param name="entityTypeBuilder">Entity builder.</param>
        /// <param name="configuration">Action to execute.</param>
        /// <typeparam name="T">Entity should be deleted.</typeparam>
        /// <returns></returns>
        public static EntityTypeBuilder<T> BeforeDelete<T>(
            this EntityTypeBuilder<T> entityTypeBuilder,
            Action<Trigger<T, OldTableRef<T>>> configuration) 
            where T : class
        {
            return entityTypeBuilder.AddTrigger(
                TriggerEvent.Delete,
                TriggerTime.Before,
                configuration);
        }
        
        /// <summary>
        /// Execute SQL after entity delete.
        /// </summary>
        /// <param name="entityTypeBuilder">Entity builder.</param>
        /// <param name="configuration">Action to execute.</param>
        /// <typeparam name="T">Entity that was deleted.</typeparam>
        /// <returns></returns>
        public static EntityTypeBuilder<T> AfterDelete<T>(
            this EntityTypeBuilder<T> entityTypeBuilder,
            Action<Trigger<T, OldTableRef<T>>> configuration) 
            where T : class
        {
            return entityTypeBuilder.AddTrigger(
                TriggerEvent.Delete,
                TriggerTime.After,
                configuration);
        }

        /// <summary>
        /// Execute SQL instead of entity delete.
        /// </summary>
        /// <param name="entityTypeBuilder">Entity builder.</param>
        /// <param name="configuration">Action to execute.</param>
        /// <typeparam name="T">Entity should be deleted.</typeparam>
        /// <returns></returns>
        public static EntityTypeBuilder<T> InsteadOfDelete<T>(
            this EntityTypeBuilder<T> entityTypeBuilder,
            Action<Trigger<T, OldTableRef<T>>> configuration) 
            where T : class
        {
            return entityTypeBuilder.AddTrigger(
                TriggerEvent.Delete,
                TriggerTime.InsteadOf,
                configuration);
        }

        /// <summary>
        /// Execute SQL before entity insert.
        /// </summary>
        /// <param name="entityTypeBuilder">Entity builder.</param>
        /// <param name="configuration">Action to execute.</param>
        /// <typeparam name="T">Entity should be inserted.</typeparam>
        /// <returns></returns>
        public static EntityTypeBuilder<T> BeforeInsert<T>(
            this EntityTypeBuilder<T> entityTypeBuilder,
            Action<Trigger<T, NewTableRef<T>>> configuration)
            where T : class
        {
            return entityTypeBuilder.AddTrigger(
                TriggerEvent.Insert,
                TriggerTime.Before,
                configuration);
        }

        /// <summary>
        /// Execute SQL after entity insert.
        /// </summary>
        /// <param name="entityTypeBuilder">Entity builder.</param>
        /// <param name="configuration">Action to execute.</param>
        /// <typeparam name="T">Entity that was inserted.</typeparam>
        /// <returns></returns>
        public static EntityTypeBuilder<T> AfterInsert<T>(
            this EntityTypeBuilder<T> entityTypeBuilder,
            Action<Trigger<T, NewTableRef<T>>> configuration)
            where T : class
        {
            return entityTypeBuilder.AddTrigger(
                TriggerEvent.Insert,
                TriggerTime.After,
                configuration);
        }

        /// <summary>
        /// Execute SQL instead of entity insert.
        /// </summary>
        /// <param name="entityTypeBuilder">Entity builder.</param>
        /// <param name="configuration">Action to execute.</param>
        /// <typeparam name="T">Entity should be inserted.</typeparam>
        /// <returns></returns>
        public static EntityTypeBuilder<T> InsteadOfInsert<T>(
            this EntityTypeBuilder<T> entityTypeBuilder,
            Action<Trigger<T, NewTableRef<T>>> configuration) 
            where T : class
        {
            return entityTypeBuilder.AddTrigger(
                TriggerEvent.Insert,
                TriggerTime.InsteadOf,
                configuration);
        }

        private static EntityTypeBuilder<T> AddTrigger<T, TRefs>(
            this EntityTypeBuilder<T> entityTypeBuilder,
            TriggerEvent triggerEvent,
            TriggerTime triggerTime,
            Action<Trigger<T, TRefs>> configureTrigger)
            where T : class
            where TRefs : ITableRef<T>
        {
            var trigger = new Trigger<T, TRefs>(triggerEvent, triggerTime);
            
            configureTrigger.Invoke(trigger);
            
            return entityTypeBuilder.AddTrigger(trigger);
        }
        
        private static EntityTypeBuilder<T> AddUpdateOfTrigger<T>(
            this EntityTypeBuilder<T> entityTypeBuilder,
            TriggerTime triggerTime,
            Expression<Func<T, object?>> members,
            Action<Trigger<T, OldAndNewTableRefs<T>>> configureTrigger)
            where T : class
        {
            var memberNames = GetMemberNames(members);

            foreach (var memberName in memberNames)
            {
                if (entityTypeBuilder.Metadata.FindProperty(memberName) is null)
                {
                    throw new ArgumentException(
                        $"Member {memberName} is not a mapped property of {typeof(T).Name}, only columns can be passed.",
                        nameof(members));
                }
            }

            var trigger = new Trigger<T, OldAndNewTableRefs<T>>(TriggerEvent.Update, triggerTime);
            var defaultName = trigger.Name;

            configureTrigger.Invoke(trigger);

            // The name differs from the default one only if it was set via SetTriggerName.
            var isNameSetExplicitly = trigger.Name != defaultName;

            return entityTypeBuilder.AddTrigger(new UpdateOfTrigger(trigger, memberNames, isNameSetExplicitly));
        }

        private static IReadOnlyList<string> GetMemberNames<T>(Expression<Func<T, object?>> members)
        {
            var body = members.Body;

            // Boxing of value type members.
            while (body is UnaryExpression { NodeType: ExpressionType.Convert or ExpressionType.ConvertChecked } unary)
            {
                body = unary.Operand;
            }

            var names = body switch
            {
                MemberExpression { Member: var member, Expression: ParameterExpression } => new[] { member.Name },
                NewExpression { Members: not null } newExpression when newExpression.Arguments
                    .All(x => x is MemberExpression { Expression: ParameterExpression }) =>
                    newExpression.Arguments.Select(x => ((MemberExpression)x).Member.Name).ToArray(),
                _ => throw new ArgumentException(
                    "Expression should select entity members, like x => x.Title or x => new { x.Title, x.Body }.",
                    nameof(members)),
            };

            if (names.Length == 0)
            {
                throw new ArgumentException("At least one member should be selected.", nameof(members));
            }

            return names;
        }

        /// <summary>
        /// Adds configured trigger definition to the <see cref="EntityTypeBuilder{T}"/>.
        /// </summary>
        /// <param name="entityTypeBuilder"></param>
        /// <param name="trigger"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        private static EntityTypeBuilder<T> AddTrigger<T>(
            this EntityTypeBuilder<T> entityTypeBuilder,
            ITrigger trigger)
            where T : class
        {
            return entityTypeBuilder.AddTriggerAnnotation(trigger);
        }

        /// <summary>
        /// Applies the passed trigger builder to the all types implementing the <see cref="TBaseTriggerEntity"/>.
        /// </summary>
        /// <param name="modelBuilder"></param>
        /// <param name="genericTriggerDefinition"></param>
        /// <param name="inheritorsFilter"></param>
        /// <typeparam name="TBaseTriggerEntity"></typeparam>
        public static void AddGenericTrigger<TBaseTriggerEntity>(
            this ModelBuilder modelBuilder,
            GenericTrigger<TBaseTriggerEntity> genericTriggerDefinition,
            Func<Type[], Type[]>? inheritorsFilter = null)
            where TBaseTriggerEntity : class
        {
            var inheritors = Assembly.GetAssembly(typeof(TBaseTriggerEntity))!
                .GetTypes()
                .Where(myType => myType is { IsClass: true, IsAbstract: false } && myType.IsSubclassOf(typeof(TBaseTriggerEntity)))
                .ToArray();

            if (inheritorsFilter is not null)
            {
                inheritors = inheritorsFilter(inheritors);
            }

            foreach (var inheritor in inheritors)
            {
                var method = typeof(ModelBuilder)
                    .GetMethods()
                    .Single(m => m.Name == nameof(ModelBuilder.Entity)
                                 && m.IsGenericMethod
                                 && m.GetGenericArguments().Length == 1
                                 && m.GetParameters().Length == 0);
                
                var generic = method.MakeGenericMethod(inheritor);
                var typedBuilder = generic.Invoke(modelBuilder, null);

                var applyTriggerMethod = genericTriggerDefinition.GetType()
                    .GetMethod(nameof(GenericTrigger<TBaseTriggerEntity>.ApplyTrigger));
                var applyTriggerGenericMethod = applyTriggerMethod!.MakeGenericMethod(inheritor);
                applyTriggerGenericMethod.Invoke(genericTriggerDefinition, [typedBuilder]);
            }
        }
    }
    
    /// <summary>
    /// Describe the trigger that can be generic.
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    public abstract class GenericTrigger<TEntity>
    {
        /// <summary>
        /// The trigger definition.
        /// </summary>
        /// <param name="modelBuilder"></param>
        /// <typeparam name="TImplEntity"></typeparam>
        public abstract void ApplyTrigger<TImplEntity>(EntityTypeBuilder<TImplEntity> modelBuilder)
            where TImplEntity : class, TEntity;
    }
}