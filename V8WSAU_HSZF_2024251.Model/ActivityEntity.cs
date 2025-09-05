using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace V8WSAU_HSZF_2024251.Model
{
    public class ActivityEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ActivityId { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        [StringLength(100)]
        public string Type { get; set; }

        [StringLength(1000)]
        public string? Comments { get; set; }

        public int? FoodEntityFK { get; set; }
        public float? Consumed {  get; set; }

        [Required]
        public int PetEntityFK { get; set; }

        public override string ToString()
        {
            string activity = $@"Id: {ActivityId} Type: {Type}, Date: {Date}, PetId: {PetEntityFK}";
            if(Type == "feeding" || Type == "Feeding")
            {
                activity += $@"FoodId: {FoodEntityFK}, Consumed: {Consumed}";
            }
            return activity;
        }
    }
}
