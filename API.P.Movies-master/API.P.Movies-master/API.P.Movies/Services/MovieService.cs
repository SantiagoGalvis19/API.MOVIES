using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using API.P.Movies.Services.IServices;
using API.P.Movies.Repository.IRepository;
using API.P.Movies.DAL.Models;
using API.P.Movies.DAL.Models.Dtos;
using API.P.Movies;
using System.Linq;

namespace API.P.Movies.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _repo;
        public MovieService(IMovieRepository repo)
        {
            _repo = repo;
        }

        public async Task<Response<MovieDto>> CreateMovieAsync(MovieCreateUpdateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name) || dto.Name.Length > 100)
                return Response<MovieDto>.Fail("Name inválido", 400);

            if (dto.Duration <= 0)
                return Response<MovieDto>.Fail("Duration inválido", 400);

            if (string.IsNullOrWhiteSpace(dto.Clasification) || dto.Clasification.Length > 10)
                return Response<MovieDto>.Fail("Clasification inválido", 400);

            var entity = new Movie
            {
                Name = dto.Name,
                Duration = dto.Duration,
                Clasification = dto.Clasification,
                ReleaseDate = dto.ReleaseDate,
                CategoryId = dto.CategoryId,
                Description = dto.Description,
                Rating = dto.Rating
            };

            var created = await _repo.CreateMovieAsync(entity);

            var movieDto = new MovieDto
            {
                Id = created.Id,
                Name = created.Name,
                Duration = created.Duration,
                Clasification = created.Clasification,
                ReleaseDate = created.ReleaseDate,
                CategoryId = created.CategoryId,
                Description = created.Description,
                Rating = created.Rating
            };

            return Response<MovieDto>.Success(movieDto, 201);
        }

        public async Task<Response<bool>> DeleteMovieAsync(int id)
        {
            var exists = await _repo.GetMovieAsync(id);
            if (exists == null) return Response<bool>.Fail("No encontrado", 404);

            var deleted = await _repo.DeleteMovieAsync(id);
            return deleted
                ? Response<bool>.Success(true, 200)
                : Response<bool>.Fail("No se pudo eliminar", 500);
        }

        public async Task<Response<MovieDto>> GetMovieAsync(int id)
        {
            var movie = await _repo.GetMovieAsync(id);
            if (movie == null) return Response<MovieDto>.Fail("No encontrado", 404);

            var dto = new MovieDto
            {
                Id = movie.Id,
                Name = movie.Name,
                Duration = movie.Duration,
                Clasification = movie.Clasification,
                ReleaseDate = movie.ReleaseDate,
                CategoryId = movie.CategoryId,
                Description = movie.Description,
                Rating = movie.Rating
            };

            return Response<MovieDto>.Success(dto, 200);
        }

        public async Task<Response<IEnumerable<MovieDto>>> GetMoviesAsync()
        {
            var movies = await _repo.GetMoviesAsync();
            var dtos = movies.Select(m => new MovieDto
            {
                Id = m.Id,
                Name = m.Name,
                Duration = m.Duration,
                Clasification = m.Clasification,
                ReleaseDate = m.ReleaseDate,
                CategoryId = m.CategoryId,
                Description = m.Description,
                Rating = m.Rating
            });

            return Response<IEnumerable<MovieDto>>.Success(dtos, 200);
        }

        public async Task<Response<MovieDto>> UpdateMovieAsync(int id, MovieCreateUpdateDto dto)
        {
            var movie = await _repo.GetMovieAsync(id);
            if (movie == null) return Response<MovieDto>.Fail("No encontrado", 404);

            if (string.IsNullOrWhiteSpace(dto.Name) || dto.Name.Length > 100)
                return Response<MovieDto>.Fail("Name inválido", 400);

            if (dto.Duration <= 0)
                return Response<MovieDto>.Fail("Duration inválido", 400);

            if (string.IsNullOrWhiteSpace(dto.Clasification) || dto.Clasification.Length > 10)
                return Response<MovieDto>.Fail("Clasification inválido", 400);

            movie.Name = dto.Name;
            movie.Duration = dto.Duration;
            movie.Clasification = dto.Clasification;
            movie.ReleaseDate = dto.ReleaseDate;
            movie.CategoryId = dto.CategoryId;
            movie.Description = dto.Description;
            movie.Rating = dto.Rating;

            var updated = await _repo.UpdateMovieAsync(movie);

            var dtoOut = new MovieDto
            {
                Id = updated.Id,
                Name = updated.Name,
                Duration = updated.Duration,
                Clasification = updated.Clasification,
                ReleaseDate = updated.ReleaseDate,
                CategoryId = updated.CategoryId,
                Description = updated.Description,
                Rating = updated.Rating
            };

            return Response<MovieDto>.Success(dtoOut, 200);
        }
    }
}
