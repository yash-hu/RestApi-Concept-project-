using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Globalization;
using System.Text.Json.Serialization;

namespace RestApi.Base
{
    public abstract class AuditableEntity
    {
        [JsonIgnore]
        public DateTime AddedOn { get; set; }
        [JsonIgnore]
        public DateTime EditedOn { get; set; }
        [JsonIgnore]
        public string CreatedBy { get; set; } = string.Empty;
        [JsonIgnore]
        public string ModifiedBy { get; set; } = string.Empty;
        public string AddedOnString => AddedOn.ToString("dd/MMM/yyyy", CultureInfo.InvariantCulture);
        public string EditedOnString => EditedOn.ToString("dd/MMM/yyyy", CultureInfo.InvariantCulture);
    }
}
