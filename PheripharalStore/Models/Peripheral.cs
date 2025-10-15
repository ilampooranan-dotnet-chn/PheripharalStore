using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace PheripharalStore.Models
{
    public class Peripheral
    {
        [Key] 
        public int Id { get; set; }

        [Required] 
        [StringLength(100)] 
        public string Name { get; set; }

        [Required]
        [StringLength(50)]
        public string Category { get; set; }

        [Range(0, int.MaxValue)]
        public int QuantityInStock { get; set; }

        [Required]
        [Range(0.01, (double)decimal.MaxValue)]
        [Column(TypeName = "decimal(18,2)")] 
        public decimal Price { get; set; }

        public DateTime AddedDate { get; set; }
    }
}
