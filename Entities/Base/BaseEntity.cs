using Dapper.Contrib.Extensions;
using Newtonsoft.Json;

namespace Entities.Base
{
    public abstract class BaseEntity
    {
        [JsonIgnore]
        public DateTime Create_date { get; set; }
        [JsonIgnore]
        public long Created_by { get; set; }
        [JsonIgnore]
        public DateTime? Update_date { get; set; }
        [JsonIgnore]
        public long? Updated_by { get; set; }
    }

    [AttributeUsage(AttributeTargets.All)]
    public class CustomEntityAttribute : Attribute
    {
        public bool IsSearchable { get; set; }
        public string AliasName { get; set; }
        public string ActualFieldName { get; set; }
    }
}
