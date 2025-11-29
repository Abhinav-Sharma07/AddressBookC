using AddressBook.Data;
using AddressBook.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml; // EPPlus
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AddressBook.Controllers
{
    public class ContactsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ContactsController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // =======================
        // INDEX / LIST + SEARCH
        // =======================
        public async Task<IActionResult> Index(string? search)
        {
            var q = _context.Contacts.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                q = q.Where(c =>
                    c.Name.Contains(search) ||
                    c.FatherName.Contains(search) ||
                    c.MotherName.Contains(search) ||
                    c.Phone.Contains(search) ||
                    c.Email.Contains(search)
                );
            }

            var list = await q.OrderBy(c => c.Name).ToListAsync();
            return View(list);
        }

        // =======================
        // DETAILS
        // =======================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var contact = await _context.Contacts.FindAsync(id.Value);
            if (contact == null) return NotFound();

            return View(contact);
        }

        // =======================
        // CREATE (GET)
        // =======================
        public IActionResult Create() => View();

        // =======================
        // CREATE (POST) — AJAX
        // =======================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Contact contact)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                                       .SelectMany(v => v.Errors)
                                       .Select(e => e.ErrorMessage)
                                       .ToList();
                return Json(new { success = false, errors });
            }

            _context.Contacts.Add(contact);
            await _context.SaveChangesAsync();

            // Return only the fields your JS table needs
            return Json(new
            {
                success = true,
                contact = new
                {
                    contact.Id,
                    contact.Name,
                    contact.FatherName,
                    contact.FatherMobile,
                    FatherEmail = contact.FatherEmail ?? "",
                    contact.MotherName,
                    contact.MotherMobile,
                    MotherEmail = contact.MotherEmail ?? "",
                    Address = contact.Address ?? ""
                }
            });
        }

        // =======================
        // EDIT (GET)
        // =======================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var contact = await _context.Contacts.FindAsync(id.Value);
            if (contact == null) return NotFound();

            return View(contact);
        }

        // =======================
        // EDIT (POST)
        // =======================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Contact contact)
        {
            if (id != contact.Id) return NotFound();

            if (!ModelState.IsValid)
                return View(contact);

            try
            {
                _context.Update(contact);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Contacts.Any(e => e.Id == contact.Id))
                    return NotFound();
                else
                    throw;
            }

            TempData["Success"] = "Contact updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        // =======================
        // DELETE (GET)
        // =======================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var contact = await _context.Contacts.FindAsync(id.Value);
            if (contact == null) return NotFound();

            return View(contact);
        }

        // =======================
        // DELETE (POST) — AJAX
        // =======================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAjax(int id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact != null)
            {
                _context.Contacts.Remove(contact);
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }

            return Json(new { success = false });
        }

        // =======================
        // DOWNLOAD TEMPLATES
        // =======================
        public IActionResult DownloadNewTemplate()
        {
            var filePath = Path.Combine(_env.WebRootPath, "Templates", "NewTemplate.xlsx");
            if (!System.IO.File.Exists(filePath))
                return NotFound("Template file not found.");

            var bytes = System.IO.File.ReadAllBytes(filePath);
            return File(bytes,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "NewTemplate.xlsx");
        }

        public IActionResult DownloadUpdateTemplate()
        {
            var filePath = Path.Combine(_env.WebRootPath, "Templates", "UpdateTemplate.xlsx");
            if (!System.IO.File.Exists(filePath))
                return NotFound("Template file not found.");

            var bytes = System.IO.File.ReadAllBytes(filePath);
            return File(bytes,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "UpdateTemplate.xlsx");
        }

        // =======================
        // IMPORT EXCEL (EPPlus 8+)
        // =======================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Import(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                TempData["Error"] = "Please upload an Excel file.";
                return RedirectToAction(nameof(Index));
            }

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var stream = file.OpenReadStream();
            using var package = new ExcelPackage(stream);
            var ws = package.Workbook.Worksheets.FirstOrDefault();

            if (ws == null || ws.Dimension == null)
            {
                TempData["Error"] = "Invalid or empty Excel file.";
                return RedirectToAction(nameof(Index));
            }

            int rows = ws.Dimension.Rows;
            int imported = 0;
            var errors = new List<string>();

            for (int row = 2; row <= rows; row++) // row 1 = headers
            {
                string name = ws.Cells[row, 1].Text.Trim();
                string fatherName = ws.Cells[row, 2].Text.Trim();
                string motherName = ws.Cells[row, 5].Text.Trim();

                if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(fatherName) || string.IsNullOrEmpty(motherName))
                {
                    errors.Add($"Row {row} skipped: Name, FatherName, or MotherName is missing.");
                    continue;
                }

                var contact = new Contact
                {
                    Name = name,
                    FatherName = fatherName,
                    FatherMobile = ws.Cells[row, 3].Text.Trim(),
                    FatherEmail = ws.Cells[row, 4].Text.Trim(),
                    MotherName = motherName,
                    MotherMobile = ws.Cells[row, 6].Text.Trim(),
                    MotherEmail = ws.Cells[row, 7].Text.Trim(),
                    Address = ws.Cells[row, 8].Text.Trim(),
                    Email = ws.Cells[row, 9].Text.Trim(),
                    Phone = ws.Cells[row, 10].Text.Trim()
                };

                try
                {
                    _context.Contacts.Add(contact);
                    imported++;
                }
                catch (Exception ex)
                {
                    errors.Add($"Row {row} failed: {ex.Message}");
                }
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                errors.Add($"Database save failed: {ex.Message}");
            }

            TempData["Success"] = $"Imported {imported} contacts successfully.";
            if (errors.Count > 0)
                TempData["Error"] = string.Join("<br/>", errors);

            return RedirectToAction(nameof(Index));
        }
    }
}
