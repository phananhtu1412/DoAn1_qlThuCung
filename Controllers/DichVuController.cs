using DoAn1_QLThuCung.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAn1_QLThuCung.Controllers
{
    public class DichVuController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DichVuController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.DichVus.Where(x => x.HoatDong).ToListAsync());
        }

        public async Task<IActionResult> ChiTiet(int id)
        {
            var dichVu = await _context.DichVus.FirstOrDefaultAsync(x => x.DichVuId == id && x.HoatDong);
            return dichVu == null ? NotFound() : View(dichVu);
        }
    }
}
