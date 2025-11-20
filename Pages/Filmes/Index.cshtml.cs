using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RazorPagesFilmes.Model;

namespace RazorPagesFilmes.Pages.Filmes
{
    public class IndexModel : PageModel
    {
        private readonly RazorPagesFilmes.Data.FilmesContext _context;
        
        public IndexModel(RazorPagesFilmes.Data.FilmesContext context)
        {
            _context = context;
        }

        public IList<Filme> Filme { get;set; } = default!;
        [BindProperty(SupportsGet = true)]
        public string TermoBusca { get; set; }
        [BindProperty(SupportsGet = true)]
        public string FilmeGenero { get; set; }
        public SelectList Generos { get; set; }
        
        public async Task OnGetAsync()
        {
            Generos = await ObterSelectListGeneros();
            Filme = await ConsultarFilmesAsync(TermoBusca, FilmeGenero);
        }
        
        private async Task<List<Filme>> ConsultarFilmesAsync(string termoBusca, string filmeGenero)
        {
            var filmes = from m in _context.Filme
                         select m;
            
            if (!string.IsNullOrEmpty(termoBusca))
            {
                filmes = filmes.Where(f => EF.Functions.ILike(f.Titulo, $"%{termoBusca}%"));
            }

            if (!string.IsNullOrEmpty(filmeGenero))
            {
                filmes = filmes.Where(f => f.Genero == filmeGenero);
            }

            return await filmes.ToListAsync();
        }
        
        private async Task<SelectList> ObterSelectListGeneros()
        {
            var generos = await _context.Filme
                .Select(o => o.Genero)
                .Distinct()
                .ToListAsync();
            
            return new SelectList(generos);
        }
    }
}
