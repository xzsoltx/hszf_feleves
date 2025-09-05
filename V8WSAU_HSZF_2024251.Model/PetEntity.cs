using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace V8WSAU_HSZF_2024251.Model
{
    public class PetEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PetId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [StringLength(50)]
        public string Sex { get; set; }

        [Required]
        [StringLength(100)]
        public string Species { get; set; }

        [Required]
        public int Age { get; set; }

        [Required]
        [StringLength(100)]
        public string LivingSpace {  get; set; }
        public override string ToString()
        {
            string pets = $@"Id: {PetId} Name: {Name}, Sex: {Sex}, Species: {Species}, Age: {Age}, LivingSpace: {LivingSpace}";
            return pets;

        }
    }
}
