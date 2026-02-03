using Domain.Dtos;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Application.Helpers.Queryable
{
    public static class QueryableExtensions
    {
        public static IQueryable<T> ApplyFilters<T>(this IQueryable<T> query, List<FilterModel>? filters)
        {
            if (filters == null || !filters.Any())
                return query;
            var parameter = Expression.Parameter(typeof(T), "x");
            Expression? combined = null;
            foreach (var filter in filters)
            {
                var property = Expression.Property(parameter, filter.PropertyName);
                var propertyType = Nullable.GetUnderlyingType(property.Type) ?? property.Type;
                object? convertedValue = Convert.ChangeType(filter.Value, propertyType);
                var constant = Expression.Constant(convertedValue, propertyType);
                // Operasyona göre karşılaştırma ifadesi oluşturulur
                Expression? comparison = filter.Operation switch
                {
                    // Eşitlik karşılaştırması: x.Property == Value
                    FilterOperation.Equals => Expression.Equal(property, constant),

                    // Eşit değil karşılaştırması: x.Property != Value
                    FilterOperation.NotEquals => Expression.NotEqual(property, constant),

                    // x.Property > Value
                    FilterOperation.GreaterThan => Expression.GreaterThan(property, constant),

                    // x.Property >= Value
                    FilterOperation.GreaterThanOrEqual => Expression.GreaterThanOrEqual(property, constant),

                    // x.Property < Value
                    FilterOperation.LessThan => Expression.LessThan(property, constant),

                    // x.Property <= Value
                    FilterOperation.LessThanOrEqual => Expression.LessThanOrEqual(property, constant),

                    // x.Property.Contains(Value) – sadece string için
                    FilterOperation.Contains when property.Type == typeof(string) =>
                        Expression.Call(property, typeof(string).GetMethod("Contains", new[] { typeof(string) })!, constant),

                    // x.Property.StartsWith(Value) – sadece string için
                    FilterOperation.StartsWith when property.Type == typeof(string) =>
                        Expression.Call(property, typeof(string).GetMethod("StartsWith", new[] { typeof(string) })!, constant),

                    // x.Property.EndsWith(Value) – sadece string için
                    FilterOperation.EndsWith when property.Type == typeof(string) =>
                        Expression.Call(property, typeof(string).GetMethod("EndsWith", new[] { typeof(string) })!, constant),

                    // Tanımsız işlemde null döner
                    _ => null
                };

                if (comparison != null)
                {
                    combined = combined == null
                        ? comparison // İlk expression ise direkt ata
                        : Expression.AndAlso(combined, comparison); // Diğerleri ile AND yap
                }
            }
            if (combined == null)
                return query;
            var lambda = Expression.Lambda<Func<T, bool>>(combined, parameter);
            return query.Where(lambda);
        }
    }
}

