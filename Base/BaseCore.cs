using System.ComponentModel.DataAnnotations;

namespace RestApi.Base
{
    public class BaseCore : AuditableEntity
    {
        [Key]
        public int Id { get; set; }
    }
}
