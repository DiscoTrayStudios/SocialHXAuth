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

namespace SocialHX.Pages.Students
{
    public class IndexModel : PageModel
    {
        private readonly SocialHX.Data.SocialHXContext _context;

        public IndexModel(SocialHX.Data.SocialHXContext context)
        {
            _context = context;
        }

        public IList<Student> Student { get; set; } = default!;

        [BindProperty(SupportsGet = true)]
        public string? SearchString { get; set; }

        public SelectList? LastName { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SortOrder { get; set; }

        public string? FirstNameSort { get; private set; }

        public string? LastNameSort { get; private set; }

        public async Task OnGetAsync()
        {
            FirstNameSort = SortOrder == "first_asc" ? "first_desc" : "first_asc";
            LastNameSort = SortOrder == "last_asc" ? "last_desc" : "last_asc";

            var students = from s in _context.Student
                 select s;
            if (!string.IsNullOrEmpty(SearchString))
            {
                students = students.Where(s => s.LastName.ToLower().Contains(SearchString.ToLower()));
            }

            students = SortOrder switch
            {
                "first_asc" => students.OrderBy(s => s.FirstName).ThenBy(s => s.LastName),
                "first_desc" => students.OrderByDescending(s => s.FirstName).ThenBy(s => s.LastName),
                "last_asc" => students.OrderBy(s => s.LastName).ThenBy(s => s.FirstName),
                "last_desc" => students.OrderByDescending(s => s.LastName).ThenBy(s => s.FirstName),
                _ => students
            };

            Student = await students.ToListAsync();
        }
    }
}
