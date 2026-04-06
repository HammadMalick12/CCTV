namespace DAO
{
    public interface IDAO
    {
        string GetAllQuery { get; }
        string GetSingleQuery { get; }
        string GridDataQuery { get; }
        string DoArchiveQuery { get; }
        string LazyLoadQuery { get; }
    }
}
