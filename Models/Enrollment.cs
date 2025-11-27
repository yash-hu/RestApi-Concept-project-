using Microsoft.AspNetCore.Mvc.ModelBinding;
using RestApi.Base;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace RestApi.Models
{
    public class Enrollment:BaseCore
    {
        [ForeignKey(nameof(Student))]
        public int StudentId { get; set; }

        [ForeignKey(nameof(Subject))]
        public int SubjectId { get; set; }

        public double? Grade { get; set; }

        // Navigation properties
        [ReadOnly(true)]
        public Student? Student { get; set; }
        [ReadOnly(true)]
        public Subject? Subject { get; set; }
    }
}
