using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using withEFCore.Data;
using withEFCore.Models;

namespace withEFCore.Pages.Customers
{
    public class IndexModel : PageModel
    {
        private readonly withEFCore.Data.ContosoPizzaContext _context;

        public IndexModel(withEFCore.Data.ContosoPizzaContext context)
        {
            _context = context;
        }

        public IList<Customer> Customer { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Customer = await _context.Customers.ToListAsync();
        }
    }
}
