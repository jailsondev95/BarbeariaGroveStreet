string mensagemDeBoasVindas = "Bem-vindo à Barbearia Grove Street!";

Dictionary<int, string> cortes = new Dictionary<int, string>()
{
    {1, "Corte Simples - R$ 30,00"},
    {2, "Corte Degradê - R$ 50,00"},
    {3, "Corte + Penteado - R$ 90,00"},
    {4, "Corte Simples + Barba - R$ 50,00"},
    {5, "Corte + Barba - R$ 70,00"},
    {6, "Barba Simples - R$ 25,00"}
};
List<string> agendamentos = new List<string>()
{
    "25/11/2025 - 09:00",
    "25/11/2025 - 15:00",
    "26/11/2025 - 10:00",
    "26/11/2025 - 16:00",
    "27/11/2025 - 11:00",
    "27/11/2025 - 17:00",
    "28/11/2025 - 16:00",
    "28/11/2025 - 12:00",
    "29/11/2025 - 18:00",
};
List<string> opcoesDePagamento = new List<string>()
{
    "1. Dinheiro",
    "2. Cartão de Crédito",
    "3. Cartão de Débito",
    "4. Pix"
};


void ExibirLogo()
{
    Console.WriteLine(@"
█▀▀ █▀█ █▀█ █░█ █▀▀   █▀ ▀█▀ █▀█ █▀▀ █▀▀ ▀█▀   █▄▄ ▄▀█ █▀█ █▄▄ █▀▀ █▀█
█▄█ █▀▄ █▄█ ▀▄▀ ██▄   ▄█ ░█░ █▀▄ ██▄ ██▄ ░█░   █▄█ █▀█ █▀▄ █▄█ ██▄ █▀▄");
    Console.WriteLine("\n" + mensagemDeBoasVindas);
}

void Menu()
{
    while (true)
    {
        Console.Clear();
        ExibirLogo();
        Console.WriteLine("\n1. Selecionar um corte de cabelo");
        Console.WriteLine("2. Agendar dia e horário de atendimento");
        Console.WriteLine("3. Opções de pagamento");
        Console.WriteLine("4. avaliar corte");
        Console.WriteLine("0. Sair");
        Console.Write("\nEscolha uma opção: ");

        if (!int.TryParse(Console.ReadLine(), out int opcao))
        {
            Console.WriteLine("Entrada inválida! Digite um número.");
            Thread.Sleep(1500);
            continue;
        }

        switch (opcao)
        {
            case 1:
                EscolherCorte();
                break;
            case 2:
                Agendamentos();
                break;
            case 3:
                OpcaoDePagamento();
                break;
            case 4:
                AvaliarCorte();
                break;
            case 0:
                Console.WriteLine("\n=== A Barbearia Grove Street agradece o seu contato, Até logo! ===");
                return;
            default:
                Console.WriteLine("\nOpção ainda não implementada.");
                Thread.Sleep(2000);
                break;
        }
    }
}

void EscolherCorte()
{
    Console.Clear();
    Console.WriteLine(@"
█▀█ █▀█ █▀▀ █▀█ █▀▀ █▀   █▀▄ █▀▀   █▀▀ █▀█ █▀█ ▀█▀ █▀▀ █▀
█▄█ █▀▀ █▄▄ █▄█ ██▄ ▄█   █▄▀ ██▄   █▄▄ █▄█ █▀▄ ░█░ ██▄ ▄█");

    Console.WriteLine("\nEscolha o corte:\n");

    foreach (var corte in cortes)
        Console.WriteLine($"{corte.Key}. {corte.Value}");

    Console.Write("\nDigite o número do corte: ");

    if (int.TryParse(Console.ReadLine(), out int escolha) && cortes.ContainsKey(escolha))
    {
        Console.WriteLine($"\nVocê escolheu: {cortes[escolha]}");
    }
    else
    {
        Console.WriteLine("\nOpção inválida!");
    }

    Console.Write("\nPressione ENTER para voltar ao menu...");
    Console.ReadLine();
}
void Agendamentos()
{
    Console.Clear();

    Console.WriteLine(@"
▄▀█ █▀▀ █▀▀ █▄░█ █▀▄ ▄▀█ █▀▄▀█ █▀▀ █▄░█ ▀█▀ █▀█ █▀
█▀█ █▄█ ██▄ █░▀█ █▄▀ █▀█ █░▀░█ ██▄ █░▀█ ░█░ █▄█ ▄█");

    Console.WriteLine("\nEscolha um dia e horário para agendar:\n");

    // Verifica se existem agendamentos cadastrados
    if (agendamentos.Count == 0)
    {
        Console.WriteLine("Nenhum horário disponível para agendar.");
        Console.Write("\nPressione ENTER para voltar ao menu...");
        Console.ReadLine();
        return;


    }

    // Lista os agendamentos
    for (int i = 0; i < agendamentos.Count; i++)
        Console.WriteLine($"{i + 1}. {agendamentos[i]}");

    Console.Write("\nDigite o número do agendamento: ");
    string entrada = Console.ReadLine()!;

    // Validação robusta
    if (!int.TryParse(entrada, out int escolha))
    {
        Console.WriteLine("\nEntrada inválida! Digite apenas números.");
    }
    else if (escolha < 1 || escolha > agendamentos.Count)
    {
        Console.WriteLine("\nNúmero fora da lista!");
    }
    else
    {
        string horarioEscolhido = agendamentos[escolha - 1];
        Console.WriteLine($"\nVocê agendou para: {horarioEscolhido}");
    }

    Console.Write("\nPressione ENTER para voltar ao menu...");
    Console.ReadLine();
}
void OpcaoDePagamento()
{
    Console.Clear();
    Console.WriteLine(@"
█▀█ █▀█ █▀▀ █▀█ █▀▀ █▀   █▀▄ █▀▀   █▀█ ▄▀█ █▀▀ ▄▀█ █▀▄▀█ █▀▀ █▄░█ ▀█▀ █▀█
█▄█ █▀▀ █▄▄ █▄█ ██▄ ▄█   █▄▀ ██▄   █▀▀ █▀█ █▄█ █▀█ █░▀░█ ██▄ █░▀█ ░█░ █▄█");

    Console.WriteLine("\nEscolha uma opção de pagamento:\n");

    foreach (var opcao in opcoesDePagamento)
        Console.WriteLine(opcao);
    Console.Write("\nDigite o número da opção: ");
    string entrada = Console.ReadLine()!;
    if (int.TryParse(entrada, out int escolha) && escolha >= 1 && escolha <= opcoesDePagamento.Count)
    {
        Console.WriteLine($"\nVocê escolheu o pagamento em {opcoesDePagamento[escolha - 1].Substring(3)}");
    }
    else
    {
        Console.WriteLine("\nOpção inválida!");
    }
    Console.Write("\nPressione ENTER para voltar ao menu...");
    Console.ReadLine();

}

void AvaliarCorte()
{
    Console.Clear();
    Console.WriteLine(@"
▄▀█ █░█ ▄▀█ █░░ █ ▄▀█ █▀█   █▀▀ █▀█ █▀█ ▀█▀ █▀▀
█▀█ ▀▄▀ █▀█ █▄▄ █ █▀█ █▀▄   █▄▄ █▄█ █▀▄ ░█░ ██▄");

    Console.WriteLine("\nDigite o corte que deseja avaliar:\n");

    // Lista os cortes
    foreach (var corte in cortes)
        Console.WriteLine($"{corte.Key}. {corte.Value}");

    Console.Write("\nNúmero do corte: ");
    string entradaCorte = Console.ReadLine()!;

    // Verifica se o corte existe
    if (!int.TryParse(entradaCorte, out int numeroCorte) || !cortes.ContainsKey(numeroCorte))
    {
        Console.WriteLine("\nNúmero de corte inválido!");
        Console.Write("\nPressione ENTER para voltar ao menu...");
        Console.ReadLine();
        return;
    }

    string nomeDoCorte = cortes[numeroCorte];

    Console.Write("\nDe 1 a 5, qual a sua avaliação para o corte escolhido? ");
    string entradaAvaliacao = Console.ReadLine()!;

    if (int.TryParse(entradaAvaliacao, out int avaliacao) && avaliacao >= 1 && avaliacao <= 5)
    {
        Console.WriteLine($"\nObrigado! Você avaliou o corte {nomeDoCorte} com {avaliacao} estrelas (*)!");
    }
    else
    {
        Console.WriteLine("\nAvaliação inválida! Digite um número entre 1 e 5.");
    }

    Console.Write("\nPressione ENTER para voltar ao menu...");
    Console.ReadLine();
}




Menu();


