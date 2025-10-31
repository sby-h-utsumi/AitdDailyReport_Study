using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DailyReport.Server.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AitdDailyReport.Share;

namespace DailyReport.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductCodeOptionsController : ControllerBase
    {
        private readonly DailyReportDbContext _context;

        public ProductCodeOptionsController(DailyReportDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductCodeOption>>> GetProductCodeOptions()
        {
            try
            {
                var options = await _context.ProductCodeOptions
                    .Select(x => new ProductCodeOption
                    {
                        Id = x.Id,
                        ProductCode = x.ProductCode,
                        Name = x.Name
                    })
                    .ToListAsync();
                return options;
            }
            catch
            {
                // データベース接続エラー時はダミーデータを返す
                var dummyOptions = new List<ProductCodeOption>
                {
                    new ProductCodeOption { Id = 1, ProductCode = "P001", Name = "プロダクトA" },
                    new ProductCodeOption { Id = 2, ProductCode = "P002", Name = "プロダクトB" },
                    new ProductCodeOption { Id = 3, ProductCode = "P003", Name = "プロダクトC" }
                };
                return await Task.FromResult(dummyOptions);
            }
        }
    }
}
