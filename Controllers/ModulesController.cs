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
    public class ModulesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly LLMApi _llm;

        public ModulesController(IUnitOfWork unitOfWork, LLMApi llm)
        {
            this._unitOfWork = unitOfWork;
            this._llm = llm;
        }

        // GET: api/Modules
        [HttpGet]
        public List<Module> Getmodules()
        {
            if (_unitOfWork.moduleRepository == null)
            {
                return null; // NotFound();
            }
            return _unitOfWork.moduleRepository.findAll();
        }

        // GET: api/Modules/5
        [HttpGet("{id}")]
        public ActionResult<Module> GetModule(long id)
        {
            if (_unitOfWork.moduleRepository == null)
            {
                return NotFound();
            }
            var @module = _unitOfWork.moduleRepository.findById(id);

            if (@module == null)
            {
                return NotFound();
            }

            return @module;
        }

        [HttpGet("/search")]
        public ActionResult<List<Module>> GetModuleByName(string name)
        {
            if (_unitOfWork.moduleRepository == null)
            {
                return NotFound();
            }
            var @listmodule = _unitOfWork.moduleRepository.findByCretiria(m => m.Name.ToLower().Contains(name.ToLower())).ToList();

            if (@listmodule == null)
            {
                return NotFound();
            }

            return @listmodule;
        }

        // POST: api/Modules/{idsem}
        [HttpPost("{idsem}")]
        public ActionResult<Module> PostModule([FromBody] CreateModuleRequest req, long idsem)
        {
            if (_unitOfWork.moduleRepository == null)
            {
                return Problem("Entity set 'ApplicationContext.modules'  is null.");
            }
            if (string.IsNullOrWhiteSpace(req.Name)) return BadRequest("Name is required");

            var sem = _unitOfWork.semestreRepository.findById(idsem);
            if (sem == null) return NotFound($"Semestre {idsem} not found");

            var module = new Module { Name = req.Name, Coiff = req.Coiff, Sem = sem };
            _unitOfWork.moduleRepository.add(module);
            _unitOfWork.complete();

            return CreatedAtAction("GetModule", new { id = module.Id }, module);
        }

        [HttpPost("generate-structured")]
        public async Task<ActionResult<ModuleGenResult>> Generate([FromBody] GenerateRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Subject)) return BadRequest("subject required");
            var result = await _llm.GenerateModuleAsync(req.Subject);
            return Ok(result);
        }

        [HttpPost("validate")]
        public ActionResult<Module> ValidateAndSave([FromBody] ValidateRequest req)
        {
            if (req.SemestreId <= 0) return BadRequest("SemestreId is required");
            var sem = _unitOfWork.semestreRepository.findById(req.SemestreId);
            if (sem == null) return NotFound($"Semestre {req.SemestreId} not found");
            var m = new Module { Name = req.Name ?? string.Empty, Coiff = req.Coiff, Sem = sem };
            _unitOfWork.moduleRepository.add(m);
            _unitOfWork.complete();
            return CreatedAtAction(nameof(GetModule), new { id = m.Id }, m);
        }

        public class GenerateRequest { public string Subject { get; set; } = string.Empty; }
        public class ValidateRequest { public long SemestreId { get; set; } public string? Name { get; set; } public double Coiff { get; set; } = 1; }
        public class CreateModuleRequest { public string Name { get; set; } = string.Empty; public double Coiff { get; set; } = 1; }
    }
}
