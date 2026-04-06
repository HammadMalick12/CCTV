namespace DAO.Core
{
    public class DDLlistDAO : IDAO
    {
        public string GetAllQuery => throw new NotImplementedException();

        public string GetSingleQuery => throw new NotImplementedException();

        public string GridDataQuery => throw new NotImplementedException();

        public string DoArchiveQuery => throw new NotImplementedException();

        public string LazyLoadQuery => throw new NotImplementedException();
        public static string GetUserTypesQuery => @"Select code text1,name text2 from cs_list_item where list_type = 'user_type' and isnull(is_deleted,0)=0 order by [name]";
    }
}
