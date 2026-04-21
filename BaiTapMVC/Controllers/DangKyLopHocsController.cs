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
    public class DangKyLopHocsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DangKyLopHocsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: DangKyLopHocs
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.DangKyLopHocs.Include(d => d.LopHocPhan);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: DangKyLopHocs/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dangKyLopHoc = await _context.DangKyLopHocs
                .Include(d => d.LopHocPhan)
                .FirstOrDefaultAsync(m => m.DangKyId == id);
            if (dangKyLopHoc == null)
            {
                return NotFound();
            }

            return View(dangKyLopHoc);
        }

        // GET: DangKyLopHocs/Create
        public IActionResult Create()
        {
            ViewData["LopHocPhanId"] = new SelectList(_context.LopHocPhans, "LopHocPhanId", "LopHocPhanId");
            return View();
        }

        // POST: DangKyLopHocs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DangKyId,NgayDangKy,SinhVienId,LopHocPhanId")] DangKyLopHoc dangKyLopHoc)
        {
            if (ModelState.IsValid)
            {
                _context.Add(dangKyLopHoc);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["LopHocPhanId"] = new SelectList(_context.LopHocPhans, "LopHocPhanId", "LopHocPhanId", dangKyLopHoc.LopHocPhanId);
            return View(dangKyLopHoc);
        }

        // GET: DangKyLopHocs/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dangKyLopHoc = await _context.DangKyLopHocs.FindAsync(id);
            if (dangKyLopHoc == null)
            {
                return NotFound();
            }
            ViewData["LopHocPhanId"] = new SelectList(_context.LopHocPhans, "LopHocPhanId", "LopHocPhanId", dangKyLopHoc.LopHocPhanId);
            return View(dangKyLopHoc);
        }

        // POST: DangKyLopHocs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("DangKyId,NgayDangKy,SinhVienId,LopHocPhanId")] DangKyLopHoc dangKyLopHoc)
        {
            if (id != dangKyLopHoc.DangKyId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(dangKyLopHoc);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DangKyLopHocExists(dangKyLopHoc.DangKyId))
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
            ViewData["LopHocPhanId"] = new SelectList(_context.LopHocPhans, "LopHocPhanId", "LopHocPhanId", dangKyLopHoc.LopHocPhanId);
            return View(dangKyLopHoc);
        }

        // GET: DangKyLopHocs/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dangKyLopHoc = await _context.DangKyLopHocs
                .Include(d => d.LopHocPhan)
                .FirstOrDefaultAsync(m => m.DangKyId == id);
            if (dangKyLopHoc == null)
            {
                return NotFound();
            }

            return View(dangKyLopHoc);
        }

        // POST: DangKyLopHocs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var dangKyLopHoc = await _context.DangKyLopHocs.FindAsync(id);
            if (dangKyLopHoc != null)
            {
                _context.DangKyLopHocs.Remove(dangKyLopHoc);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DangKyLopHocExists(string id)
        {
            return _context.DangKyLopHocs.Any(e => e.DangKyId == id);
        }
    }
}
