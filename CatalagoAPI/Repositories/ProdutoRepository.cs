using CatalagoAPI.Data.Context;
using CatalagoAPI.Models;

namespace CatalagoAPI.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly AplicationDbContext _context;

        public ProdutoRepository(AplicationDbContext context)
        {
            _context = context;
        }

        public Produto Create(Produto produto)
        {
            if (produto == null)
                throw new ArgumentNullException(nameof(produto));

            _context.Produtos.Add(produto);
            _context.SaveChanges();
            return produto;
        }

        public bool Delete(int id)
        {
            var produto = _context.Produtos.Find(id);

            if(produto is not null)
            {
                _context.Produtos.Remove(produto);
                _context.SaveChanges();
                return true;
            }

            return false;
        }

        public IQueryable<Produto> GetProdutos()
        {
            return _context.Produtos;
        }

        public Produto Get(int id)
        {
            return _context.Produtos.FirstOrDefault(p => p.ProdutoId == id);
        }

        public bool Update(Produto produto)
        {
            if (produto == null)
                throw new ArgumentNullException(nameof(produto));

            if (_context.Produtos.Any(p => p.ProdutoId == produto.ProdutoId))
            {
                _context.Produtos.Update(produto);
                _context.SaveChanges();
                return true;
            }

            return false;
        }
    }
}
