using EmployeeManagerApp.Data;
using EmployeeManagerApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagerApp.Controllers;

public class EquipmentController : Controller
{
    private readonly ApplicationDbContext _db;

    public EquipmentController(ApplicationDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        return View(await _db.Equipment.AsNoTracking().OrderBy(e => e.Id).ToListAsync());
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ItemName,Category,Price")] Equipment item)
    {
        if (ModelState.IsValid)
        {
            _db.Equipment.Add(item);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(item);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await _db.Equipment.FindAsync(id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id,
        [Bind("Id,ItemName,Category,Price")] Equipment item)
    {
        if (id != item.Id) return BadRequest();
        if (ModelState.IsValid)
        {
            var existing = await _db.Equipment.FindAsync(id);
            if (existing == null) return NotFound();
            existing.ItemName = item.ItemName;
            existing.Category = item.Category;
            existing.Price = item.Price;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(item);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.Equipment.FindAsync(id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, [FromForm(Name = "Id")] int submittedId)
    {
        if (ModelState.IsValid)
        {
            if (id != submittedId) return BadRequest();
            var item = await _db.Equipment.FindAsync(id);
            if (item == null) return NotFound();
            _db.Equipment.Remove(item);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return BadRequest(ModelState);
    }
}
