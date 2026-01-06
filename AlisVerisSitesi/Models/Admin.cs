using System.ComponentModel.DataAnnotations;

namespace AlisVerisSitesi.Models
{
    public class Admin
    {
        [Key]
        public int AdminId { get; set; }
        public string AdminName { get; set; }
        public string AdminPass { get; set; }
    }
}
