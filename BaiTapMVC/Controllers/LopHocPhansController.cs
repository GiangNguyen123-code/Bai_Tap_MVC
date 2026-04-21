using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyHocTap.Data;
using QuanLyHocTap.Models;

namespace QuanLyHocTap.Controllers
{
    public class LopHocPhansController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LopHocPhansController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: LopHocPhans
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.LopHocPhans.Include(l => l.GiaoVien).Include(l => l.KhoaHoc);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: LopHocPhans/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lopHocPhan = await _context.LopHocPhans
                .Include(l => l.GiaoVien)
                .Include(l => l.KhoaHoc)
                .FirstOrDefaultAsync(m => m.LopHocPhanId == id);
            if (lopHocPhan == null)
            {
                return NotFound();
            }

            return View(lopHocPhan);
        }

        // GET: LopHocPhans/Create
        public IActionResult Create()
        {
            ViewData["GiaoVienId"] = new SelectList(_context.GiaoViens, "GiaoVienId", "GiaoVienId");
            ViewData["KhoaHocId"] = new SelectList(_context.KhoaHocs, "KhoaHocId", "KhoaHocId");
            return View();
        }

        // POST: LopHocPhans/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("LopHocPhanId,PhongHoc,KhoaHocId,GiaoVienId")] LopHocPhan lopHocPhan)
        {
            if (ModelState.IsValid)
            {
                _context.Add(lopHocPhan);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["GiaoVienId"] = new SelectList(_context.GiaoViens, "GiaoVienId", "GiaoVienId", lopHocPhan.GiaoVienId);
            ViewData["KhoaHocId"] = new SelectList(_context.KhoaHocs, "KhoaHocId", "KhoaHocId", lopHocPhan.KhoaHocId);
            return View(lopHocPhan);
        }

        // GET: LopHocPhans/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lopHocPhan = await _context.LopHocPhans.FindAsync(id);
            if (lopHocPhan == null)
            {
                return NotFound();
            }
            ViewData["GiaoVienId"] = new SelectList(_context.GiaoViens, "GiaoVienId", "GiaoVienId", lopHocPhan.GiaoVienId);
            ViewData["KhoaHocId"] = new SelectList(_context.KhoaHocs, "KhoaHocId", "KhoaHocId", lopHocPhan.KhoaHocId);
            return View(lopHocPhan);
        }

        // POST: LopHocPhans/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("LopHocPhanId,PhongHoc,KhoaHocId,GiaoVienId")] LopHocPhan lopHocPhan)
        {
            if (id != lopHocPhan.LopHocPhanId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(lopHocPhan);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LopHocPhanExists(lopHocPhan.LopHocPhanId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["GiaoVienId"] = new SelectList(_context.GiaoViens, "GiaoVienId", "GiaoVienId", lopHocPhan.GiaoVienId);
            ViewData["KhoaHocId"] = new SelectList(_context.KhoaHocs, "KhoaHocId", "KhoaHocId", lopHocPhan.KhoaHocId);
            return View(lopHocPhan);
        }

        // GET: LopHocPhans/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lopHocPhan = await _context.LopHocPhans
                .Include(l => l.GiaoVien)
                .Include(l => l.KhoaHoc)
                .FirstOrDefaultAsync(m => m.LopHocPhanId == id);
            if (lopHocPhan == null)
            {
                return NotFound();
            }

            return View(lopHocPhan);
        }

        // POST: LopHocPhans/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var lopHocPhan = await _context.LopHocPhans.FindAsync(id);
            if (lopHocPhan != null)
            {
                _context.LopHocPhans.Remove(lopHocPhan);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool LopHocPhanExists(string id)
        {
            return _context.LopHocPhans.Any(e => e.LopHocPhanId == id);
        }
    }
}
