using Microsoft.AspNetCore.Mvc;
using MovieHubApi.Models;
using MovieHubApi.Services;

namespace MovieHubApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SeriesController : ControllerBase
    {
        private readonly MovieService _service;

        public SeriesController(MovieService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<ApiResponse<List<Serie>>> GetAll()
        {
            var series = _service.GetAllSeries();
            return Ok(new ApiResponse<List<Serie>>
            {
                Success = true,
                Message = "Séries retornadas com sucesso",
                Data = series,
                TotalCount = series.Count
            });
        }

        [HttpGet("{id}")]
        public ActionResult<ApiResponse<Serie>> GetById(int id)
        {
            var serie = _service.GetSerieById(id);
            if (serie == null)
                return NotFound(new ApiResponse<Serie>
                {
                    Success = false,
                    Message = "Série não encontrada"
                });

            return Ok(new ApiResponse<Serie>
            {
                Success = true,
                Message = "Série retornada com sucesso",
                Data = serie,
                TotalCount = 1
            });
        }

        [HttpGet("search")]
        public ActionResult<ApiResponse<List<Serie>>> Search([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return BadRequest(new ApiResponse<List<Serie>>
                {
                    Success = false,
                    Message = "Query de busca não pode ser vazia"
                });

            var series = _service.SearchSeries(query);
            return Ok(new ApiResponse<List<Serie>>
            {
                Success = true,
                Message = $"{series.Count} série(s) encontrada(s)",
                Data = series,
                TotalCount = series.Count
            });
        }

        [HttpGet("top-rated")]
        public ActionResult<ApiResponse<List<Serie>>> GetTopRated()
        {
            var series = _service.GetTopRatedSeries();
            return Ok(new ApiResponse<List<Serie>>
            {
                Success = true,
                Message = "Top séries retornadas",
                Data = series,
                TotalCount = series.Count
            });
        }
    }
}