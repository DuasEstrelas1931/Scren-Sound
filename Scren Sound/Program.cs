string mensgemDeBoasVindas = "Bem-vindo ao Scren Sound!";
//List<string> bandasRegistradas = new List<string> {"Xande Harmonia","Bell Marques" };
Dictionary<string, List<int>> bandasRegistradas = new Dictionary<string, List<int>>();
bandasRegistradas.Add("Xande Harmonia", new List<int> { 5, 4, 5 });
bandasRegistradas.Add("Bell Marques", new List<int> ());
void ExibirLogo()
{      
    Console.WriteLine(@"
░██████╗░█████╗░██████╗░███████╗███╗░░██╗  ░██████╗░█████╗░██╗░░░██╗███╗░░██╗██████╗░
██╔════╝██╔══██╗██╔══██╗██╔════╝████╗░██║  ██╔════╝██╔══██╗██║░░░██║████╗░██║██╔══██╗
╚█████╗░██║░░╚═╝██████╔╝█████╗░░██╔██╗██║  ╚█████╗░██║░░██║██║░░░██║██╔██╗██║██║░░██║
░╚═══██╗██║░░██╗██╔══██╗██╔══╝░░██║╚████║  ░╚═══██╗██║░░██║██║░░░██║██║╚████║██║░░██║
██████╔╝╚█████╔╝██║░░██║███████╗██║░╚███║  ██████╔╝╚█████╔╝╚██████╔╝██║░╚███║██████╔╝
╚═════╝░░╚════╝░╚═╝░░╚═╝╚══════╝╚═╝░░╚══╝  ╚═════╝░░╚════╝░░╚═════╝░╚═╝░░╚══╝╚═════╝░   ");
    Console.WriteLine(mensgemDeBoasVindas);  
}

void ExibirOpcoesDoMenu()
{    
    
    Console.WriteLine("\nDigite 1 para registrar uma banda");
    Console.WriteLine("Digite 2 para mostrar todas as bandas");
    Console.WriteLine("Digite 3 para avalir uma banda");
    Console.WriteLine("Digite 4 para exibir a média de um banda");
    Console.WriteLine("Digite -1 para sair");

    Console.Write("\nEscolha uma opção: ");
    string opcaoEscolhida = Console.ReadLine()!;
    int opcao = int.Parse(opcaoEscolhida);
    
    switch (opcao)
    { 
        case 1:
            RegistrarBanda();
            break;
        case 2:
            MostrarBandasRegistradas();
            break;
        case 3:
            AvaliarUmaBanda();
            break;                
        case 4:
            ExibirMedia();
            break;
        case -1:               
            Console.WriteLine($"Você escolheu a opção {opcaoEscolhida}");
            break;
        default:
            Console.WriteLine("Opção inválida, tente novamente.");
            break;
    }
    
}

void RegistrarBanda()
{
    Console.Clear();
    ExibirTituloDaSecao("Bandas registradas.");
    Console.WriteLine("Registrar uma banda");
    Console.Write("Digite o nome da banda que deseja registrar: ");
    string nomeDaBanda = Console.ReadLine()!;
    bandasRegistradas.Add(nomeDaBanda, new List<int>());
    Console.WriteLine($"A banda {nomeDaBanda} foi registrada com sucesso!");
    Thread.Sleep(2000);
    Console.Clear();
    ExibirOpcoesDoMenu();
}
void MostrarBandasRegistradas()
{
    Console.Clear();
    ExibirTituloDaSecao("Exibindo todas as bandas registradas.");
    Console.WriteLine("Bandas registradas:\n");
    foreach (string banda in bandasRegistradas.Keys)
    {
        Console.WriteLine($"Banda: {banda}");
    }
    Console.WriteLine("\nPressione qualquer tecla para voltar ao menu.");
    Console.ReadKey();
    Console.Clear();
    ExibirOpcoesDoMenu();
}
void ExibirTituloDaSecao(string titulo)
{
    int quantidadeDeLetras = titulo.Length;
    string linha = new string('=', quantidadeDeLetras);
    Console.WriteLine(linha);
    Console.WriteLine(titulo);
    Console.WriteLine(linha + "\n");
}
void AvaliarUmaBanda()
{
    Console.Clear();
    ExibirTituloDaSecao("Avaliar uma banda.");
    Console.WriteLine("Avaliar uma banda");
    Console.Write("Digite o nome da banda que deseja avaliar: ");
    string nomeDaBanda = Console.ReadLine()!;
    if (bandasRegistradas.ContainsKey(nomeDaBanda))
    {
        Console.Write($"Qual nota você daria para a banda {nomeDaBanda}? (0 a 10): ");
        int nota = int.Parse(Console.ReadLine()!);
        bandasRegistradas[nomeDaBanda].Add(nota);
        Console.WriteLine($"\nAgradecemos por avaliar a banda {nomeDaBanda} com a nota {nota}!");
        Thread.Sleep(4000);
        Console.Clear();
        ExibirOpcoesDoMenu();
    }
    else
    {
        Console.WriteLine($"A banda {nomeDaBanda} não está registrada. Por favor, registre a banda antes de avaliá-la.");
        Console.WriteLine("\nPressione qualquer tecla para voltar ao menu.");
        Console.ReadKey();
        Console.Clear();
        ExibirOpcoesDoMenu();
    }
    
}
void ExibirMedia()
{
    Console.Clear();
    ExibirTituloDaSecao("Exibir média da banda");
    Console.WriteLine("Digite o nome da banda que deseja exibir a média:");
    string nomeDaBanda = Console.ReadLine()!;
    if (bandasRegistradas.ContainsKey(nomeDaBanda))
    {
        List<int> notas = bandasRegistradas[nomeDaBanda];
        Console.WriteLine($"\nA média da banda {nomeDaBanda} é {notas.Average()}");
        Console.WriteLine("Digite uma tecla para votar ao menu principal");
        Console.ReadLine();
        Console.Clear();
        ExibirOpcoesDoMenu();

    }
    else
    {
        Console.WriteLine($"\nA banda {nomeDaBanda} não está registrada. Por favor, registre a banda antes de avaliá-la.");
        Console.WriteLine("Pressione qualquer tecla para voltar ao menu.");
        Console.ReadKey();
        Console.Clear();
        ExibirOpcoesDoMenu();
    }

}

ExibirLogo();
ExibirOpcoesDoMenu();