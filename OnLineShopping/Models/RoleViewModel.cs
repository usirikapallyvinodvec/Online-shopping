using System.ComponentModel.DataAnnotations;

namespace OnLineShopping.Models
{
    public class RoleViewModel
    {
        [Key] 
        public int Id { get; set; }
        
        [Required]
        public string RoleName { get; set; }
    }
}
