
using System.Security.AccessControl;
using System.Security.Cryptography.X509Certificates;

List<Usuario> usuarios = new List<Usuario>();

string espaco = "--------------------------------------";
int idUsuario = 1;
int idTarefa = 1;

executarSistema();


void executarSistema()
{

    bool executando = true;


    while (executando)
    {
        Console.Clear();

        Console.WriteLine("Seja bem ao Sistema de Gestão de Tarefas!");
        Console.WriteLine(espaco);
        Console.WriteLine("1. Adicionar Usuários");
        Console.WriteLine("2. Listar Usuários");
        Console.WriteLine("3. Editar Usuários");
        Console.WriteLine("4. Remover Usuários");
        Console.WriteLine("5. Adicionar Tarefas");
        Console.WriteLine("6. Listar Tarefas");
        Console.WriteLine("7. Editar Tarefas");
        Console.WriteLine("8. Remover Tarefas");
        Console.WriteLine("0. Sair");
        Console.WriteLine(espaco);
        Console.Write("Digite uma das opções acima: ");

        string? entradaMenu = Console.ReadLine();

        bool entradaValida = int.TryParse(entradaMenu, out int opcao);

        if (string.IsNullOrWhiteSpace(entradaMenu))
        {
            Console.WriteLine("Opção inexistente!");
            Console.ReadKey();
            return;
        }

        if (!entradaValida)
        {
            Console.WriteLine("Digite uma opção válida!");
            Console.ReadKey();
            continue;
        }

        switch (opcao)
        {
            case 1: adicionarUsuarios(); break;
            case 2: listarUsuarios(); break;
            case 3: editarUsuarios(); break;
            case 4: removerUSuarios(); break;
            case 5: adicionarTarefas(); break;
            case 6: listarTarefas(); break;
            case 7: editarTarefas(); break;
            case 8: removerTarefas(); break;
            case 0: executando = false; break;
            default:
                Console.WriteLine("Opção inválida!");
                Console.ReadKey();
                break;
        }

    }
}

void adicionarUsuarios()
{

    Console.Clear();

    Console.Write("Digite o nome do usuário: ");
    string? entradaNome = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(entradaNome))
    {
        Console.WriteLine("O nome não pode ser vazio!");
        Console.ReadLine();
        return;
    }

    foreach (char caracteres in entradaNome)
    {
        if (char.IsDigit(caracteres))
        {
            Console.WriteLine("O nome não pode ter números ou caracteres especiais!");
            Console.ReadKey();
            return;
        }
    }

    Console.Write("Digite a idade do usuário: ");
    string? entradaIdade = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(entradaIdade))
    {
        Console.WriteLine("A idade não pode ser nula!");
    }

    if (!int.TryParse(entradaIdade, out int idadeValida))
    {
        Console.WriteLine("Idade inválida!");
        Console.ReadKey();
        return;
    }

    try
    {
        Usuario usuario = new Usuario(entradaNome, idadeValida, idUsuario);

        usuarios.Add(usuario);
        idUsuario++;

        Console.WriteLine("Usuário cadastrado com sucesso!");
    }
    catch
    {
        Console.WriteLine("Não foi possível cadastrar o usuário.");
    }

    Console.ReadKey();

}

void listarUsuarios()
{
    Console.Clear();
    Console.WriteLine("Lista de usuários cadastrados:");

    if (usuarios.Count == 0)
    {
        Console.WriteLine("Nao há usuários cadastrados no momento.");
        Console.ReadKey();
        return;
    }
    else
    {
        foreach (Usuario usuario in usuarios)
        {
            Console.WriteLine(espaco);

            Console.WriteLine($"Nome: {usuario.Nome}");
            Console.WriteLine($"Idade: {usuario.Idade}");
            Console.WriteLine($"Id: {usuario.Id}");

        }
        Console.ReadKey();


    }
}

