using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Model.Models
{
    public class user
    {
        [Key]
        public int user_id { get; set; }

        [Required, StringLength(50), Index(IsUnique = true)]
        public string login { get; set; }

        [Required, StringLength(100, MinimumLength = 8)]
        public string password { get; set; }

        [Required, StringLength(100)]
        public string first_name { get; set; }

        [StringLength(100)]
        public string last_name { get; set; }

        [StringLength(100)]
        public string middle_name { get; set; }

        [StringLength(255), Index(IsUnique = true)]
        public string email { get; set; }

        [StringLength(20), Index(IsUnique = true)]
        public string phone { get; set; }

        public DateTime? registration_date { get; set; }

        public virtual ICollection<order> orders { get; set; }
    }
}
