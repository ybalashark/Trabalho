using Projeto.Data;
using Projeto.Models;

namespace Projeto.Repositories
{
    public class ItemEstoqueRepository
    {
        private readonly AppDbContext _context;

        public ItemEstoqueRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Adicionar(ItemEstoque item)
        {
            _context.Estoques.Add(item);
            _context.SaveChanges();
        }

        public void BaixaEstoque(int id, int quantidade)
        {
            var item = _context.Estoques.Find(id);
            if (item == null) return;

            if (item.Quantidade - quantidade < 0)
            {
                Console.WriteLine($"Estoque insuficiente para {item.Nome}!");
                return;
            }

            item.Quantidade -= quantidade;
            _context.SaveChanges();
        }

        public List<ItemEstoque> ListarEstoqueBaixo(int minimo = 5)
        {
            return _context.Estoques.Where(i => i.Quantidade <= minimo).ToList();
        }

        public List<ItemEstoque> ListarTodos()
        {
            return _context.Estoques.ToList();
        }
    }
}
