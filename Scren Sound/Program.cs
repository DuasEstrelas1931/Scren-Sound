string mensgemDeBoasVindas = "Bem-vindo ao Scren Sound!";

void ExibirMensagemDeBoasVindas()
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
    Console.WriteLine("Digite 2 para mostrar todas as bndas");
    Console.WriteLine("Digite 3 para avalir uma banda");
    Console.WriteLine("Digite 4 para exibir a média de um banda");
    Console.WriteLine("Digite -1 para sair");

    Console.Write("\nEscolha uma opção: ");
    string opcaoEscolhida = Console.ReadLine()!;
    int opcao = int.Parse(opcaoEscolhida);
    
    switch (opcao)
    { 
        case 1:
            Console.WriteLine($"Você escolheu a opção {opcaoEscolhida}");
            break;
        case 2:
            Console.WriteLine($"Você escolheu a opção {opcaoEscolhida}");
            break;
        case 3:
            Console.WriteLine($"Você escolheu a opção {opcaoEscolhida}");
            break;                
        case 4:
            Console.WriteLine($"Você escolheu a opção {opcaoEscolhida}");
            break;
        case -1:               
            Console.WriteLine($"Você escolheu a opção {opcaoEscolhida}");
            break;
        default:
            Console.WriteLine("Opção inválida, tente novamente.");
            break;
    }
    
}

ExibirMensagemDeBoasVindas();
ExibirOpcoesDoMenu();