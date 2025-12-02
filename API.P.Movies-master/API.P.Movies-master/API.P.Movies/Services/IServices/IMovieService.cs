using System.Collections.Generic;
using System.Threading.Tasks;
using API.P.Movies.DAL.Models.Dtos;
using API.P.Movies;

namespace API.P.Movies.Services.IServices
{
    public interface IMovieService
    {
        Task<Response<IEnumerable<MovieDto>>> GetMoviesAsync();
        Task<Response<MovieDto>> GetMovieAsync(int id);
        Task<Response<MovieDto>> CreateMovieAsync(MovieCreateUpdateDto dto);
        Task<Response<MovieDto>> UpdateMovieAsync(int id, MovieCreateUpdateDto dto);
        Task<Response<bool>> DeleteMovieAsync(int id);
    }
}
