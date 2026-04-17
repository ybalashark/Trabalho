# Projeto C# - Entity Framework com MySQL

Projeto acadêmico desenvolvido em C# com .NET 7, Entity Framework Core e MySQL.

## 📋 Sobre o Projeto

Sistema que demonstra operações CRUD usando o padrão Repository com Entity Framework Core e banco de dados MySQL. O projeto contém 6 atividades práticas:

- **Atividade 1** - Cadastro de Produtos
- **Atividade 2** - Cadastro de Clientes (com validação de e-mail)
- **Atividade 3** - Lista de Cursos
- **Atividade 4** - Controle de Estoque
- **Atividade 5** - Professor e Cursos (relacionamento 1:N)
- **Atividade 6** - Pedido e Itens (relacionamento 1:N)

## 🛠️ Tecnologias

- C# / .NET 7
- Entity Framework Core 7
- Pomelo.EntityFrameworkCore.MySql
- MySQL

## 📁 Estrutura do Projeto

```
Projeto/
├── Data/
│   └── AppDbContext.cs       # Configuração do banco de dados
├── Models/
│   ├── Estudante.cs
│   ├── Produto.cs
│   ├── Cliente.cs
│   ├── Curso.cs
│   ├── Professor.cs
│   ├── Pedido.cs
│   ├── ItemPedido.cs
│   └── ItemEstoque.cs
├── Repositories/
│   ├── EstudanteRepository.cs
│   ├── ProdutoRepository.cs
│   ├── ClienteRepository.cs
│   ├── CursoRepository.cs
│   └── ItemEstoqueRepository.cs
├── Program.cs
└── Projeto.csproj
```

## ⚙️ Como Configurar

### Pré-requisitos

- [.NET 7 SDK](https://dotnet.microsoft.com/download/dotnet/7.0)
- [MySQL](https://dev.mysql.com/downloads/mysql/)

### Passo a Passo

**1. Clone o repositório:**
```bash
git clone https://github.com/SEU_USUARIO/SEU_REPOSITORIO.git
cd SEU_REPOSITORIO/Projeto
```

**2. Crie o banco de dados no MySQL:**
```sql
CREATE DATABASE escoladb;
```

**3. Crie as tabelas:**
```sql
USE escoladb;

CREATE TABLE Estudantes (Id INT AUTO_INCREMENT PRIMARY KEY, Nome VARCHAR(255), Email VARCHAR(255), Idade INT);
CREATE TABLE Professores (Id INT AUTO_INCREMENT PRIMARY KEY, Nome VARCHAR(255));
CREATE TABLE Cursos (Id INT AUTO_INCREMENT PRIMARY KEY, Nome VARCHAR(255), CargaHoraria INT, ProfessorId INT, FOREIGN KEY (ProfessorId) REFERENCES Professores(Id));
CREATE TABLE Clientes (Id INT AUTO_INCREMENT PRIMARY KEY, Nome VARCHAR(255), Email VARCHAR(255));
CREATE TABLE Produtos (Id INT AUTO_INCREMENT PRIMARY KEY, Nome VARCHAR(255), Preco DOUBLE);
CREATE TABLE Estoques (Id INT AUTO_INCREMENT PRIMARY KEY, Nome VARCHAR(255), Quantidade INT);
CREATE TABLE Pedidos (Id INT AUTO_INCREMENT PRIMARY KEY, Data DATETIME);
CREATE TABLE ItensPedidos (Id INT AUTO_INCREMENT PRIMARY KEY, Produto VARCHAR(255), Quantidade INT, PedidoId INT, FOREIGN KEY (PedidoId) REFERENCES Pedidos(Id));
```

**4. Configure a connection string em `Data/AppDbContext.cs`:**
```csharp
var connectionString = "Server=localhost;Port=3306;Database=escoladb;User=SEU_USUARIO;Password=SUA_SENHA;";
```

**5. Restaure os pacotes e execute:**
```bash
dotnet restore
dotnet run
```
