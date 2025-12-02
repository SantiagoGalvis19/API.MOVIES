using System;
using System.ComponentModel.DataAnnotations;

namespace API.P.Movies.DAL.Models.Dtos
{
    public class MovieCreateUpdateDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        public int Duration { get; set; }

        [Required]
        [MaxLength(10)]
        public string Clasification { get; set; }

        public DateTime? ReleaseDate { get; set; }
        public int? CategoryId { get; set; }
        public string Description { get; set; }
        public decimal? Rating { get; set; }
    }

}
