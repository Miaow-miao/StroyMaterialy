using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StroyMaterialy.Models
{
    [Table("Users")]
    public class User
    {
        public User() { Orders = new HashSet<CustomerOrder>(); }
        [Key]
        public int UserId { get; set; }
        [Required, StringLength(150)]
        public string FullName { get; set; }
        [Required, StringLength(120)]
        public string Login { get; set; }
        [Required, StringLength(100)]
        public string Password { get; set; }
        public int RoleId { get; set; }
        public virtual Role Role { get; set; }
        public virtual ICollection<CustomerOrder> Orders { get; set; }
    }
}
