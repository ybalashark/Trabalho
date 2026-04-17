using Projeto.Data;
using Projeto.Models;
using Projeto.Repositories;
using Microsoft.EntityFrameworkCore;

var context = new AppDbContext();

// =============================================
// ATIVIDADE 1 - Cadastro de Produto
// =============================================
Console.WriteLine("===== ATIVIDADE 1 - Produtos =====");
var produtoRepo = new ProdutoRepository(context);
produtoRepo.Adicionar(new Produto { Nome = "Notebook", Preco = 3500.00 });
produtoRepo.Adicionar(new Produto { Nome = "Mouse", Preco = 150.00 });
produtoRepo.Adicionar(new Produto { Nome = "Teclado", Preco = 250.00 });

Console.WriteLine("=== Todos os Produtos ===");
foreach (var p in produtoRepo.ListarTodos())
    Console.WriteLine($"Id: {p.Id} | Nome: {p.Nome} | Preço: R${p.Preco}");

Console.WriteLine("\n=== Produtos acima de R$200 ===");
foreach (var p in produtoRepo.ListarAcimaDeValor(200))
    Console.WriteLine($"Id: {p.Id} | Nome: {p.Nome} | Preço: R${p.Preco}");

// =============================================
// ATIVIDADE 2 - Cadastro de Cliente
// =============================================
Console.WriteLine("\n===== ATIVIDADE 2 - Clientes =====");
var clienteRepo = new ClienteRepository(context);
clienteRepo.Adicionar(new Cliente { Nome = "Ana", Email = "ana@email.com" });
clienteRepo.Adicionar(new Cliente { Nome = "Bruno", Email = "brunosememail" }); // inválido
clienteRepo.Adicionar(new Cliente { Nome = "Carlos", Email = "carlos@email.com" });

Console.WriteLine("=== Todos os Clientes ===");
foreach (var c in clienteRepo.ListarTodos())
    Console.WriteLine($"Id: {c.Id} | Nome: {c.Nome} | Email: {c.Email}");

Console.WriteLine("\n=== Buscar por Email ===");
var encontrado = clienteRepo.BuscarPorEmail("ana@email.com");
if (encontrado != null)
    Console.WriteLine($"Encontrado: {encontrado.Nome} - {encontrado.Email}");

// =============================================
// ATIVIDADE 3 - Lista de Cursos
// =============================================
Console.WriteLine("\n===== ATIVIDADE 3 - Cursos =====");
var cursoRepo = new CursoRepository(context);
cursoRepo.Adicionar(new Curso { Nome = "Python", CargaHoraria = 40 });
cursoRepo.Adicionar(new Curso { Nome = "Java", CargaHoraria = 60 });
cursoRepo.Adicionar(new Curso { Nome = "C#", CargaHoraria = 80 });
cursoRepo.Adicionar(new Curso { Nome = "HTML", CargaHoraria = 20 });
cursoRepo.Adicionar(new Curso { Nome = "SQL", CargaHoraria = 30 });

Console.WriteLine("=== Cursos ordenados por Nome ===");
foreach (var c in cursoRepo.ListarTodos())
    Console.WriteLine($"Id: {c.Id} | Nome: {c.Nome} | Carga Horária: {c.CargaHoraria}h");

Console.WriteLine("\n=== Cursos com carga horária >= 40h ===");
foreach (var c in cursoRepo.FiltrarPorCargaHoraria(40))
    Console.WriteLine($"Id: {c.Id} | Nome: {c.Nome} | Carga Horária: {c.CargaHoraria}h");

// =============================================
// ATIVIDADE 4 - Controle de Estoque
// =============================================
Console.WriteLine("\n===== ATIVIDADE 4 - Estoque =====");
var estoqueRepo = new ItemEstoqueRepository(context);
estoqueRepo.Adicionar(new ItemEstoque { Nome = "Caneta", Quantidade = 50 });
estoqueRepo.Adicionar(new ItemEstoque { Nome = "Caderno", Quantidade = 3 });
estoqueRepo.Adicionar(new ItemEstoque { Nome = "Borracha", Quantidade = 10 });

estoqueRepo.BaixaEstoque(1, 47);
estoqueRepo.BaixaEstoque(2, 10); // tentativa inválida

Console.WriteLine("=== Todos os Itens ===");
foreach (var i in estoqueRepo.ListarTodos())
    Console.WriteLine($"Id: {i.Id} | Nome: {i.Nome} | Quantidade: {i.Quantidade}");

Console.WriteLine("\n=== Estoque Baixo (<=5) ===");
foreach (var i in estoqueRepo.ListarEstoqueBaixo())
    Console.WriteLine($"Id: {i.Id} | Nome: {i.Nome} | Quantidade: {i.Quantidade}");

// =============================================
// ATIVIDADE 5 - Professor e Cursos (1:N)
// =============================================
Console.WriteLine("\n===== ATIVIDADE 5 - Professor e Cursos =====");
var professor = new Professor
{
    Nome = "Carlos Silva",
    Cursos = new List<Curso>
    {
        new Curso { Nome = "C# Básico", CargaHoraria = 40 },
        new Curso { Nome = "Entity Framework", CargaHoraria = 60 }
    }
};
context.Professores.Add(professor);
context.SaveChanges();

Console.WriteLine("=== Professores e seus Cursos ===");
var professores = context.Professores.Include(p => p.Cursos).ToList();
foreach (var p in professores)
{
    Console.WriteLine($"\nProfessor: {p.Nome}");
    foreach (var c in p.Cursos)
        Console.WriteLine($"  - Curso: {c.Nome} | Carga Horária: {c.CargaHoraria}h");
}

// =============================================
// ATIVIDADE 6 - Pedido e Itens (1:N)
// =============================================
Console.WriteLine("\n===== ATIVIDADE 6 - Pedidos e Itens =====");
var pedido = new Pedido
{
    Data = DateTime.Now,
    Itens = new List<ItemPedido>
    {
        new ItemPedido { Produto = "Notebook", Quantidade = 1 },
        new ItemPedido { Produto = "Mouse", Quantidade = 2 },
        new ItemPedido { Produto = "Teclado", Quantidade = 1 }
    }
};
context.Pedidos.Add(pedido);
context.SaveChanges();

Console.WriteLine("=== Pedidos e seus Itens ===");
var pedidos = context.Pedidos.Include(p => p.Itens).ToList();
foreach (var p in pedidos)
{
    Console.WriteLine($"\nPedido Id: {p.Id} | Data: {p.Data:dd/MM/yyyy}");
    foreach (var i in p.Itens)
        Console.WriteLine($"  - Produto: {i.Produto} | Quantidade: {i.Quantidade}");
    var total = p.Itens.Sum(i => i.Quantidade);
    Console.WriteLine($"  Total de itens: {total}");
}
