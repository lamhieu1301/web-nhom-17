using DienThoaiStore.Data;
using DienThoaiStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace DienThoaiStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class BannerManagementController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BannerManagementController(ApplicationDbContext context)
        {
            _context = context;
        }

        private void LoadBannerImages()
        {
            string bannerPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "banners");
            var images = Directory.GetFiles(bannerPath)
                                  .Select(Path.GetFileName)
                                  .ToList();
            ViewBag.AvailableImages = images;
        }

        public async Task<IActionResult> Index()
        {
            var banners = await _context.Banners
                .ToListAsync();
            return View(banners);
        }

        public IActionResult Create()
        {
            LoadBannerImages();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Banner banner)
        {
            if (!ModelState.IsValid)
            {
                LoadBannerImages();
                return View(banner);
            }

            _context.Banners.Add(banner);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            var banner = await _context.Banners.FindAsync(id);
            if (banner == null) return NotFound();

            LoadBannerImages();
            return View(banner);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Banner banner)
        {
            if (!ModelState.IsValid)
            {
                LoadBannerImages();
                return View(banner);
            }

            _context.Banners.Update(banner);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var banner = await _context.Banners.FindAsync(id);
            if (banner == null) return NotFound();

            _context.Banners.Remove(banner);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