void editarUsuarios()
{
    Console.Clear();

    if (usuarios.Count == 0)
    {
        Console.WriteLine("Nao há usuários cadastrados no momento.");
        Console.ReadKey();
        return;
    }
    else
    {
        foreach (Usuario usuario in usuarios)
        {
            Console.WriteLine("Lista de usuários cadastrados: ");
            Console.WriteLine(espaco);

            Console.WriteLine($"Nome: {usuario.Nome}");
            Console.WriteLine($"Idade: {usuario.Idade}");
            Console.WriteLine($"Id: {usuario.Id}");

        }
    }


    Console.Write("Digite o id do usuário: ");
    string? entradaid = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(entradaid))
    {
        Console.WriteLine("Id inválido.");
        Console.ReadKey();
        return;
    }

    if (!int.TryParse(entradaid, out int idValido))
    {
        Console.WriteLine("Formato de id inválido!");
        Console.ReadKey();
        return;
    }

    Usuario? usuarioEncontrado = null;

    foreach (Usuario usuario in usuarios)
    {
        if (idValido == usuario.Id)
        {
            usuarioEncontrado = usuario;
            break;
        }
    }

    if (usuarioEncontrado == null)
    {
        Console.WriteLine("Não existe este usuário no sistema.");
        Console.ReadKey();
        return;
    }

    Console.WriteLine("Usuário encontrado com sucesso!");
    Console.WriteLine(espaco);

    Console.Write("Digite o novo nome: ");
    string? novoNome = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(novoNome))
    {
        Console.WriteLine("Nome inválido!");
        Console.ReadKey();
        return;
    }

    foreach (char caracteres in novoNome)
    {
        if (char.IsDigit(caracteres))
        {
            Console.WriteLine("O nome não pode conter números ou caracteres especiais!");
            Console.ReadKey();
            return;
        }
    }


    Console.Write("Digite a nova idade: ");
    string? entradaIdade = Console.ReadLine();


    if (string.IsNullOrWhiteSpace(entradaIdade))
    {
        Console.WriteLine("Idade não pode ser nula!");
        Console.ReadKey();
        return;
    }

    if (!int.TryParse(entradaIdade, out int idadeValida))
    {
        Console.WriteLine("A idade não pode ser letras ou caracteres especiais!");
        Console.ReadKey();
        return;
    }


    usuarioEncontrado.AlterarNome(novoNome);
    usuarioEncontrado.AlterarIdade(idadeValida);
    Console.WriteLine("Daddos atualizados com sucesso!");
    Console.ReadKey();



}

void removerUSuarios()
{
    Console.Clear();

    if (usuarios.Count == 0)
    {
        Console.WriteLine("Nao há usuários cadastrados no momento.");
        Console.ReadKey();
        return;
    }
    else
    {
        foreach (Usuario usuario in usuarios)
        {
            Console.WriteLine("Lista de usuários cadastrados: ");
            Console.WriteLine(espaco);

            Console.WriteLine($"Nome: {usuario.Nome}");
            Console.WriteLine($"Idade: {usuario.Idade}");
            Console.WriteLine($"Id: {usuario.Id}");

        }
    }

    Console.Write("Digite o Id do usuário: ");
    string? entradaId = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(entradaId))
    {
        Console.WriteLine("O id não pode ser nulo.");
        Console.ReadKey();
        return;
    }

    if (!int.TryParse(entradaId, out int idValido))
    {
        Console.WriteLine("Formato de Id inválido.");
        Console.ReadKey();
        return;
    }

    Usuario? usuarioEncontrado = null;

    foreach (Usuario usuario in usuarios)
    {
        if (idValido == usuario.Id)
        {
            usuarioEncontrado = usuario;
            break;
        }
    }

    if (usuarioEncontrado == null)
    {
        Console.WriteLine("Nenhum usuário encontrado no sistema!");
        Console.ReadKey();
        return;
    }

    Console.WriteLine("Usuário encontrado com sucesso!");
    Console.WriteLine(espaco);

    Console.WriteLine("Tem certeza que deseja remove-lo? (S/N)");
    Console.WriteLine("1. Sim");
    Console.WriteLine("2. Não");
    string? entradaOpcao = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(entradaOpcao))
    {
        Console.WriteLine("Opção não pode ser nula.");
        Console.ReadKey();
        return;
    }

    if (!int.TryParse(entradaOpcao, out int opcaoValida))
    {
        Console.WriteLine("Formato de opção inválida");
        Console.ReadKey();
        return;
    }

    switch (opcaoValida)
    {
        case 1:
            usuarios.Remove(usuarioEncontrado);
            Console.WriteLine("Usuário removido com sucesso!");
            Console.ReadKey();
            break;
        case 2:
            Console.WriteLine("Operação cancelada!");
            Console.ReadKey();
            break;

        default:
            Console.WriteLine("opção inexistente");
            Console.ReadKey();
            break;
    }
}

