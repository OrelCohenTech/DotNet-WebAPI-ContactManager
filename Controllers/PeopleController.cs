using Microsoft.AspNetCore.Mvc;
using MegaTec_Task.Models;
using MegaTec_Task.Services;
using MegaTec_Task.Data;

namespace MegaTec_Task.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PeopleController : ControllerBase
    {
        private readonly PersonService _service;
        private readonly AppDbContext _context;

        public PeopleController(PersonService service, AppDbContext context)
        {
            _service = service;
            _context = context;
        }

        // שליפת רשימה עם תמיכה בחיפוש וסינון סטטוס (דרישה 13, 14, 24)
        [HttpGet]
        public async Task<IActionResult> GetPeople([FromQuery] string? name, [FromQuery] bool? isActive)
        {
            var people = await _service.GetPeopleAsync(name, isActive);
            return Ok(people);
        }

        // יצירת אדם חדש עם פיצול שם (דרישה 8, 23)
        [HttpPost]
        public async Task<IActionResult> CreatePerson([FromForm] Person person, IFormFile? image)
        {
            if (image != null && image.Length > 0)
            {
                var uploads = Path.Combine("wwwroot", "uploads");
                if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);
                
                var filePath = Path.Combine(uploads, image.FileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }
                person.ImagePath = filePath;
            }

            _context.People.Add(person);
            await _context.SaveChangesAsync();
            return Ok(person);
        }

        // ייצוא ל-PDF (דרישה 15)
        [HttpGet("export")]
        public async Task<IActionResult> ExportToPdf()
        {
            // כאן אנחנו מעבירים null כדי לשלוף את כולם לייצוא
            var people = await _service.GetPeopleAsync(null, null);
            var pdfData = _service.GeneratePdf(people);
            return File(pdfData, "application/pdf", "PeopleList.pdf");
        }
    }
}