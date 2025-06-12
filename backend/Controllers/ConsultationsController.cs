using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backend.Data;
using backend.Models;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Text.RegularExpressions;

namespace backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConsultationsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ConsultationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Consultations
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Consultation>>> GetConsultations()
        {
            return await _context.Consultations.Include(c => c.Patient).ToListAsync();
        }

        // GET: api/Consultations/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Consultation>> GetConsultation(int id)
        {
            var consultation = await _context.Consultations.Include(c => c.Patient).FirstOrDefaultAsync(c => c.Id == id);

            if (consultation == null)
            {
                return NotFound();
            }

            return consultation;
        }

        // GET: api/Consultations/ByPatient/5
        [HttpGet("ByPatient/{patientId}")]
        public async Task<ActionResult<IEnumerable<Consultation>>> GetConsultationsByPatient(int patientId)
        {
            return await _context.Consultations.Where(c => c.PatientId == patientId).Include(c => c.Patient).ToListAsync();
        }

        // POST: api/Consultations
        [HttpPost]
        public async Task<ActionResult<Consultation>> PostConsultation(ConsultationCreateDto consultationDto)
        {
            string? attachmentPath = null;

            if (consultationDto.AttachmentFile != null && consultationDto.AttachmentFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                string sanitizedFileName = Regex.Replace(consultationDto.AttachmentFile.FileName, "[^a-zA-Z0-9_.-]", "_");
                var uniqueFileName = Guid.NewGuid().ToString() + "_" + sanitizedFileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await consultationDto.AttachmentFile.CopyToAsync(stream);
                }
                attachmentPath = $"/Uploads/{Uri.EscapeDataString(uniqueFileName)}";
            }

            var consultation = new Consultation
            {
                PatientId = consultationDto.PatientId,
                Date = consultationDto.Date,
                Notes = consultationDto.Notes,
                Status = consultationDto.Status,
                Attachments = attachmentPath ?? string.Empty // Assign the path or empty string
            };

            // Find the associated Patient and attach it to the consultation
            var patient = await _context.Patients.FindAsync(consultation.PatientId);
            if (patient == null)
            {
                return BadRequest("Patient not found.");
            }
            consultation.Patient = patient;

            _context.Consultations.Add(consultation);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetConsultation", new { id = consultation.Id }, consultation);
        }

        // PUT: api/Consultations/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutConsultation(int id, Consultation consultation)
        {
            if (id != consultation.Id)
            {
                return BadRequest();
            }

            _context.Entry(consultation).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ConsultationExists(id))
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

        // DELETE: api/Consultations/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteConsultation(int id)
        {
            var consultation = await _context.Consultations.FindAsync(id);
            if (consultation == null)
            {
                return NotFound();
            }

            _context.Consultations.Remove(consultation);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ConsultationExists(int id)
        {
            return _context.Consultations.Any(e => e.Id == id);
        }
    }
}
