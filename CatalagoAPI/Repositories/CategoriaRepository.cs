using CatalagoAPI.Data.Context;
using CatalagoAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CatalagoAPI.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly AplicationDbContext _context;

        public CategoriaRepository(AplicationDbContext context)
        {
            _context = context;
        }

        public Categoria Create(Categoria categoria)
        {
            if (categoria == null)
                throw new ArgumentNullException(nameof(categoria));
            _context.Categorias.Add(categoria);
            _context.SaveChanges();
            return categoria;
        }

        public Categoria Delete(int id)
        {
            var categoria = _context.Categorias.Find(id);

            if (categoria == null)
                throw new ArgumentNullException(nameof(categoria));
            _context.Categorias.Remove(categoria);
            _context.SaveChanges();
            return categoria;
        }

        public IEnumerable<Categoria> GetCategorias()
        {
            return _context.Categorias.ToList();
        }

        public Categoria GetCategoria(int id)
        {
            return _context.Categorias.FirstOrDefault(c => c.CategoriaId == id);
        }

        public Categoria Update(Categoria categoria)
        {
            if (categoria == null)
                throw new ArgumentNullException(nameof(categoria));

            _context.Entry(categoria).State = EntityState.Modified;
            _context.SaveChanges();
            return categoria;
        }
    }
}
