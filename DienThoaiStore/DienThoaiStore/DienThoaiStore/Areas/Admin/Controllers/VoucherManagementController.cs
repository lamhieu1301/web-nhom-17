// Areas/Admin/Controllers/VoucherManagementController.cs
using DienThoaiStore.Data;
using DienThoaiStore.Models;
using DienThoaiStore.Models.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DienThoaiStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class VoucherManagementController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VoucherManagementController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var vouchers = await _context.Vouchers.Include(v => v.Promotion).ToListAsync();
            return View(vouchers);
        }

        public IActionResult Create()
        {
            ViewBag.Promotions = new SelectList(_context.Promotions.Where(p => p.StatusPromotion), "PromotionID", "PromotionName");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Voucher voucher)
        {
            if (ModelState.IsValid)
            {
                _context.Vouchers.Add(voucher);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.Promotions = new SelectList(_context.Promotions, "PromotionID", "PromotionName", voucher.PromotionID);
            return View(voucher);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var voucher = await _context.Vouchers.FindAsync(id);
            if (voucher == null) return NotFound();

            ViewBag.Promotions = new SelectList(_context.Promotions, "PromotionID", "PromotionName", voucher.PromotionID);
            return View(voucher);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Voucher voucher)
        {
            if (ModelState.IsValid)
            {
                _context.Vouchers.Update(voucher);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.Promotions = new SelectList(_context.Promotions, "PromotionID", "PromotionName", voucher.PromotionID);
            return View(voucher);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var voucher = await _context.Vouchers.FindAsync(id);
            if (voucher == null) return NotFound();

            _context.Vouchers.Remove(voucher);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}