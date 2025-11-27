using System.ComponentModel.DataAnnotations;

namespace RestApi.DTOs
{
    public class UserDTO
    {
        [Required]
        public string UserName { get; set; }
        [Required]
        [StringLength(30,MinimumLength = 8)]
        public string Password { get; set; }
    }
}
