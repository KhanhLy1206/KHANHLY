using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NHAP_CF.Models;

namespace NHAP_CF.Controllers
{
    public class SV_MHController : Controller
    {
        private readonly AppDbContext _context;

        public SV_MHController(AppDbContext context)
        {
            _context = context;
        }

        // GET: SV_MH
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.SV_MHs.Include(s => s.MonHoc).Include(s => s.SinhVien);
            return View(await appDbContext.ToListAsync());
        }

        // GET: SV_MH/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sV_MH = await _context.SV_MHs
                .Include(s => s.MonHoc)
                .Include(s => s.SinhVien)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (sV_MH == null)
            {
                return NotFound();
            }

            return View(sV_MH);
        }

        // GET: SV_MH/Create
        public IActionResult Create()
        {
            ViewData["MonHocId"] = new SelectList(_context.MonHocs, "Id", "TenMH");
            ViewData["SinhVienId"] = new SelectList(_context.SinhViens, "Id", "Name");
            return View();
        }

        // POST: SV_MH/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,SinhVienId,MonHocId")] SV_MH sV_MH)
        {
            if (ModelState.IsValid)
            {
                _context.Add(sV_MH);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["MonHocId"] = new SelectList(_context.MonHocs, "Id", "TenMH", sV_MH.MonHocId);
            ViewData["SinhVienId"] = new SelectList(_context.SinhViens, "Id", "Name", sV_MH.SinhVienId);
            return View(sV_MH);
        }

        // GET: SV_MH/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sV_MH = await _context.SV_MHs.FindAsync(id);
            if (sV_MH == null)
            {
                return NotFound();
            }
            ViewData["MonHocId"] = new SelectList(_context.MonHocs, "Id", "TenMH", sV_MH.MonHocId);
            ViewData["SinhVienId"] = new SelectList(_context.SinhViens, "Id", "Name", sV_MH.SinhVienId);
            return View(sV_MH);
        }

        // POST: SV_MH/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,SinhVienId,MonHocId")] SV_MH sV_MH)
        {
            if (id != sV_MH.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sV_MH);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SV_MHExists(sV_MH.Id))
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
            ViewData["MonHocId"] = new SelectList(_context.MonHocs, "Id", "TenMH", sV_MH.MonHocId);
            ViewData["SinhVienId"] = new SelectList(_context.SinhViens, "Id", "Name", sV_MH.SinhVienId);
            return View(sV_MH);
        }

        // GET: SV_MH/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sV_MH = await _context.SV_MHs
                .Include(s => s.MonHoc)
                .Include(s => s.SinhVien)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (sV_MH == null)
            {
                return NotFound();
            }

            return View(sV_MH);
        }

        // POST: SV_MH/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sV_MH = await _context.SV_MHs.FindAsync(id);
            if (sV_MH != null)
            {
                _context.SV_MHs.Remove(sV_MH);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SV_MHExists(int id)
        {
            return _context.SV_MHs.Any(e => e.Id == id);
        }
    }
}
