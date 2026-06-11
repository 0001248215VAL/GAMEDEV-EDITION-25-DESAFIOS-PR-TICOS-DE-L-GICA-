// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

// Boas-vindas ao RPG
{
    Console.WriteLine("Digite seu nome do personagem: ");
    string nome = Console.ReadLine();
    Console.WriteLine($"Olá {nome}, sua jornada de 100 horas no mundo de C# começou. Boa sorte!");
}

// Pontuação Acumulada 

{ Console.WriteLine("Digite a pontuação da sua primeira missão: ");
  int pontuacao1 = Convert.ToInt32(Console.ReadLine());
  Console.WriteLine("Digite a pontuação da sua segunda missão: ");
  int pontuacao2 = Convert.ToInt32(Console.ReadLine());

  int pontuacaoTotal = pontuacao1 + pontuacao2 ;
  Console.WriteLine($" Seu score acumulado é: {pontuacaoTotal}");
}

// Loja de Poções (Merchant) 
{
    Console.Write("Preço da poção de cura (ouro): ");
    double preco = Convert.ToDouble(Console.ReadLine());

    Console.Write("Quantidade desejada: ");
    int qtd = Convert.ToInt32(Console.ReadLine());

    Console.WriteLine($"Total a pagar: {preco * qtd} moedas de ouro.");
}

// Dungeon Customizável 

{
    Console.WriteLine("Quantas salas (N) serão geradas para a próxima dungeon: ");
    int salas = Convert.ToInt32(Console.ReadLine());

    double somaDificuldade = 0;

    for (int i = 1; i <= salas; i++)
    {
        Console.Write($"Dificuldade da Sala {i} (1 a 100): ");
        somaDificuldade += Convert.ToDouble(Console.ReadLine());
    }

    double media = somaDificuldade / salas;
    Console.WriteLine($"A média de dificuldade geral do mapa é: {media}");
}

// Simulador de Drop Rate (Loot Box) 

{
    int lootComum = 0;
    int lootRaro = 0;

    for (int i = 1; i <= 10; i++)
    {
        Console.Write($"Raridade da {i}ª caixa (0 a 100): ");
        int raridade = Convert.ToInt32(Console.ReadLine());

        if (raridade < 50)
        {
            lootComum++;
        }
        else
        {
            lootRaro++;
        }
    }

    Console.WriteLine("\n--- Balanço do Inventário ---");
    Console.WriteLine($"Loot Comum: {lootComum}");
    Console.WriteLine($"Loot Raro: {lootRaro}");
}

// Recorde Absoluto de Pontos (High Score) 

{
    Console.WriteLine ();
    int maiorPontuacao = 0;
    int pontuacaoAtual = -1;

    Console.WriteLine("Digite as pontuações dos jogadores. (Digite 0 para encerrar)");

    while (pontuacaoAtual != 0)
    {
        Console.Write("Pontuação: ");
        pontuacaoAtual = Convert.ToInt32(Console.ReadLine());

        if (pontuacaoAtual > maiorPontuacao)
        {
            maiorPontuacao = pontuacaoAtual;
        }
    }
    Console.WriteLine($"\nA Captação foi encerrada. Maior pontuação registrada: {maiorPontuacao}");
}

// Gasto e Esvaziamento de Mana 
{
    int mana = 1000;

    while (mana > 0)
    {
        Console.WriteLine($" Mana Atual: {mana}");
        Console.Write("Quanto de mana o feitiço custou? ");
        int gasto = Convert.ToInt32(Console.ReadLine());

        mana -= gasto; 
    }

    Console.WriteLine("\nMana Esgotada! Recarregue.");
}

// Painel MVP (Most Valuable Player) 

{
    Console.WriteLine();

    int totalAbatesCla = 0;
    int maiorNumeroAbates = -1;
    string nomeMVP = "";

    for (int i = 1; i <= 5; i++)
    {
        Console.WriteLine($"Jogador {i}:");
        Console.Write("Nome: ");
        string nome = Console.ReadLine();

        Console.Write("Número de Abates (Kills): ");
        int abates = Convert.ToInt32(Console.ReadLine());

        totalAbatesCla += abates;

        if (abates > maiorNumeroAbates)
        {
            maiorNumeroAbates = abates;
            nomeMVP = nome;
        }
    }

    Console.WriteLine("\n--- RELATÓRIO DO ROUND ---");
    Console.WriteLine($"Somatório de Abates do Clã: {totalAbatesCla} Kills");
    Console.WriteLine($"MVP da Rodada: {nomeMVP} com {maiorNumeroAbates} eliminações!");
}

// Conversor de Coordenadas (Meters to Pixels) 

{
    Console.WriteLine();
    Console.Write("Posição do herói em metros: ");
    double metros = Convert.ToDouble(Console.ReadLine());
    double pixels = metros * 64; // 1 metro = 64 pixels
    Console.WriteLine($"A posição na tela é de {pixels} pixels.");
}

// Média de XP (Matchmaking) 

{
    Console.WriteLine();
    Console.Write("XP da Partida 1: ");
    int xp1 = Convert.ToInt32(Console.ReadLine());
    Console.Write("XP da Partida 2: ");
    int xp2 = Convert.ToInt32(Console.ReadLine());
    Console.Write("XP da Partida 3: ");
    int xp3 = Convert.ToInt32(Console.ReadLine());
    double media = (xp1 + xp2 + xp3) / 3.0;
    Console.WriteLine($"Média de XP das últimas partidas: {media}");
}

// Termômetro de Survival Game

{
    Console.WriteLine();
    Console.Write("Temperatura atual em graus Celsius: ");
    double celsius = Convert.ToDouble(Console.ReadLine());
    double fahrenheit = (celsius * 1.8) + 32;
    Console.WriteLine($"A temperatura para a build americana é: {fahrenheit}°F");
}

