using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using isgasoir.Services.ServiceApi;

namespace isgasoir.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ActivitesController : ControllerBase
    {
        private readonly IUnitOfWork _uow;
        private readonly LLMApi _llm;
        public ActivitesController(IUnitOfWork uow, LLMApi llm)
        {
            _uow = uow;
            _llm = llm;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Activite>> GetAll()
        {
            var items = _uow.activiteRepository.Query.Include(a => a.Chapitre).ToList();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public ActionResult<Activite> Get(long id)
        {
            var item = _uow.activiteRepository.Query.Include(a => a.Chapitre).FirstOrDefault(a => a.Id == id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost("generate-structured")]
        public async Task<ActionResult<ActivityGenResult>> Generate([FromBody] GenerateRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Subject)) return BadRequest("subject required");
            var type = (req.Type ?? "TD").ToUpperInvariant();
            if (type != "TD" && type != "TP") type = "TD";
            var result = await _llm.GenerateActiviteAsync(req.Subject, type);
            result.Type = type;
            return Ok(result);
        }

        [HttpPost("validate")] 
        public ActionResult<Activite> ValidateAndSave([FromBody] ValidateRequest req)
        {
            if (req.ChapitreId <= 0) return BadRequest("ChapitreId is required");
            var exists = _uow.chapitreRepository.findById(req.ChapitreId);
            if (exists == null) return NotFound($"Chapitre {req.ChapitreId} not found");
            var entity = new Activite
            {
                ChapitreId = req.ChapitreId,
                Type = string.IsNullOrWhiteSpace(req.Type) ? "TD" : req.Type!.ToUpperInvariant(),
                Title = req.Title ?? string.Empty,
                Description = req.Description ?? string.Empty,
                Consignes = req.Consignes ?? string.Empty
            };
            _uow.activiteRepository.add(entity);
            _uow.complete();
            return CreatedAtAction(nameof(Get), new { id = entity.Id }, entity);
        }

        public class GenerateRequest { public string Subject { get; set; } = string.Empty; public string? Type { get; set; } }
        public class ValidateRequest
        {
            public long ChapitreId { get; set; }
            public string? Type { get; set; }
            public string? Title { get; set; }
            public string? Description { get; set; }
            public string? Consignes { get; set; }
        }
    }
}