void adicionarTarefas()
{
    Console.Clear();

    if (usuarios.Count == 0)
    {
        Console.WriteLine("Nao há usuários cadastrados no momento.");
        Console.ReadKey();
        return;
    }
    else
    {
        foreach (Usuario usuario in usuarios)
        {
            Console.WriteLine("Lista de usuários cadastrados: ");
            Console.WriteLine(espaco);

            Console.WriteLine($"Nome: {usuario.Nome}");
            Console.WriteLine($"Idade: {usuario.Idade}");
            Console.WriteLine($"Id: {usuario.Id}");

        }
    }

    Console.Write("Digite o id do usuário: ");
    string? entradaId = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(entradaId))
    {
        Console.WriteLine("Entrada não pode ser vazia!");
        Console.ReadKey();
        return;
    }


    if (!int.TryParse(entradaId, out int idValido))
    {
        Console.WriteLine("Id inválido!");
        Console.ReadKey();
        return;
    }

    Usuario? usuarioEncontrado = null;

    foreach (Usuario usuario in usuarios)
    {
        if (usuario.Id == idValido)
        {
            usuarioEncontrado = usuario;
            break;
        }
    }

    if (usuarioEncontrado == null)
    {
        Console.WriteLine("Usuário não encontrado no sistema!");
        Console.ReadKey();
        return;
    }

    Console.WriteLine("Usuário encontrado com sucesso!");
    Console.WriteLine(espaco);

    Console.Write("Digite o titúlo da tarefa: ");
    string? entradaTitulo = Console.ReadLine();
    Console.Write("Digite a descrição da tarefa: ");
    string? entradaDescricao = Console.ReadLine();

    try

    {
        Tarefa tarefas = new Tarefa(idTarefa, entradaTitulo!, entradaDescricao!);
        usuarioEncontrado.tarefas.Add(tarefas);
        idTarefa++;

        Console.WriteLine("Tarefa adicionada com sucesso!");



    }
    catch
    {
        Console.WriteLine("Não foi possível adicionar esta tarefa!");
    }

    Console.ReadKey();
}

void listarTarefas()
{
    Console.Clear();

    Console.Write("Digite o id do Usuário: ");
    string? entradaId = Console.ReadLine();


    if (string.IsNullOrWhiteSpace(entradaId))
    {
        Console.WriteLine("A entrada não pode ser nula.");
        Console.ReadKey();
        return;
    }

    if (!int.TryParse(entradaId, out int idValido))
    {
        Console.WriteLine("Formato de ID Incorreto.");
        Console.ReadKey();
        return;
    }
    Usuario? usuarioEncontrado = null;



    foreach (Usuario usuario in usuarios)
    {
        if (idValido == usuario.Id)
        {
            usuarioEncontrado = usuario;
            break;
        }
    }

    if (usuarioEncontrado == null)
    {
        Console.WriteLine("Usuário não encontrado no sistema!");
        Console.ReadKey();
        return;
    }

    if (usuarioEncontrado.tarefas.Count == 0)
    {
        Console.WriteLine("Usuário não possui tarefas adicionadas!");
        Console.ReadKey();
        return;
    }


    foreach (Tarefa tarefa in usuarioEncontrado.tarefas)
    {
        Console.WriteLine($"Titulo: {tarefa.Titulo}");
        Console.WriteLine($"Descricao: {tarefa.Descricao}");
        Console.WriteLine($"Estado: {tarefa.Concluido}");
        Console.WriteLine($"Id: {tarefa.Id}");
        Console.WriteLine(espaco);
    }

    Console.ReadKey();


}

