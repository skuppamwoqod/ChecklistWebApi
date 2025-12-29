using ChecklistWebApi.Data;
using ChecklistWebApi.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ChecklistWebApi.Services
{
    public class ChecklistService
    {
        private readonly ChecklistDbContext _db;

        public ChecklistService(ChecklistDbContext db)
        {
            _db = db;
        }

        public async Task<Checklists> SaveChecklistAsync(Checklists model)
        {
            model.ChecklistId = Guid.NewGuid().ToString();
            model.CreatedDate = DateTime.UtcNow;
            model.IsActive = true;
            _db.Checklists.Add(model);
            await _db.SaveChangesAsync();
            return model;
        }

        public async Task<Checklists?> GetChecklistAsync(string id)
        {
            return await _db.Checklists
                .AsNoTracking()
                 .Where(x => x.ChecklistId == id && x.IsActive)
                .OrderByDescending(x => x.Version)
                .FirstOrDefaultAsync();
        }

        public async Task<Checklists?> GetChecklistAsync(string checklistId, decimal version)
        {
            return await _db.Checklists
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.ChecklistId == checklistId && c.Version == version && c.IsActive);
        }

        public async Task<ChecklistSubmission?> GetChecklistSubmissionAsync(string id)
        {
            return await _db.ChecklistSubmissions
                         .AsNoTracking()
                         .Where(f => f.ChecklistId == id)
                         .OrderByDescending(f => f.Id)
                         .FirstOrDefaultAsync();
        }

        public async Task<Checklists?> GetSelectBoxResult(string formId)
        {
            return await _db.Checklists.FindAsync(formId);
        }

        public async Task<ChecklistSubmission> SubmitChecklistAsync(ChecklistSubmission submission)
        {
            _db.ChecklistSubmissions.Add(submission);
            await _db.SaveChangesAsync();
            return submission;
        }

        public async Task<int> DeactivateChecklistsAsync(string checklistId)
        {
            var rowsAffected = await _db.Database.ExecuteSqlRawAsync(
                "UPDATE Checklists SET IsActive = 0 WHERE ChecklistId = @checklistId",
                new SqlParameter("@checklistId", checklistId)
            );

            return rowsAffected;
        }


        //public async Task<int> DeactivateChecklists(string checklistId)
        //{
        //    var rowsAffected = await _db.Database.ExecuteSqlRawAsync(
        //        "EXEC UpdateChecklistToActive @checklistId",
        //        new SqlParameter("@checklistId", checklistId)
        //    );

        //    return rowsAffected;
        //}

        public async Task<Checklists> UpdateChecklistAsync(Checklists updatedChecklist)
        {
            var latestChecklist = await _db.Checklists
                .AsNoTracking()
                .Where(x => x.ChecklistId == updatedChecklist.ChecklistId)
                .OrderByDescending(x => x.Version)
                .FirstOrDefaultAsync();
            if (latestChecklist == null)
                throw new Exception("Checklist not found");

            var newChecklist = new Checklists
            {
                ChecklistId = latestChecklist.ChecklistId,
                Version = latestChecklist.Version + 1,
                ChecklistName = updatedChecklist.ChecklistName,
                Json = updatedChecklist.Json,
                Department= latestChecklist.Department,
                Category= latestChecklist.Category,
                SubCategory= latestChecklist.SubCategory,
                IsActive = true,
                CreatedDate = DateTime.UtcNow,
            };

            _db.Checklists.Add(newChecklist);
            await _db.SaveChangesAsync();
            return newChecklist;
        }

        public async Task<Checklists> DeleteChecklistAsync(Checklists formd)
        {
            formd.UpdatedDate = DateTime.UtcNow;
            formd.IsActive = false;  
            _db.Checklists.Update(formd);
            await _db.SaveChangesAsync();
            return formd;
        }
    }
}
