using RestApi.Base;
using System.ComponentModel.DataAnnotations;

namespace RestApi.Models
{
    public class User: BaseCore
    {
        [Required]
        public string UserName { get; set; }
        public byte[] PasswordHash { get; set; } 
        public byte[] PasswordSalt { get; set; } 
        public bool IsAdmin { get; set; }
    }
}