void editarTarefas()
{
    Console.Clear();

    if (usuarios.Count == 0)
    {
        Console.WriteLine("Nao há usuários cadastrados no momento.");
        Console.ReadKey();
        return;
    }
    else
    {
        foreach (Usuario usuario in usuarios)
        {
            Console.WriteLine("Lista de usuários cadastrados: ");
            Console.WriteLine(espaco);

            Console.WriteLine($"Nome: {usuario.Nome}");
            Console.WriteLine($"Idade: {usuario.Idade}");
            Console.WriteLine($"Id: {usuario.Id}");

        }
    }

    Console.Write("Digite o Id do Usuário: ");
    string? entradaId = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(entradaId))
    {
        Console.WriteLine("O Id não pode ser nulo!");
        Console.ReadKey();
        return;
    }

    if (!int.TryParse(entradaId, out int idValido))
    {
        Console.WriteLine("Formato de Id incorreto!");
        Console.ReadKey();
        return;
    }

    Usuario? usuarioEncontrado = null;

    foreach (Usuario usuario in usuarios)
    {
        if (idValido == usuario.Id)
        {
            usuarioEncontrado = usuario;
            break;
        }
    }

    if (usuarioEncontrado == null)
    {
        Console.WriteLine("Usuário não encontrado no sistema!");
        Console.ReadKey();
        return;
    }
    Console.Clear();
    Console.WriteLine("Usuário encontrado com sucesso!");
    Console.WriteLine(espaco);


    Console.Write("Digite o id da Tarefa: ");
    string? entradaTarefa = Console.ReadLine();

    Tarefa? tarefaEncontrada = null;

    if (string.IsNullOrWhiteSpace(entradaTarefa))
    {
        Console.WriteLine("O Id não pode ser nulo!");
        Console.ReadKey();
        return;
    }

    if (!int.TryParse(entradaTarefa, out int tarefaValida))
    {
        Console.WriteLine("Formato inválido!");
        Console.ReadKey();
        return;
    }

    foreach (Tarefa tarefa in usuarioEncontrado.tarefas)
    {
        if (tarefaValida == tarefa.Id)
        {
            tarefaEncontrada = tarefa;
            break;
        }
    }

    if (tarefaEncontrada == null)
    {
        Console.WriteLine("Nenhuma tarefa encontrada para este usuário.");
        Console.ReadKey();
        return;
    }

    Console.WriteLine("Tarefa encontrada com sucesso!");
    Console.WriteLine(espaco);

    Console.Write("Digite o novo título da tarefa: ");
    string? entradaTitTarefa = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(entradaTitTarefa))
    {
        Console.WriteLine("O título da tarefa não pode ser nulo!");
        Console.ReadKey();
        return;
    }

    Console.Write("Digite a nova descrição da tarefa: ");
    string? entradaDescTarefa = Console.ReadLine();
    Console.WriteLine(espaco);

    if (string.IsNullOrWhiteSpace(entradaDescTarefa))
    {
        Console.WriteLine("A descrição não pode ser nula!");
        Console.ReadKey();
        return;
    }
    Console.WriteLine("Status da tarefa: ");
    Console.WriteLine(espaco);
    Console.WriteLine("1. Conclúida");
    Console.WriteLine("2. Não concluída");
    Console.Write("Digite o status da tarefa: ");
    string? opcaoStatus = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(opcaoStatus))
    {
        Console.WriteLine("A opção não pode ser nula!");
        return;
    }

    if (!int.TryParse(opcaoStatus, out int statusValido))
    {
        Console.WriteLine("Formato de opção inválido;");
        Console.ReadKey();
        return;
    }

    switch (statusValido)
    {
        case 1: tarefaEncontrada.Concluir(); break;
        case 2: tarefaEncontrada.EmConclusão(); break;
        default:
            Console.WriteLine("Opção inválida!");
            Console.ReadKey();
            break;
    }



    tarefaEncontrada.AlterarTitulo(entradaTitTarefa);
    tarefaEncontrada.AlterarDescricao(entradaDescTarefa);

    Console.WriteLine("Edição concluída com sucesso!");
    Console.ReadKey();

}

