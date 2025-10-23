using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace isgasoir.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentApi : ControllerBase
    {
        IUnitOfWork unitOfWork { get; set; }

        public StudentApi(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }
        [HttpGet(Name = "studants")]
        public List<Studant> getstudents()
        {
            return unitOfWork.studantRepository.findAll();
        }

        [HttpGet("{id}")]
        public ActionResult<Studant> getstudent(long id)
        {
            var s = unitOfWork.studantRepository.findById(id);
            if (s == null) return NotFound();
            return s;
        }

        [HttpPost]
        public ActionResult<Studant> addStudent([FromBody] CreateStudentRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Nom) || string.IsNullOrWhiteSpace(req.Prenom) || string.IsNullOrWhiteSpace(req.Gender))
                return BadRequest("Nom, Prenom, Gender requis");
            var s = new Studant
            {
                Nom = req.Nom,
                Prenom = req.Prenom,
                Gender = req.Gender,
                Date = req.Date == default ? DateTime.UtcNow : req.Date
            };
            unitOfWork.studantRepository.add(s);
            unitOfWork.complete();
            return CreatedAtAction(nameof(getstudent), new { id = s.Id }, s);
        }

        public class CreateStudentRequest
        {
            public string Nom { get; set; } = string.Empty;
            public string Prenom { get; set; } = string.Empty;
            public DateTime Date { get; set; }
            public string Gender { get; set; } = string.Empty;
        }
    }
}
