using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V8WSAU_HSZF_2024251.Model
{
    public class FoodEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FoodId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [StringLength(10)]
        public string UnitOfMeasurement { get; set; }

        [Required]
        public float Quantity { get; set; }

        public float? WarningThreshold { get; set; }

        public override string ToString()
        {
            string foods = $@"Id: {FoodId} Name: {Name}, Quantity: {Quantity}{UnitOfMeasurement}, Warning threshold: {WarningThreshold}";
            return foods;
        }
    }
}
