using Microsoft.AspNetCore.Mvc.ModelBinding;
using RestApi.Base;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RestApi.Models
{
    public class Student : BaseCore
    {
        [Required, StringLength(50)]
        public string FirstName { get; set; }

        [Required, StringLength(50)]
        public string LastName { get; set; }

        [Range(5, 100)]
        public int Age { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        // Navigation property (many-to-many with Subject)
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

        // Not included in ef columns , as it is readonly property and has no set option
        public string FullName => $"{FirstName} {LastName}";
    }
}
