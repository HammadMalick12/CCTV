using Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DTO.DTOs.Common
{
    public class PaginationParamsDTO
    {
        private const int MaxPageSize = 100;
        public int PageNumber { get; set; } = 1;
        private int _pageSize = 10;
        public int PageSize { get { return _pageSize; } set { _pageSize = value > MaxPageSize ? MaxPageSize : value; } }
        public string SortColumn { get; set; }
        public string SortOrder { get; set; }
        public string[] ExtraParams { get; set; }

    }

    public static class StringPaginationExtensions
    {
        public static string AppendPagination(this string source)
        {
            return $"{source}\r\nOFFSET (@offset) ROWS\r\nFETCH NEXT (@pageSize) ROWS ONLY";
        }
        public static string AppendSearchCriteria<T>(this string source, string searchTerm)
        {
            PropertyInfo[] properties = typeof(T).GetProperties();
            var searchableProperties = properties.Where(prop => Attribute.IsDefined(prop, typeof(CustomEntityAttribute)));
            StringBuilder searchCriteria = new StringBuilder();
            var entityAttribute = (CustomEntityAttribute)Attribute.GetCustomAttribute(typeof(T), typeof(CustomEntityAttribute));
            string entityAlias = "";
            if (entityAttribute != null)
            {
                entityAlias = $"{entityAttribute.AliasName}.";
            }
            foreach (var prop in searchableProperties)
            {
                var fieldName = $"{entityAlias}{prop.Name}";
                var fieldAttribute = (CustomEntityAttribute)Attribute.GetCustomAttribute(prop, typeof(CustomEntityAttribute));
                if (!string.IsNullOrEmpty(fieldAttribute.ActualFieldName))
                {
                    fieldName = fieldAttribute.ActualFieldName;
                }
                if (prop.PropertyType.FullName.Contains("DateTime"))
                {
                    searchCriteria.Append($"CONVERT(varchar, {fieldName}, 101) like '%{searchTerm.Trim()}%'");
                }
                else
                {
                    searchCriteria.Append($"{fieldName} like '%{searchTerm.Trim()}%'");
                }

                if (prop != searchableProperties.Last())
                {
                    searchCriteria.Append(" OR ");
                }
            }


            return source.Replace("[SEARCHCRITERIA]", $"({searchCriteria.ToString()})");
        }

    }
}
