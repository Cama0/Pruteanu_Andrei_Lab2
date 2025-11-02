using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Pruteanu_Andrei_Lab2.Data;
using Pruteanu_Andrei_Lab2.Models;
using Pruteanu_Andrei_Lab2.Models.ViewModels;

namespace Pruteanu_Andrei_Lab2.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly Pruteanu_Andrei_Lab2.Data.Pruteanu_Andrei_Lab2Context _context;

        public IndexModel(Pruteanu_Andrei_Lab2.Data.Pruteanu_Andrei_Lab2Context context)
        {
            _context = context;
        }

        public CategoryIndexData CategoryData { get; set; }
        public int CategoryID { get; set; }

        public async Task OnGetAsync(int? id)
        {
            CategoryData = new CategoryIndexData();
            CategoryData.Categories = await _context.Category
                .Include(c => c.BookCategories) // Include tabela de legătură
                .ThenInclude(bc => bc.Book) // Include Cărțile
                .ThenInclude(b => b.Author) // Include Autorul cărții
                .OrderBy(c => c.CategoryName)
                .ToListAsync();

            if (id != null)
            {
                CategoryID = id.Value;
                Category category = CategoryData.Categories
                    .Where(i => i.ID == id.Value).Single();

                // Extragem cărțile din tabela de legătură
                CategoryData.Books = category.BookCategories.Select(bc => bc.Book);
            }
        }
    }
}
