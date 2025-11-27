using RestApi.Base;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RestApi.Models
{
    public class Subject:BaseCore
    {
        [Required, StringLength(100)]
        public string Name { get; set; }

        [StringLength(300)]
        public string Description { get; set; }

        // Navigation property (many-to-many with Student)
        [JsonIgnore]
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