void removerTarefas()
{
    Console.Clear();


    if (usuarios.Count == 0)
    {
        Console.WriteLine("Não há nenhum usuário cadastrado no sistema!");
        Console.ReadKey();
        return;
    }

    foreach (Usuario usuario in usuarios)
    {
        Console.WriteLine("Lista de Usuários cadastrados:");
        Console.WriteLine(espaco);
        Console.WriteLine($"Nome: {usuario.Nome}");
        Console.WriteLine($"Idade: {usuario.Idade}");
        Console.WriteLine($"Id: {usuario.Id}");
    }

    Console.Write("Digite o Id do Usuário: ");
    string? entradaId = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(entradaId))
    {
        Console.WriteLine("O Id não pode ser nulo.");
        Console.ReadKey();
        return;
    }

    if (!int.TryParse(entradaId, out int idValido))
    {
        Console.WriteLine("Formato de id inválido!");
        Console.ReadKey();
        return;
    }

    Usuario? usuarioEncontrado = null;

    foreach (Usuario usuario in usuarios)
    {
        if (usuario.Id == idValido)
        {
            usuarioEncontrado = usuario;
            break;
        }

    }

    if (usuarioEncontrado == null)
    {
        Console.WriteLine("Não há nenhum usuário cadastrado no sistema.");
        Console.ReadKey();
        return;
    }

    Console.Clear();
    Console.Write("Digite o Id da Tarefa: ");
    string? entradaIdTaref = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(entradaIdTaref))
    {
        Console.WriteLine("O Id da tarefa não pode ser vazio!");
        Console.ReadKey();
        return;
    }

    if (!int.TryParse(entradaIdTaref, out int tarefaValida))
    {
        Console.WriteLine("Formato de id da tarefa inválido!");
        Console.ReadKey();
        return;
    }

    Tarefa? tarefaEncontrada = null;

    foreach (Tarefa tarefa in usuarioEncontrado.tarefas)
    {
        if (tarefa.Id == tarefaValida)
        {
            tarefaEncontrada = tarefa;
            break;
        }
    }

    if (tarefaEncontrada == null)
    {
        Console.WriteLine("Não há tarefas para este usuário.");
        Console.ReadKey();
        return;
    }

    Console.WriteLine("Tem certeza que deseja remover esta tarefa?");
    Console.WriteLine(espaco);
    Console.WriteLine("S/N");
    Console.WriteLine("1. Sim");
    Console.WriteLine("2. Não");

    string? entradaOpcao = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(entradaOpcao))
    {
        Console.WriteLine("A opção não pode ser nula!");
        Console.ReadKey();
        return;
    }

    if (!int.TryParse(entradaOpcao, out int opcaoValida))
    {
        Console.WriteLine("Formato de opção inválido.");
        Console.ReadKey();
        return;
    }

    switch (opcaoValida)
    {
        case 1:
            usuarioEncontrado.tarefas.Remove(tarefaEncontrada);
            Console.WriteLine("Tarefa removida com sucesso!");
            Console.ReadKey();
            break;
        case 2:
            Console.WriteLine("Operação cancelada!");
            Console.ReadKey();
            break;
        default:
            Console.WriteLine("Opcão inexistente!");
            Console.ReadKey();
            break;
    }



}


class Usuario
{
    public List<Tarefa> tarefas;


    public string Nome { get; private set; }
    public int Idade { get; private set; }

    public int Id { get; private set; }

    public Usuario(string nome, int idade, int id)
    {

        tarefas = new List<Tarefa>();


        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("Nome não pode ser vazio!");
        }


        foreach (char caracteres in nome)
        {
            if (char.IsDigit(caracteres))
            {
                throw new ArgumentException("Nome não pode ter números ou caracteres especiais!");
            }
        }

        if (idade < 0)
        {
            throw new ArgumentException("A idade não pode ser menor que 0!");
        }

        Nome = nome;
        Idade = idade;
        Id = id;
    }

    public void AlterarNome(string novoNome)
    {

        if (string.IsNullOrWhiteSpace(novoNome))
        {
            throw new ArgumentException("Nome inválido!");
        }

        foreach (char caracteres in novoNome)
        {
            if (char.IsDigit(caracteres))
            {
                throw new ArgumentException("O nome não pode ter números ou caracteres especiais.");
            }
        }
        Nome = novoNome;
    }

    public void AlterarIdade(int novaIdade)
    {

        if (novaIdade < 0)
        {
            throw new ArgumentException("A idade não pode ser menor que 0");
        }

        Idade = novaIdade;
    }
}

class Tarefa
{
    public int Id { get; private set; }
    public string Titulo { get; private set; }
    public string Descricao { get; private set; }

    public bool Concluido { get; private set; }


    public Tarefa(int id, string titulo, string descricao)
    {

        if (string.IsNullOrWhiteSpace(titulo))
        {
            throw new ArgumentException("O titulo não pode ser vazio");
        }

        if (string.IsNullOrWhiteSpace(descricao))
        {
            throw new ArgumentException("A descrição não pode ser vazia!");

        }

        Id = id;
        Titulo = titulo;
        Descricao = descricao;
    }

    public void AlterarTitulo(string novoTitulo)
    {
        if (string.IsNullOrWhiteSpace(novoTitulo))
        {
            throw new ArgumentNullException("O título não pode ser nulo!");
        }

        Titulo = novoTitulo;

    }

    public void AlterarDescricao(string novaDescricao)
    {
        if (string.IsNullOrWhiteSpace(novaDescricao))
        {
            throw new ArgumentNullException("A descrição não pode ser nula!");
        }

        Descricao = novaDescricao;
    }

    public void Concluir()
    {
        Concluido = true;
    }

    public void EmConclusão()
    {
        Concluido = false;
    }
}




