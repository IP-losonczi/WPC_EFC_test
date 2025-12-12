using System.ComponentModel.DataAnnotations.Schema;

namespace WPF_EFC.Models {
    public class Product {

        public int Id { get; set; }

        public string Name { get; set; } = null;

        [Column(TypeName = "decimal(6, 2)")]
        public decimal Price { get; set; }


        public override string ToString() {
            return $"{Id}_{Name}_{Price}";
        }

    }
}