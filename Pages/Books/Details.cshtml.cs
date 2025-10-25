using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Pruteanu_Andrei_Lab2.Data;
using Pruteanu_Andrei_Lab2.Models;

namespace Pruteanu_Andrei_Lab2.Pages.Books
{
    public class DetailsModel : PageModel
    {
        private readonly Pruteanu_Andrei_Lab2.Data.Pruteanu_Andrei_Lab2Context _context;

        public DetailsModel(Pruteanu_Andrei_Lab2.Data.Pruteanu_Andrei_Lab2Context context)
        {
            _context = context;
        }

        public Book Book { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            Book = await _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author)
                .Include(b => b.BookCategories) // <-- ADAUGĂ ASTA
                .ThenInclude(b => b.Category) // <-- ȘI ASTA
                .FirstOrDefaultAsync(m => m.ID == id);
            var book = await _context.Book.FirstOrDefaultAsync(m => m.ID == id);
            if (book == null)
            {
                return NotFound();
            }
            else
            {
                Book = book;
            }
            return Page();
        }
    }
}
