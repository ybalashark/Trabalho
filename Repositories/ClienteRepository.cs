using Projeto.Data;
using Projeto.Models;

namespace Projeto.Repositories
{
    public class ClienteRepository
    {
        private readonly AppDbContext _context;

        public ClienteRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Adicionar(Cliente cliente)
        {
            if (cliente.Email == null || !cliente.Email.Contains("@"))
            {
                Console.WriteLine("Email inválido! O cliente não foi salvo.");
                return;
            }
            _context.Clientes.Add(cliente);
            _context.SaveChanges();
        }

        public List<Cliente> ListarTodos()
        {
            return _context.Clientes.ToList();
        }

        public Cliente? BuscarPorEmail(string email)
        {
            return _context.Clientes.FirstOrDefault(c => c.Email == email);
        }
    }
}