//  ID de Itens Relacionados
{
    Console.WriteLine();
    Console.Write("Digite o ID da Skin desejada: ");
    int id = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine($"Skin Antecessora: {id - 1}");
    Console.WriteLine($"Skin Sucessora: {id + 1}");
}
//  Alerta de HP Crítico

{
    Console.WriteLine();
    Console.Write("Qual o HP Máximo do guerreiro? ");
    double hpMax = Convert.ToDouble(Console.ReadLine());
    Console.Write("Qual o HP Atual? ");
    double hpAtual = Convert.ToDouble(Console.ReadLine());

    double porcentagem = (hpAtual / hpMax) * 100;

    if (porcentagem < 20)
    {
        Console.WriteLine("ALERTA: Vida Crítica! Use uma poção!");
    }
    else
    {
        Console.WriteLine("HP Estável.");
    }
}
// Classificação de Classificação Etária 

{
    Console.WriteLine();
    Console.Write("Qual a idade do jogador? ");
    int idade = Convert.ToInt32(Console.ReadLine());

    if (idade >= 18)
    {
        Console.WriteLine("Acesso ao chat de voz: Autorizado");
    }
    else
    {
        Console.WriteLine("Acesso ao chat de voz: Não Autorizado");
    }
}

// Confronto PvP 

{
    Console.WriteLine();
    Console.Write("Eliminações do Time Alpha: ");
    int alpha = Convert.ToInt32(Console.ReadLine());
    Console.Write("Eliminações do Time Omega: ");
    int omega = Convert.ToInt32(Console.ReadLine());

    if (alpha > omega)
    {
        Console.WriteLine("O grande vencedor é o Time Alpha!");
    }
    else if (omega > alpha)
    {
        Console.WriteLine("O grande vencedor é o Time Omega!");
    }
    else
    {
        Console.WriteLine("A partida terminou em Empate!");
    }
}

// Sistema de Facções Dinâmico 

{
    Console.WriteLine();
    Console.Write("Digite o seu ID de registro: ");
    int id = Convert.ToInt32(Console.ReadLine());

    if (id % 2 == 0)
    {
        Console.WriteLine("Facção designada: Magos do Alvorecer");
    }
    else
    {
        Console.WriteLine("Facção designada: Guerreiros da Noite");
    }
}

// Validação de Cheat Code

{
    Console.WriteLine();
    Console.Write("Username: ");
    string user = Console.ReadLine();
    Console.Write("Password: ");
    string pass = Console.ReadLine();

    if (user == "godmode" && pass == "666")
    {
        Console.WriteLine("Trapaça Ativada: Modo Imortal Habilitado");
    }
    else
    {
        Console.WriteLine("Código Inválido");
    }
}

//  Peso do Inventário de Carga 

{
    Console.WriteLine();
    Console.Write("Peso atual da mochila (kg): ");
    double peso = Convert.ToDouble(Console.ReadLine());

    if (peso > 50.0)
    {
        Console.WriteLine("Aviso: Sobrecarga de peso detectada! O personagem não consegue correr.");
    }
    else
    {
        Console.WriteLine("Peso dentro do limite. Você pode correr normalmente.");
    }
}

//  Ranking Competitivo por MMR

{
    Console.WriteLine();
    Console.Write("Digite sua pontuação de MMR: ");
    int mmr = Convert.ToInt32(Console.ReadLine());

    if (mmr < 1000)
    {
        Console.WriteLine("Classificação: Rank Bronze");
    }
    else if (mmr >= 1000 && mmr <= 2000)
    {
        Console.WriteLine("Classificação: Rank Prata");
    }
    else
    {
        Console.WriteLine("Classificação: Rank Ouro");
    }
}

// Spawner Sequencial de Inimigos
{
    Console.WriteLine();
    for (int i = 1; i <= 50; i++)
    {
        Console.WriteLine($"Inimigo #{i} gerado.");
    }
}
//  Eventos de Rounds Pares
{
    Console.WriteLine();
    Console.WriteLine("O escudo do Boss será ativado nos seguintes rounds:");
    for (int i = 2; i <= 100; i += 2)
    {
        Console.WriteLine($"Round {i}");
    }
}

// Contagem Regressiva do Round

{
    Console.WriteLine();
    for (int i = 10; i >= 0; i--)
    {
        Console.WriteLine(i);
    }
    Console.WriteLine("FIGHT! COMEÇOU O ROUND!");
}

// Farm Semanal Acumulado 

{
    Console.WriteLine();
    int totalMoedas = 0;

    for (int i = 1; i <= 7; i++)
    {
        Console.Write($"Moedas farmadas no Dia {i}: ");
        totalMoedas += Convert.ToInt32(Console.ReadLine());
    }
    Console.WriteLine($"\nMontante total arrecadado na semana: {totalMoedas} moedas.");
}

//  Multiplicador de Combo de Dano 
{
    Console.WriteLine();
    Console.Write("Qual o dano base do ataque do herói? ");
    double danoBase = Convert.ToDouble(Console.ReadLine());

    for (int i = 1; i <= 10; i++)
    {
        Console.WriteLine($"{i}x Acertos | Dano Total: {danoBase * i}");
    }
}

//  Quebrador de Baús (Tentativas)

{
    Console.WriteLine();
    string senha = "";

    while (senha != "ABRACADABRA")
    {
        Console.Write("Tente adivinhar a palavra-chave do baú lendário: ");
        senha = Console.ReadLine();

        if (senha != "ABRACADABRA")
        {
            Console.WriteLine("Incorreto! O baú permanece trancado.\n");
        }
    }
    Console.WriteLine("Baú destrancado! Você encontrou itens lendários!");
}
