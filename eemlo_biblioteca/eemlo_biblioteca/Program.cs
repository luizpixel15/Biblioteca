using System;
using System.Linq;
using System.Collections.Generic;

public class Program
{
    // Instâncias dos Repositórios
    private static readonly LivroRepository _livroRepo = new LivroRepository();
    private static readonly UsuarioRepository _usuarioRepo = new UsuarioRepository();

    public static void Main(string[] args)
    {
        Console.WriteLine("Bem-vindo(a) à Biblioteca Persistente (MySQL)!");
        int opcao;

        do
        {
            ExibirMenu();
            if (int.TryParse(Console.ReadLine(), out opcao))
            {
                switch (opcao)
                {
                    case 1: CadastrarLivro(); break;
                    case 2: ListarLivros(); break;
                    case 3: CadastrarUsuario(); break;
                    case 4: ListarUsuarios(); break;
                    case 5: EmprestarLivro(); break;
                    case 6: DevolverLivro(); break;
                    case 7: ListarEmprestimosAtivos(); break;
                    case 8:
                        Console.WriteLine("Saindo do sistema. Até mais!");
                        break;
                    default:
                        Console.WriteLine("Opção inválida. Tente novamente.");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Entrada inválida. Digite um número.");
            }
            Console.WriteLine();
        } while (opcao != 8);
    }

    // --- Métodos de Controle ---

    static void ExibirMenu()
    {
        Console.WriteLine("--------------------------------------");
        Console.WriteLine("           MENU PRINCIPAL (BD)        ");
        Console.WriteLine("--------------------------------------");
        Console.WriteLine("  LIVROS");
        Console.WriteLine("1. Cadastrar Novo Livro");
        Console.WriteLine("2. Listar Todos os Livros");
        Console.WriteLine("--------------------------------------");
        Console.WriteLine("  USUÁRIOS");
        Console.WriteLine("3. Cadastrar Novo Usuário");
        Console.WriteLine("4. Listar Todos os Usuários");
        Console.WriteLine("--------------------------------------");
        Console.WriteLine("  OPERAÇÕES");
        Console.WriteLine("5. Emprestar Livro");
        Console.WriteLine("6. Devolver Livro");
        Console.WriteLine("7. Listar Empréstimos Ativos");
        Console.WriteLine("--------------------------------------");
        Console.WriteLine("8. Sair");
        Console.WriteLine("--------------------------------------");
        Console.Write("Escolha uma opção: ");
    }

    // -----------------------------------------------------
    // CADASTRO DE LIVRO (COM ENTRADA DE QUANTIDADE)
    // -----------------------------------------------------
    static void CadastrarLivro()
    {
        Console.WriteLine("\n--- Cadastro de Livro ---");
        Console.Write("Título: ");
        string titulo = Console.ReadLine();
        Console.Write("Autor: ");
        string autor = Console.ReadLine();

        int quantidade = 0;
        bool entradaValida = false;

        // Loop para garantir que a quantidade seja um número inteiro positivo
        while (!entradaValida)
        {
            Console.Write("Quantidade de cópias a cadastrar: ");
            if (int.TryParse(Console.ReadLine(), out quantidade) && quantidade > 0)
            {
                entradaValida = true;
            }
            else
            {
                Console.WriteLine("❌ Entrada inválida. Digite um número inteiro maior que zero.");
            }
        }

        Livro novoLivro = new Livro { Titulo = titulo, Autor = autor };

        // Chama o repositório passando a quantidade
        _livroRepo.Cadastrar(novoLivro, quantidade);

        // LÓGICA DE CONTAGEM DE LIVROS DISPONÍVEIS
        List<Livro> todosLivros = _livroRepo.ListarTodos();
        int disponiveis = todosLivros.Count(l => l.Disponivel == true);

        Console.WriteLine($"\n✅ Foram cadastradas {quantidade} cópias do livro '{titulo}'.");
        Console.WriteLine($"ℹ️  Agora há um total de **{disponiveis} títulos disponíveis** para empréstimo no acervo.");
    }

    static void ListarLivros()
    {
        Console.WriteLine("\n--- Lista de Livros no Acervo ---");
        List<Livro> livros = _livroRepo.ListarTodos();

        if (livros.Count == 0)
        {
            Console.WriteLine("O acervo de livros está vazio.");
            return;
        }

        foreach (var livro in livros)
        {
            Console.WriteLine(livro.ToString());
        }
        Console.WriteLine($"\nTotal de livros: {livros.Count}");
    }

    static void CadastrarUsuario()
    {
        Console.WriteLine("\n--- Cadastro de Usuário ---");
        Console.Write("Nome: ");
        string nome = Console.ReadLine();
        Console.Write("E-mail: ");
        string email = Console.ReadLine();

        Usuario novoUsuario = new Usuario { Nome = nome, Email = email };
        _usuarioRepo.Cadastrar(novoUsuario);
    }

    static void ListarUsuarios()
    {
        Console.WriteLine("\n--- Lista de Usuários Cadastrados ---");
        List<Usuario> usuarios = _usuarioRepo.ListarTodos();

        if (usuarios.Count == 0)
        {
            Console.WriteLine("Não há usuários cadastrados.");
            return;
        }

        foreach (var usuario in usuarios)
        {
            Console.WriteLine(usuario.ToString());
        }
        Console.WriteLine($"\nTotal de usuários: {usuarios.Count}");
    }


    // -----------------------------------------------------
    // EMPRÉSTIMO (LÓGICA DE CÓPIAS)
    // -----------------------------------------------------

    static void EmprestarLivro()
    {
        Console.WriteLine("\n--- Empréstimo de Livro ---");

        Console.Write("E-mail do Usuário: ");
        string emailUsuario = Console.ReadLine();

        Console.Write("Título do Livro: ");
        string tituloLivro = Console.ReadLine();

        // 1. Buscar Usuário
        Usuario usuario = _usuarioRepo.BuscarPorEmail(emailUsuario);
        if (usuario == null) { Console.WriteLine("\n❌ Erro: Usuário não encontrado."); return; }
        if (usuario.LivroEmprestadoId.HasValue) { Console.WriteLine($"\n❌ Erro: O usuário '{usuario.Nome}' já tem um livro emprestado."); return; }

        // 2. Contar quantas cópias estão disponíveis (NOVO)
        int copiasDisponiveis = _livroRepo.ContarCopiasDisponiveis(tituloLivro);

        if (copiasDisponiveis == 0)
        {
            Console.WriteLine($"\n❌ Erro: O livro '{tituloLivro}' não tem cópias disponíveis para empréstimo.");
            return;
        }

        // 3. Buscar UMA cópia específica para realizar o empréstimo
        // Usamos o novo método do repositório para pegar a primeira cópia livre
        Livro copiaParaEmprestimo = _livroRepo.BuscarPrimeiraCopiaDisponivelPorTitulo(tituloLivro);

        if (copiaParaEmprestimo == null)
        {
            Console.WriteLine("\n❌ Erro: Não foi possível selecionar uma cópia disponível para empréstimo.");
            return;
        }

        // 4. Realizar o Empréstimo (Atualizando o BD)
        try
        {
            // A. Atualizar a cópia específica (marcar como indisponível)
            _livroRepo.AtualizarDisponibilidade(copiaParaEmprestimo.Id, false);

            // B. Atualizar o usuário (registrar o ID da cópia emprestada)
            _usuarioRepo.AtualizarEmprestimo(usuario.Id, copiaParaEmprestimo.Id);

            Console.WriteLine($"\n✅ Sucesso: Uma cópia do livro '{copiaParaEmprestimo.Titulo}' (ID: {copiaParaEmprestimo.Id}) foi emprestada para '{usuario.Nome}'.");
            Console.WriteLine($"ℹ️  Restam **{copiasDisponiveis - 1} cópias** disponíveis deste título.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n❌ Erro ao realizar empréstimo: {ex.Message}");
        }
    }

    static void DevolverLivro()
    {
        Console.WriteLine("\n--- Devolução de Livro ---");

        Console.Write("E-mail do Usuário: ");
        string emailUsuario = Console.ReadLine();

        Usuario usuario = _usuarioRepo.BuscarPorEmail(emailUsuario);
        if (usuario == null) { Console.WriteLine("\n❌ Erro: Usuário não encontrado."); return; }
        if (!usuario.LivroEmprestadoId.HasValue) { Console.WriteLine($"\n❌ Erro: O usuário '{usuario.Nome}' não tem nenhum livro emprestado para devolver."); return; }

        int livroIdParaDevolucao = usuario.LivroEmprestadoId.Value;

        // Tenta buscar o livro pelo ID que está no registro do usuário (agora ele é o ID da cópia)
        Livro livroDevolvido = _livroRepo.ListarTodos().FirstOrDefault(l => l.Id == livroIdParaDevolucao);

        try
        {
            if (livroDevolvido != null)
            {
                _livroRepo.AtualizarDisponibilidade(livroIdParaDevolucao, true);
            }

            _usuarioRepo.AtualizarEmprestimo(usuario.Id, null);

            string titulo = livroDevolvido != null ? livroDevolvido.Titulo : $"ID: {livroIdParaDevolucao}";
            Console.WriteLine($"\n✅ Sucesso: O livro '{titulo}' foi devolvido por '{usuario.Nome}' e está novamente disponível.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n❌ Erro ao realizar devolução: {ex.Message}");
        }
    }

    static void ListarEmprestimosAtivos()
    {
        Console.WriteLine("\n--- Livros Emprestados e Responsáveis ---");

        List<Usuario> usuarios = _usuarioRepo.ListarTodos();
        var emprestimos = usuarios.Where(u => u.LivroEmprestadoId.HasValue).ToList();

        if (emprestimos.Count == 0)
        {
            Console.WriteLine("Nenhum livro está emprestado no momento.");
            return;
        }

        List<Livro> livros = _livroRepo.ListarTodos();

        foreach (var usuario in emprestimos)
        {
            // Busca a cópia específica pelo ID de empréstimo
            Livro livroEmprestado = livros.FirstOrDefault(l => l.Id == usuario.LivroEmprestadoId.Value);

            string tituloLivro = livroEmprestado != null ? livroEmprestado.Titulo : $"[Cópia ID {usuario.LivroEmprestadoId.Value} não encontrada]";

            Console.WriteLine($"Livro: '{tituloLivro}' | Cópia ID: {usuario.LivroEmprestadoId.Value} | Emprestado para: {usuario.Nome} (E-mail: {usuario.Email})");
        }

        Console.WriteLine($"\nTotal de empréstimos ativos: {emprestimos.Count}");
    }

}