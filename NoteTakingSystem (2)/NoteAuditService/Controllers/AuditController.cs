using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace NoteAuditService.Controllers
{
    [ApiController]
    [Route("api/[controller]")] 
    public class AuditController : ControllerBase
    {
        private static readonly List<string> LogStore = new List<string>();

        [HttpPost]
        public IActionResult RecordAction([FromBody] AuditLog log)
        {
            if (log == null || string.IsNullOrEmpty(log.Action)) 
            {
                return BadRequest("Invalid log data.");
            }

            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string entry = $"[{timestamp}] USER: {log.UserName} | ACTION: {log.Action} | NOTE ID: {log.NoteId}";
            
            LogStore.Add(entry);
            
            Console.WriteLine($"NEW AUDIT RECEIVED: {entry}");
            
            return Ok(new { status = "Success", message = "Audit log recorded." });
        }

        [HttpGet]
        public IActionResult GetStatus()
        {
            return Ok(new { Service = "AuditMicroservice", Status = "Running", TotalLogs = LogStore.Count });
        }
    }

    public class AuditLog 
    {
        public string UserName { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public int NoteId { get; set; }
    }
}