using Mapster;
using Template.Application.Mapper.Implementations.Configurations;
using Template.Application.Mapper.Interfaces;

namespace Template.Application.Mapper.Implementations;

public class ObjectMapper : IObjectMapper
{
    public ObjectMapper(IObjectMapperConfiguration config)
    {
        config.RegisterMappings();
    }

    public TResult Map<TSource, TResult>(TSource source)
        where TResult : class
        where TSource : class
    {
        return source.Adapt<TResult>();
    }

    public IEnumerable<TResult> Map<TSource, TResult>(IEnumerable<TSource> source)
        where TSource : class
        where TResult : class
    {
        return source.Adapt<IEnumerable<TResult>>();
    }
}
