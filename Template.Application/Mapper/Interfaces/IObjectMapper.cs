namespace Template.Application.Mapper.Interfaces;

public interface IObjectMapper
{
    /// <summary>
    /// Map object from <typeparamref name="TSource"/> to 
    /// <typeparamref name="TResult"/>
    /// </summary>
    /// <typeparam name="TSource"></typeparam>
    /// <typeparam name="TResult"></typeparam>
    /// <param name="source"></param>
    public TResult Map<TSource, TResult>(TSource source) 
        where TResult : class 
        where TSource : class;

    /// <summary>
    /// Map an enumerable of object from <typeparamref name="TSource"/> 
    /// to <typeparamref name="TResult"/>
    /// </summary>
    /// <typeparam name="TSource"></typeparam>
    /// <typeparam name="TResult"></typeparam>
    /// <param name="source"></param>
    /// <returns></returns>
    public IEnumerable<TResult> Map<TSource, TResult>(
        IEnumerable<TSource> source)
        where TResult : class
        where TSource : class;
}
