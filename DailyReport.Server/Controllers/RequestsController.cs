using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AitdDailyReport.Share;
using DailyReport.Server.Data;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace DailyReport.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RequestsController : ControllerBase
    {
        private readonly DailyReportDbContext _context;
        public RequestsController(DailyReportDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Request>>> GetRequests()
        {
            try
            {
                return await _context.Requests.OrderByDescending(r => r.Id).ToListAsync();
            }
            catch
            {
                // データベース接続エラー時はダミーデータを返す
                var dummyRequests = new List<Request>
                {
                    new Request { Id = 1, EmployeeCode = 1, RequestText = "これはテスト要求です。" }
                };
                return await Task.FromResult(dummyRequests);
            }
        }

        [HttpPost]
        public async Task<ActionResult<Request>> PostRequest(Request request)
        {
            _context.Requests.Add(request);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetRequests), new { id = request.Id }, request);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutRequest(int id, Request request)
        {
            if (id != request.Id)
            {
                return BadRequest();
            }
            _context.Entry(request).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Requests.Any(e => e.Id == id))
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

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRequest(int id)
        {
            var request = await _context.Requests.FindAsync(id);
            if (request == null)
            {
                return NotFound();
            }
            _context.Requests.Remove(request);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}