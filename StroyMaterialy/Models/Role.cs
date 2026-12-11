using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StroyMaterialy.Models
{
    [Table("Roles")]
    public class Role
    {
        public Role() { Users = new HashSet<User>(); }
        [Key]
        public int RoleId { get; set; }
        [Required, StringLength(50)]
        public string Name { get; set; }
        public virtual ICollection<User> Users { get; set; }
    }
}
