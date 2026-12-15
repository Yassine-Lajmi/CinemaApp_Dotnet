
namespace TP2_EFCore.Models
{
    public class Rental
    {
        public int Id { get; set; }

        // Référence logique vers un film dans une autre base
        public int MovieId { get; set; }

        public int CustomerId { get; set; }

        public Customer? Customer { get; set; }

        public DateTime RentedAt { get; set; }
    }
}
