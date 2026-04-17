using Microsoft.EntityFrameworkCore;
using Projeto.Models;

namespace Projeto.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Estudante> Estudantes { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Curso> Cursos { get; set; }
        public DbSet<ItemEstoque> Estoques { get; set; }
        public DbSet<Professor> Professores { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<ItemPedido> ItensPedidos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // ATENÇÃO: Altere os campos abaixo com suas credenciais do MySQL
            // Server   = endereço do servidor (normalmente localhost)
            // Port     = porta do MySQL (normalmente 3306)
            // Database = nome do banco de dados
            // User     = seu usuário do MySQL
            // Password = sua senha do MySQL
            var connectionString = "Server=localhost;Port=3306;Database=escoladb;User=SEU_USUARIO;Password=SUA_SENHA;";

            optionsBuilder.UseMySql(
                connectionString,
                ServerVersion.AutoDetect(connectionString)
            );
        }
    }
}
