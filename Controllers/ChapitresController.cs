using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using isgasoir;
using isgasoir.Services.ServiceApi;

namespace isgasoir.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChapitresController : ControllerBase
    {
       
        private readonly IUnitOfWork _unitOfWork;
       private readonly LLMApi _llmApi;

        public ChapitresController(IUnitOfWork unitOfWork, LLMApi llm)
        {
            _unitOfWork = unitOfWork;
            _llmApi = llm;

        }


        // GET: api/Chapitres
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Chapitre>>> Getchapitres()
        {
            if (_unitOfWork.chapitreRepository == null)
            {
                return NotFound();
            }
            return await Task.FromResult(_unitOfWork.chapitreRepository.findAll());
        }

        // GET: api/Chapitres/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Chapitre>> GetChapitre(long id)
        {
          if (_unitOfWork.chapitreRepository == null)
          {
              return NotFound();
          }
            var chapitre = _unitOfWork.chapitreRepository.findById(id);

            if (chapitre == null)
            {
                return NotFound();
            }

            return await Task.FromResult(chapitre);
        }

        // PUT: api/Chapitres/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutChapitre(long id, Chapitre chapitre)
        {
            if (id != chapitre.Id)
            {
                return BadRequest();
            }

            try
            {
                await Task.Run(() =>
                {
                     _unitOfWork.chapitreRepository.update(chapitre);
                    _unitOfWork.complete();
                });
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ChapitreExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Chapitres
        [HttpPost("{idm}")]
        public async Task<ActionResult<Chapitre>> PostChapitre(Chapitre chapitre, long idm)
        {
            if (_unitOfWork.chapitreRepository == null)
            {
                return Problem("Entity set 'ApplicationContext.chapitres'  is null.");
            }
            await Task.Run(() =>
            {
                Module? mod = _unitOfWork.moduleRepository.findById(idm);
                if (mod != null)
                {
                    chapitre.Module = mod;
                    chapitre.ModuleId = mod.Id;
                }
                _unitOfWork.chapitreRepository.add(chapitre);
                _unitOfWork.complete();
            });

            return CreatedAtAction("GetChapitre", new { id = chapitre.Id }, chapitre);
        }

        // DELETE: api/Chapitres/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteChapitre(long id)
        {
            if (_unitOfWork.chapitreRepository == null)
            {
                return NotFound();
            }
            var chapitre = await Task.Run(() => _unitOfWork.chapitreRepository.findById(id));
            if (chapitre == null)
            {
                return NotFound();
            }

            await Task.Run(() => {
                _unitOfWork.chapitreRepository.remove(chapitre);
                _unitOfWork.complete();
            });

            return NoContent();
        }

        private bool ChapitreExists(long id)
        {
            return (_unitOfWork.chapitreRepository.Query?.Any(e => e.Id == id)).GetValueOrDefault();
        }

        // Old generate kept for compatibility
        [HttpGet("generate")]
        public async Task<IActionResult> Generate(string prompt)
        {
            var result = await _llmApi.GenerateTextAsync(prompt);
            return Ok(result);
        }

        // New structured generation endpoint
        [HttpPost("generate-structured")]
        public async Task<ActionResult<ChapterGenResult>> GenerateStructured([FromBody] GenerateRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Subject)) return BadRequest("subject required");
            var result = await _llmApi.GenerateChapitreAsync(req.Subject);
            return Ok(result);
        }

        // Validate and persist generated chapter
        [HttpPost("validate")] 
        public async Task<ActionResult<Chapitre>> ValidateAndSave([FromBody] ValidateChapterRequest req)
        {
            if (req.ModuleId == null || req.ModuleId <= 0)
                return BadRequest("ModuleId is required");

            var module = _unitOfWork.moduleRepository.findById(req.ModuleId.Value);
            if (module == null) return NotFound($"Module {req.ModuleId} not found");

            var chapitre = new Chapitre
            {
                Title = req.Title ?? string.Empty,
                Description = req.Description,
                Objectifs = req.Objectifs,
                Content = req.Content ?? string.Empty,
                Duree = req.Duree ?? 0,
                ModuleId = req.ModuleId.Value,
                Module = module
            };

            await Task.Run(() =>
            {
                _unitOfWork.chapitreRepository.add(chapitre);
                _unitOfWork.complete();
            });
            return CreatedAtAction(nameof(GetChapitre), new { id = chapitre.Id }, chapitre);
        }

        public class GenerateRequest { public string Subject { get; set; } = string.Empty; }
        public class ValidateChapterRequest
        {
            public string? Title { get; set; }
            public string? Description { get; set; }
            public string? Objectifs { get; set; }
            public string? Content { get; set; }
            public double? Duree { get; set; }
            public long? ModuleId { get; set; }
        }
    }
}
