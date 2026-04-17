using Projeto.Data;
using Projeto.Models;

namespace Projeto.Repositories
{
    public class CursoRepository
    {
        private readonly AppDbContext _context;

        public CursoRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Adicionar(Curso curso)
        {
            _context.Cursos.Add(curso);
            _context.SaveChanges();
        }

        public List<Curso> ListarTodos()
        {
            return _context.Cursos.OrderBy(c => c.Nome).ToList();
        }

        public List<Curso> FiltrarPorCargaHoraria(int minimo)
        {
            return _context.Cursos.Where(c => c.CargaHoraria >= minimo).ToList();
        }
    }
}
