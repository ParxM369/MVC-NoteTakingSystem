using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NoteTakingSystem.Data;
using NoteTakingSystem.Models;
using System.Net.Http.Json;

namespace NoteTakingSystem.Controllers 
{
    public class NotesController : Controller 
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public NotesController(ApplicationDbContext context, IWebHostEnvironment env) 
        {
            _context = context;
            _env = env;
        }

        private bool IsAuthenticated() => !string.IsNullOrEmpty(HttpContext.Session.GetString("UserRole"));

        private async Task SendToAuditService(string action, int noteId)
        {
            try 
            {
                using var client = new HttpClient();
                var log = new AuditLog 
                { 
                    UserName = HttpContext.Session.GetString("UserName") ?? "Unknown User", 
                    Action = action, 
                    NoteId = noteId 
                };
                
                await client.PostAsJsonAsync("http://localhost:7000/api/audit", log);
            } 
            catch 
            {
            }
        }

        public async Task<IActionResult> Index() 
        {
            if (!IsAuthenticated()) return RedirectToAction("Login", "Account");

            var role = HttpContext.Session.GetString("UserRole");
            var currentUserId = HttpContext.Session.GetInt32("UserId");

            IQueryable<Note> notesQuery = _context.Notes.Include(n => n.User);

            if (role != "Admin") 
            {
                notesQuery = notesQuery.Where(n => n.UserId == currentUserId || n.IsGroupNote == true);
            }

            var notes = await notesQuery.ToListAsync();
            return View(notes);
        }

        public IActionResult Create() 
        {
            if (!IsAuthenticated()) return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Note note, IFormFile? imageFile) 
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId.HasValue) note.UserId = userId.Value;
            
            note.CreatedDate = DateTime.Now;

            if (imageFile != null) 
            {
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                string path = Path.Combine(_env.WebRootPath, "images", fileName);
                using (var stream = new FileStream(path, FileMode.Create)) { await imageFile.CopyToAsync(stream); }
                note.ImagePath = "/images/" + fileName;
            }

            _context.Add(note);
            await _context.SaveChangesAsync();

            await SendToAuditService("Create", note.NoteId);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAuthenticated()) return RedirectToAction("Login", "Account");
            
            var note = await _context.Notes.FindAsync(id);
            if (note == null) return NotFound();

            var role = HttpContext.Session.GetString("UserRole");
            var currentUserId = HttpContext.Session.GetInt32("UserId");

            if (role != "Admin" && note.UserId != currentUserId) 
            {
                return Content("Access Denied: You cannot edit someone else's note.");
            }

            return View(note);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Note note, IFormFile? imageFile)
        {
            if (id != note.NoteId) return NotFound();

            try
            {
                var existingNote = await _context.Notes.AsNoTracking().FirstOrDefaultAsync(n => n.NoteId == id);
                if (existingNote == null) return NotFound();

                var role = HttpContext.Session.GetString("UserRole");
                var currentUserId = HttpContext.Session.GetInt32("UserId");

                if (role != "Admin" && existingNote.UserId != currentUserId) 
                {
                    return Content("Access Denied.");
                }

                note.CreatedDate = existingNote.CreatedDate;

                if (imageFile != null) 
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                    string path = Path.Combine(_env.WebRootPath, "images", fileName);
                    using (var stream = new FileStream(path, FileMode.Create)) { await imageFile.CopyToAsync(stream); }
                    note.ImagePath = "/images/" + fileName;
                }
                else 
                {
                    note.ImagePath = existingNote.ImagePath;
                }

                note.UserId = existingNote.UserId;
                _context.Update(note);
                await _context.SaveChangesAsync();

                await SendToAuditService("Edit/Update", id);
            }
            catch (DbUpdateConcurrencyException) { return NotFound(); }
            
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAuthenticated()) return RedirectToAction("Login", "Account");

            var note = await _context.Notes.FindAsync(id);
            if (note == null) return NotFound();

            var role = HttpContext.Session.GetString("UserRole");
            var currentUserId = HttpContext.Session.GetInt32("UserId");

            if (role != "Admin" && note.UserId != currentUserId) 
            {
                return Content("Access Denied.");
            }

            _context.Notes.Remove(note);
            await _context.SaveChangesAsync();

            await SendToAuditService("Delete", id);

            return RedirectToAction(nameof(Index));
        }
    }

    public class AuditLog 
    {
        public string UserName { get; set; } = string.Empty; 
    public string Action { get; set; } = string.Empty;
        public int NoteId { get; set; }
    }
}