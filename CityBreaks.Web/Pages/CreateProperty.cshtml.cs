using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CityBreaks.Web.Data;
using CityBreaks.Web.Models;

namespace CityBreaks.Web.Pages;

public class CreatePropertyModel : PageModel
{
    private readonly CityBreaksContext _context;

    public CreatePropertyModel(CityBreaksContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Property Property { get; set; } = new();

    public SelectList Cities { get; set; } = null!;

    public async Task OnGetAsync()
    {
        await CarregarCidadesAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        ModelState.Remove("Property.City");
        if (!ModelState.IsValid)
        {
            await CarregarCidadesAsync();
            return Page();
        }

        await _context.Properties.AddAsync(Property);
        await _context.SaveChangesAsync();
        return RedirectToPage("/Index");
    }

    private async Task CarregarCidadesAsync()
    {
        var cidades = await _context.Cities.ToListAsync();
        Cities = new SelectList(cidades, "Id", "Name");
    }
}