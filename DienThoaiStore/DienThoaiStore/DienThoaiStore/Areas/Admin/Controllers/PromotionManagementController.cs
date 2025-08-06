// Areas/Admin/Controllers/PromotionManagementController.cs
using DienThoaiStore.Data;
using DienThoaiStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DienThoaiStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PromotionManagementController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PromotionManagementController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var promotions = await _context.Promotions.ToListAsync();
            return View(promotions);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Promotion promotion)
        {
            if (ModelState.IsValid)
            {
                _context.Promotions.Add(promotion);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(promotion);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var promotion = await _context.Promotions.FindAsync(id);
            if (promotion == null) return NotFound();
            return View(promotion);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Promotion promotion)
        {
            if (ModelState.IsValid)
            {
                _context.Promotions.Update(promotion);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(promotion);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var promotion = await _context.Promotions.FindAsync(id);
            if (promotion == null) return NotFound();

            _context.Promotions.Remove(promotion);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
