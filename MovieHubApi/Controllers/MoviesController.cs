using Microsoft.AspNetCore.Mvc;
using MovieHubApi.Models;
using MovieHubApi.Services;

namespace MovieHubApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MoviesController : ControllerBase
    {
        private readonly MovieService _service;

        public MoviesController(MovieService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<ApiResponse<List<Movie>>> GetAll()
        {
            var movies = _service.GetAllMovies();
            return Ok(new ApiResponse<List<Movie>>
            {
                Success = true,
                Message = "Filmes retornados com sucesso",
                Data = movies,
                TotalCount = movies.Count
            });
        }

        [HttpGet("{id}")]
        public ActionResult<ApiResponse<Movie>> GetById(int id)
        {
            var movie = _service.GetMovieById(id);
            if (movie == null)
                return NotFound(new ApiResponse<Movie>
                {
                    Success = false,
                    Message = "Filme não encontrado"
                });

            return Ok(new ApiResponse<Movie>
            {
                Success = true,
                Message = "Filme retornado com sucesso",
                Data = movie,
                TotalCount = 1
            });
        }

        [HttpGet("search")]
        public ActionResult<ApiResponse<List<Movie>>> Search([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return BadRequest(new ApiResponse<List<Movie>>
                {
                    Success = false,
                    Message = "Query de busca não pode ser vazia"
                });

            var movies = _service.SearchMovies(query);
            return Ok(new ApiResponse<List<Movie>>
            {
                Success = true,
                Message = $"{movies.Count} filme(s) encontrado(s)",
                Data = movies,
                TotalCount = movies.Count
            });
        }

        [HttpGet("top-rated")]
        public ActionResult<ApiResponse<List<Movie>>> GetTopRated()
        {
            var movies = _service.GetTopRatedMovies();
            return Ok(new ApiResponse<List<Movie>>
            {
                Success = true,
                Message = "Top filmes retornados",
                Data = movies,
                TotalCount = movies.Count
            });
        }
    }
}