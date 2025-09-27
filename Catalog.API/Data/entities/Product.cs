using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Catalog.API.Data.entities
{
    public class Product
    {
        public Product(string name, int count)
        {
                Name = name;
                Count = count;  
        }
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Name { get; set; }
        public int Count { get; set; }
    }
}
