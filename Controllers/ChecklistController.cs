using ChecklistWebApi.Data;
using ChecklistWebApi.Models;
using ChecklistWebApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Text.Json;

namespace ChecklistWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChecklistController : ControllerBase
    {
        private readonly ChecklistService _service;
        private readonly ChecklistDbContext _dbContext;
        public ChecklistController(ChecklistService service, ChecklistDbContext _db)
        {
            _service = service;
            _dbContext = _db;
        }
        private static readonly Dictionary<string, Checklists> _forms = new();

        [HttpGet("ping")]
        public IActionResult Ping()
        {
            return Ok(new
            {
                status = "OK",
                timestamp = DateTime.UtcNow
            });
        }

        [HttpGet("GetChecklistById/{checklistId}")]
        public async Task<IActionResult> GetChecklistById(string checklistId)
        {
            var form = await _service.GetChecklistAsync(checklistId);
            if (form == null) return NotFound();
            return Ok(form);

        }
        [HttpGet("GetChecklistById/{checklistId}/version/{version}")]
        public async Task<IActionResult> GetChecklistByIdNVersion(string checklistId, decimal version)
        {
            var form = await _service.GetChecklistAsync(checklistId, version);
            if (form == null)
                return NotFound();
            return Ok(form);
        }

        [HttpPost("SaveChecklist")]
        public async Task<IActionResult> SaveChecklist([FromBody] object model)
        {
            JsonElement element = (JsonElement)model;
            string json = element.GetRawText();
            var result = JsonConvert.DeserializeObject<Checklists>(json);
            var savedChecklist = await _service.SaveChecklistAsync(result);
            return Ok(new { Status = "Success", formId = savedChecklist.ChecklistId });
        }

        [HttpPost("Update/{checklistId}")]
        public async Task<IActionResult> UpdateChecklist(string checklistId,  [FromBody] Checklists updatedChecklist)
        {
            updatedChecklist.ChecklistId = checklistId;
            var res = await _service.DeactivateChecklistsAsync(checklistId);
            var result = await _service.UpdateChecklistAsync(updatedChecklist);

            return Ok(new
            {
                message = "New checklist version created",
                result.ChecklistId,
                result.Version
            });
        }

        //[HttpPost("Update/{checklistId}")]
        //public async Task<IActionResult> UpdateChecklist(string checklistId, [FromBody] Checklists updatedChecklist) 
        //{
        //    var sub = await _service.UpdateChecklistAsync(updatedChecklist);
        //    return Ok(new { message = "Checklist updated successfully", sub.ChecklistId });
        //}

        [HttpPost("Deactivate/{checklistId}")]
        public async Task<IActionResult> DeactivateChecklist(string checklistId)
        {
            var checklist = await _dbContext.Checklists
                .FirstOrDefaultAsync(c => c.ChecklistId == checklistId);
            if (checklist == null)
            {
                return NotFound(new { message = "Checklist not found." });
            }
            checklist.IsActive = false;
            await _dbContext.SaveChangesAsync();
            return Ok(new { message = "Checklist deactivated successfully." });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetChecklistJson(string id)
        {
            var form = await _service.GetChecklistAsync(id);
            if (form == null)
                return NotFound();
            return Content(form.Json, "application/json");
        }

        [HttpGet("GetDetails/{checklistId}")]
        public async Task<IActionResult> GetChecklistDetails(string checklistId)
        {
           
            var checklist = await _dbContext.Checklists
                .FirstOrDefaultAsync(c => c.ChecklistId == checklistId);

            if (checklist == null)
                return NotFound();
            var submissions = await _dbContext.ChecklistSubmissions
                .Where(s => s.ChecklistId == checklistId)
                .Select(s => s.Data)
                .ToListAsync();

            var result = new
            {
                Checklist = checklist,
                Submissions = submissions
            };

            return Ok(result);
        }

      
        [HttpGet("GetDetails/{checklistId}/{version}/{date}")]
        public async Task<IActionResult> GetChecklistDetails(string checklistId, decimal version, string date)
        {
            if (!DateTime.TryParse(date, out DateTime selectedDate))
            {
                return BadRequest("Invalid date format. Expected format: yyyy-MM-dd");
            }
            var checklist = await _dbContext.Checklists
                .FirstOrDefaultAsync(c => c.ChecklistId == checklistId && c.Version == version);

            if (checklist == null)
                return NotFound();
            var submissions = await _dbContext.ChecklistSubmissions
                .Where(s => s.ChecklistId == checklistId && s.SubmittedDate.Date == selectedDate.Date)
                .OrderByDescending(x => x.SubmittedDate)
                .Select(s => s.Data)
                .ToListAsync();

            var result = new
            {
                Checklist = checklist,
                Submissions = submissions
            };

            return Ok(result);
        }

        [HttpPost("submit/{checklistid}/{version}")]
        public async Task<IActionResult> SubmitChecklistVersion(string checklistid,string version, [FromBody] dynamic data)
        {
            var sub = new ChecklistSubmission
            {
                Version = string.IsNullOrEmpty(version) ? 0.0m : Convert.ToDecimal(version),
                ChecklistId = checklistid,
                Data = data.ToString(),
                SubmittedBy = "Test",
            };

            sub = await _service.SubmitChecklistAsync(sub);

            return Ok(new { submissionId = sub.ChecklistId });
        }


        [HttpPost("submit/{checklistid}")]
        public async Task<IActionResult> SubmitChecklist(string checklistid, [FromBody] dynamic data)
        {
            var sub = new ChecklistSubmission
            {
                Version = 9,
                ChecklistId = checklistid,
                Data = data.ToString(),
                SubmittedBy = "Test",
            };

            sub = await _service.SubmitChecklistAsync(sub);

            return Ok(new { submissionId = sub.ChecklistId });
        }

        [HttpGet("submission/{checklistid}")]
        public async Task<IActionResult> GetChecklistSubmission(string checklistid)
        {
            var form = await _service.GetChecklistSubmissionAsync(checklistid);
            if (form == null)
                return NotFound();
            return Content(form.Data, "application/json");
        }

        [HttpGet("GetCategories")]
        public IActionResult GetCategories()
        {
            var cat = new[]
            {
                new { value = "Aviation", label = "Aviation" },
                new { value = "Fueling", label = "Fueling" },
                new { value = "Dispenser", label = "Dispenser" },
                new { value = "Flight", label = "Flight" }
            };

            return Ok(cat);
        }

        [HttpGet("getsubcategories/{categoryid}")]
        public IActionResult GetSubCategories(string categoryid)
        {
            var ctd = new[]
            {
        new { value = "Pre-flight", label = "Pre-flight", category = "Flight" },
        new { value = "Dispenser", label = "Dispenser", category = "Dispenser" },
        new { value = "Post-Flight", label = "Post-Flight", category = "Flight" },
        new { value = "Dis-Weight", label = "Dis-Weight", category = "Dispenser" },
        new { value = "Pre-flight", label = "Pre-flight", category = "Aviation" },
        new { value = "Dispenser", label = "Dispenser", category = "Fueling" },
        new { value = "Post-Flight", label = "Post-Flight", category = "Aviation" },
        new { value = "Dis-Weight", label = "Dis-Weight", category = "Fueling" },
    };
            var filtered = ctd.Where(c => c.category.Equals(categoryid, StringComparison.OrdinalIgnoreCase));
            return Ok(filtered);
        }

        [HttpGet("GetDepartments")]
        public IActionResult GetDepartments()
        {
            var depts = new[]
            {
                new { value = "AvationFueling", label = "AvationFueling" },
                new { value = "Checkin Labour", label = "Checkin Labour" },
                new { value = "Cargo", label = "Cargo" },
                new { value = "Dispenser", label = "Dispenser" }
            };
            return Ok(depts);
        }

        [HttpGet("GetChecklists")]
        public async Task<IActionResult> GetChecklists()
        {
            var checklists = await _dbContext.Checklists
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.Version) 
                .ToListAsync();          

            var result = checklists
                .GroupBy(x => x.ChecklistId)
                .Select(g => new
                {
                    value = g.Key,
                    label = g.First().ChecklistName,
                    versions = g.Select(x => x.Version).OrderBy(v => v).ToList() 
                })
                .ToList();
            if (result == null || result.Count == 0)
                return NotFound();

            return Ok(result);
        }


    }
}
