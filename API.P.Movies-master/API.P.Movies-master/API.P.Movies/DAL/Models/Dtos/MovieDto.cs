using System;

namespace API.P.Movies.DAL.Models.Dtos
{
    public class MovieDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Duration { get; set; }
        public string Clasification { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public int? CategoryId { get; set; }
        public string Description { get; set; }
        public decimal? Rating { get; set; }
    }
}
