using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Week5.Data;
namespace Week5.Controllers;
[Authorize]
public class StudentsController(AppDbContext db) : Controller {
 public async Task<IActionResult> Index()=>View(await db.Students.AsNoTracking().OrderBy(s=>s.Id).ToListAsync());
 [Authorize(Roles="Admin"), HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Delete(int id) {
  var student=await db.Students.FindAsync(id); if(student==null) return NotFound(); db.Students.Remove(student); await db.SaveChangesAsync(); return RedirectToAction(nameof(Index));
 }
}
