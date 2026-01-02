using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MultiTenantDemo
{
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // This tells EF not to send this value
        public int ProductId { get; set; }

        //You don't want EF Core to try and insert a Guid.Empty into the TenantId column and hence mark it as Computed
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public Guid TenantId { get; set; }

        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}
