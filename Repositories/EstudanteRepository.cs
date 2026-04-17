using Projeto.Data;
using Projeto.Models;

namespace Projeto.Repositories
{
    public class EstudanteRepository
    {
        private readonly AppDbContext _context;

        public EstudanteRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Adicionar(Estudante estudante)
        {
            _context.Estudantes.Add(estudante);
            _context.SaveChanges();
        }

        public List<Estudante> ListarTodos()
        {
            return _context.Estudantes.ToList();
        }
    }
}
