using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics.X86;
using System.Security.Cryptography;


class Usuario
{
    public string Nome { get; set; }
    public string Login { get; set; }
    public string Senha { get; set; }
}

class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public double Preco { get; set; }
    public int Quantidade { get; set; }
}

class Program
{
    static List<Usuario> usuarios = new List<Usuario>();
    static List<Produto> produtos = new List<Produto>();

    static void Main()
    {
        CarregarProdutos();

        Console.WriteLine("SISTEMA DE LOGIN");

        while (true)
        {
            Console.WriteLine("\n1 - Login");
            Console.WriteLine("2 - Cadastro");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha: ");
            string opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    if (FazerLogin())
                    {
                        MenuProdutos();
                    }
                    break;

                case "2":
                    CadastrarUsuario();
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
        }
    }

    static void CadastrarUsuario()
    {
        Console.WriteLine("\nCADASTRO");

        Usuario novo = new Usuario();

        Console.Write("Nome: ");
        novo.Nome = Console.ReadLine();

        Console.Write("Login: ");
        novo.Login = Console.ReadLine();

        Console.Write("Senha: ");
        novo.Senha = Console.ReadLine();

        usuarios.Add(novo);

        Console.WriteLine("Cadastro realizado com sucesso!");
    }

    static bool FazerLogin()
    {
        Console.WriteLine("\nLOGIN");

        Console.Write("Login: ");
        string login = Console.ReadLine();

        Console.Write("Senha: ");
        string senha = Console.ReadLine();

        foreach (var usuario in usuarios)
        {
            if (usuario.Login == login && usuario.Senha == senha)
            {
                Console.WriteLine("Login realizado com sucesso!");
                return true;
            }
        }

        Console.WriteLine("Login inválido.");
        return false;
    }

    static void MenuProdutos()
    {
        while (true)
        {
            Console.WriteLine("\nMENU DE PRODUTOS");
            Console.WriteLine("1 - Listar Produtos");
            Console.WriteLine("2 - Cadastrar Produto");
            Console.WriteLine("3 - Editar Produto");
            Console.WriteLine("4 - Deletar Produto");
            Console.WriteLine("0 - Logout");

            Console.Write("Escolha: ");
            string opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    ListarProdutos();
                    break;

                case "2":
                    CadastrarProduto();
                    break;

                case "3":
                    EditarProduto();
                    break;

                case "4":
                    DeletarProduto();
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
        }
    }

    static void ListarProdutos()
    {
        Console.WriteLine("\nLISTA DE PRODUTOS");

        foreach (var p in produtos)
        {
            Console.WriteLine($"ID: {p.Id}");
            Console.WriteLine($"Nome: {p.Nome}");
            Console.WriteLine($"Preço: R$ {p.Preco}");
            Console.WriteLine($"Quantidade: {p.Quantidade}");
            Console.WriteLine("-----------------------");
        }
    }

    static void CadastrarProduto()
    {
        Produto novo = new Produto();

        Console.Write("\nID: ");
        novo.Id = int.Parse(Console.ReadLine());

        Console.Write("Nome: ");
        novo.Nome = Console.ReadLine();

        Console.Write("Preço: ");
        novo.Preco = double.Parse(Console.ReadLine());

        Console.Write("Quantidade: ");
        novo.Quantidade = int.Parse(Console.ReadLine());

        produtos.Add(novo);

        Console.WriteLine("Produto cadastrado com sucesso!");
    }

    static void EditarProduto()
    {
        Console.Write("\nDigite o ID do produto: ");
        int id = int.Parse(Console.ReadLine());

        foreach (var p in produtos)
        {
            if (p.Id == id)
            {
                Console.Write("Novo nome: ");
                p.Nome = Console.ReadLine();

                Console.Write("Novo preço: ");
                p.Preco = double.Parse(Console.ReadLine());

                Console.Write("Nova quantidade: ");
                p.Quantidade = int.Parse(Console.ReadLine());

                Console.WriteLine("Produto atualizado!");
                return;
            }
        }

        Console.WriteLine("Produto não encontrado.");
    }

    static void DeletarProduto()
    {
        Console.Write("\nDigite o ID do produto: ");
        int id = int.Parse(Console.ReadLine());

        for (int i = 0; i < produtos.Count; i++)
        {
            if (produtos[i].Id == id)
            {
                produtos.RemoveAt(i);
                Console.WriteLine("Produto removido!");
                return;
            }
        }

        Console.WriteLine("Produto não encontrado.");
    }

    static void CarregarProdutos()
    {
        produtos.Add(new Produto { Id = 1, Nome = "Mouse Gamer", Preco = 150, Quantidade = 10 });
        produtos.Add(new Produto { Id = 2, Nome = "Teclado Mecânico", Preco = 300, Quantidade = 8 });
        produtos.Add(new Produto { Id = 3, Nome = "Monitor 24", Preco = 900, Quantidade = 5 });
        produtos.Add(new Produto { Id = 4, Nome = "Headset", Preco = 250, Quantidade = 12 });
        produtos.Add(new Produto { Id = 5, Nome = "Notebook", Preco = 3500, Quantidade = 3 });
        produtos.Add(new Produto { Id = 6, Nome = "Cadeira Gamer", Preco = 1200, Quantidade = 4 });
        produtos.Add(new Produto { Id = 7, Nome = "Webcam HD", Preco = 180, Quantidade = 7 });
        produtos.Add(new Produto { Id = 8, Nome = "SSD 1TB", Preco = 450, Quantidade = 6 });
        produtos.Add(new Produto { Id = 9, Nome = "Placa de Vídeo", Preco = 2500, Quantidade = 2 });
        produtos.Add(new Produto { Id = 10, Nome = "Processador i7", Preco = 1800, Quantidade = 3 });
    }
}