
using System.ComponentModel.DataAnnotations;

namespace TP2_EFCore.Models
{
    public class MembershipType
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; } = "";

        public int DiscountPercent { get; set; }
    }
}
