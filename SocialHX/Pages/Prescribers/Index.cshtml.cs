using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SocialHX.Data;
using SocialHX.Models;

namespace SocialHX.Pages.Prescribers
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly SocialHX.Data.SocialHXContext _context;

        public IndexModel(SocialHX.Data.SocialHXContext context)
        {
            _context = context;
        }

        public IList<Prescriber> Prescriber { get; set; } = default!;
        [BindProperty(SupportsGet = true)]
        public string? SearchString { get; set; }

        public SelectList? LastName { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SortOrder { get; set; }

        public string? NameSort { get; private set; }

        public async Task OnGetAsync()
        {
            NameSort = SortOrder == "name_asc" ? "name_desc" : "name_asc";

            var prescribers = from s in _context.Prescriber
                 select s;
            if (!string.IsNullOrEmpty(SearchString))
            {
                prescribers = prescribers.Where(s => s.Name.ToLower().Contains(SearchString.ToLower()));
            }

            prescribers = SortOrder switch
            {
                "first_asc" => prescribers.OrderBy(s => s.Name),
                "first_desc" => prescribers.OrderByDescending(s => s.Name),
                _ => prescribers
            };

            Prescriber = await prescribers.ToListAsync();
        }
    }
}
