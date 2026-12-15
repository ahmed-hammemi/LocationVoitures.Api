
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LocationVoitures.Api.Models
{
    public class CategoryVoiture
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le libellé de la catégorie est obligatoire.")]
        [StringLength(50, MinimumLength = 2)]
        [Display(Name = "Libellé de la catégorie")]
        public string Libelle { get; set; } = string.Empty;

        [StringLength(250)]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Display(Name = "URL de l'image")]
        public string? ImageUrl { get; set; }

        public ICollection<Voiture> Voitures { get; set; }
            = new List<Voiture>();
    }
}