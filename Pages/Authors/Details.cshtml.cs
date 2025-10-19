using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Pruteanu_Andrei_Lab2.Data;
using Pruteanu_Andrei_Lab2.Models;

namespace Pruteanu_Andrei_Lab2.Pages.Authors
{
    public class DetailsModel : PageModel
    {
        private readonly Pruteanu_Andrei_Lab2.Data.Pruteanu_Andrei_Lab2Context _context;

        public DetailsModel(Pruteanu_Andrei_Lab2.Data.Pruteanu_Andrei_Lab2Context context)
        {
            _context = context;
        }

        public Author Author { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var author = await _context.Author.FirstOrDefaultAsync(m => m.ID == id);
            if (author == null)
            {
                return NotFound();
            }
            else
            {
                Author = author;
            }
            return Page();
        }
    }
}
