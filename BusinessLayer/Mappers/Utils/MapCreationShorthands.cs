using System.Linq.Expressions;
using AutoMapper;
using DataAccessLayer.Entities;

namespace BusinessLayer.Mappers.Utils;

public static class MapCreationShorthands
{
    public static IMappingExpression<TSource, TDestination> IdListToIdObjectList<
        TSource,
        TDestination,
        TMember
    >(
        this IMappingExpression<TSource, TDestination> map,
        Expression<Func<TDestination, IEnumerable<TMember>?>> getDestinationMember,
        Func<TSource, List<int>?> getSourceIds
    )
        where TDestination : BaseEntity
        where TMember : BaseEntity, new()
    {
        return map.ForMember(
            getDestinationMember,
            opt =>
                opt.MapFrom(src =>
                    getSourceIds(src) != null
                        ? getSourceIds(src)!.Select(sId => new TMember { Id = sId })
                        : null
                )
        );
    }

    public static IMappingExpression<TSource, TDestination> IdObjectListToIdList<
        TSource,
        TDestination,
        TMember
    >(
        this IMappingExpression<TSource, TDestination> map,
        Expression<Func<TDestination, List<int>?>> getDestinationMember,
        Func<TSource, IEnumerable<TMember>?> getSourceMemberList
    )
        where TSource : BaseEntity
        where TMember : BaseEntity, new()
    {
        return map.ForMember(
            getDestinationMember,
            opt =>
                opt.MapFrom(src =>
                    getSourceMemberList(src) != null
                        ? getSourceMemberList(src)!.Select(member => member.Id)
                        : null
                )
        );
    }
}
