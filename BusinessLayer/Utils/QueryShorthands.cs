using System.Linq.Expressions;
using BusinessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Interfaces;

namespace BusinessLayer.Utils;

public static class QueryShorthands
{
    public static IQueryable<T> HandlePaging<T>(
        this IQueryable<T> query,
        PageableRequest pagingData
    )
        where T : BaseEntity
    {
        return query
            .Skip((pagingData.Page - 1) * pagingData.ItemsPerPage)
            .Take(pagingData.ItemsPerPage);
    }

    public static IQueryable<T> SearchInName<T>(this IQueryable<T> query, string value)
        where T : INamed
    {
        var loweredValue = value.ToLower();
        return query.Where(e => e.Name.ToLower().Contains(loweredValue));
    }

    /// <summary>Filters a sequence of values. The value remains only if some member, returned by a given member selector, contains given ID.</summary>
    /// <typeparam name="T"></typeparam>
    /// <typeparam name="TMember">The type of the member.</typeparam>
    /// <param name="query">The query.</param>
    /// <param name="id">The ID to look up.</param>
    /// <param name="memberSelector">The member selector returning list of entities containing 'Id' property.</param>
    /// <returns>
    ///   <br />
    /// </returns>
    public static IQueryable<T> MemberContainsId<T, TMember>(
        this IQueryable<T> query,
        int? id,
        Expression<Func<T, IEnumerable<TMember>?>> memberSelector
    )
        where T : BaseEntity
        where TMember : BaseEntity
    {
        if (id != null)
        {
            var parameter = Expression.Parameter(typeof(T), "e");
            var memberAccess = Expression.Invoke(memberSelector, parameter);
            var anyMethod = typeof(Enumerable)
                .GetMethods()
                .First(m => m.Name == "Any" && m.GetParameters().Length == 2)
                .MakeGenericMethod(typeof(TMember));

            var idProperty = typeof(TMember).GetProperty("Id");
            var idParameter = Expression.Parameter(typeof(TMember), "m");
            var idAccess = Expression.MakeMemberAccess(idParameter, idProperty);
            var equals = Expression.Equal(idAccess, Expression.Constant(id.Value));

            var anyLambda = Expression.Lambda(equals, idParameter);
            var anyCall = Expression.Call(anyMethod, memberAccess, anyLambda);

            var predicate = Expression.Lambda<Func<T, bool>>(anyCall, parameter);
            query = query.Where(predicate);
        }

        return query;
    }

    /// <summary>Filters a sequence of values. The value remains only if there is some common value among given IDs list and IDs of member selection made by a member selector.</summary>
    /// <typeparam name="T"></typeparam>
    /// <typeparam name="TMember">The type of the member.</typeparam>
    /// <param name="query">The query.</param>
    /// <param name="ids">The IDs to search trough.</param>
    /// <param name="memberSelector">The member selector returning list of entities containing 'Id' property.</param>
    /// <returns>
    ///   <br />
    /// </returns>
    public static IQueryable<T> MemberHasCommonId<T, TMember>(
        this IQueryable<T> query,
        List<int>? ids,
        Expression<Func<T, IEnumerable<TMember>?>> memberSelector
    )
        where T : BaseEntity
        where TMember : BaseEntity
    {
        if (ids != null && ids.Any())
        {
            var parameter = Expression.Parameter(typeof(T), "a");
            var memberAccess = Expression.Invoke(memberSelector, parameter);
            var anyMethod = typeof(Enumerable)
                .GetMethods()
                .First(m => m.Name == "Any" && m.GetParameters().Length == 2)
                .MakeGenericMethod(typeof(TMember));

            var idProperty = typeof(TMember).GetProperty("Id");
            var idParameter = Expression.Parameter(typeof(TMember), "m");
            var idAccess = Expression.MakeMemberAccess(idParameter, idProperty);
            var containsMethod = typeof(List<int>).GetMethod("Contains", new[] { typeof(int) });
            var containsCall = Expression.Call(Expression.Constant(ids), containsMethod, idAccess);

            var anyLambda = Expression.Lambda(containsCall, idParameter);
            var anyCall = Expression.Call(anyMethod, memberAccess, anyLambda);

            var predicate = Expression.Lambda<Func<T, bool>>(anyCall, parameter);
            query = query.Where(predicate);
        }
        return query;
    }
}
