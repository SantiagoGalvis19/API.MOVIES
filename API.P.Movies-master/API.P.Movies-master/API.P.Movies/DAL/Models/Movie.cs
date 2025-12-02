using System.ComponentModel.DataAnnotations;

namespace API.P.Movies.DAL.Models
{
    public class Movie : AuditBase
    {
            public int Id { get; set; }

            // Requerido, max 100
            public string Name { get; set; }

            // Requerido (por ejemplo minutos)
            public int Duration { get; set; }

            // Requerido, max 10
            public string Clasification { get; set; }

            // Opcional
            public DateTime? ReleaseDate { get; set; }

            // FK a Category (opcional según tu DB)
            public int? CategoryId { get; set; }
            public Category Category { get; set; }

            // Campos adicionales
            public string Description { get; set; }
            public decimal? Rating { get; set; }
        }
    }
