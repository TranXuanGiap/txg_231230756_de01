using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using txg_231230756_de01.Models;

namespace txg_231230756_de01.Controllers
{
    public class TxgComputersController : Controller
    {
        private readonly TxgContext _context;

        public TxgComputersController(TxgContext context)
        {
            _context = context;
        }

        // GET: TxgComputers
        public async Task<IActionResult> Index()
        {
            return View(await _context.TxgComputers.ToListAsync());
        }

        // GET: TxgComputers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var txgComputer = await _context.TxgComputers
                .FirstOrDefaultAsync(m => m.TxgComId == id);
            if (txgComputer == null)
            {
                return NotFound();
            }

            return View(txgComputer);
        }

        // GET: TxgComputers/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TxgComputers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TxgComId,TxgComName,TxgComPrice,TxgComImage,TxgComSatus")] TxgComputer txgComputer)
        {
            if (ModelState.IsValid)
            {
                _context.Add(txgComputer);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(txgComputer);
        }

        // GET: TxgComputers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var txgComputer = await _context.TxgComputers.FindAsync(id);
            if (txgComputer == null)
            {
                return NotFound();
            }
            return View(txgComputer);
        }

        // POST: TxgComputers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TxgComId,TxgComName,TxgComPrice,TxgComImage,TxgComSatus")] TxgComputer txgComputer)
        {
            if (id != txgComputer.TxgComId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(txgComputer);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TxgComputerExists(txgComputer.TxgComId))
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
            return View(txgComputer);
        }

        // GET: TxgComputers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var txgComputer = await _context.TxgComputers
                .FirstOrDefaultAsync(m => m.TxgComId == id);
            if (txgComputer == null)
            {
                return NotFound();
            }

            return View(txgComputer);
        }

        // POST: TxgComputers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var txgComputer = await _context.TxgComputers.FindAsync(id);
            if (txgComputer != null)
            {
                _context.TxgComputers.Remove(txgComputer);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TxgComputerExists(int id)
        {
            return _context.TxgComputers.Any(e => e.TxgComId == id);
        }
    }
}
