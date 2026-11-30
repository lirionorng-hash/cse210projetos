using System;

// CSE 210 — S06 — Programa de Metas Eternas
// CRIATIVIDADE ALÉM DOS REQUISITOS BÁSICOS:
// 1. Sistema de níveis (500 pontos por nível) e medalhas Bronze, Prata e Ouro.
// 2. Indicação dos pontos restantes para alcançar o próximo nível.
// 3. Prevenção de pontuação duplicada em metas simples/checklist já concluídas.
// 4. Salvamento robusto que conserva nomes com acentos e pontuação, e só troca
//    as metas atuais depois de validar todo o arquivo lido.

Console.OutputEncoding = System.Text.Encoding.UTF8;
GoalManager manager = new GoalManager();

while (true)
{
    Console.WriteLine("\n========== METAS ETERNAS ==========");
    manager.DisplayScore();
    Console.WriteLine("1. Criar uma nova meta");
    Console.WriteLine("2. Listar metas");
    Console.WriteLine("3. Registrar um evento");
    Console.WriteLine("4. Salvar metas");
    Console.WriteLine("5. Carregar metas");
    Console.WriteLine("6. Sair");
    Console.Write("Escolha uma opção: ");
    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.WriteLine("\nTipos: 1 - Simples | 2 - Eterna | 3 - Checklist");
            int type = ReadInt("Tipo de meta: ", 1);
            if (type > 3) { Console.WriteLine("Tipo inválido."); break; }
            string name = ReadText("Nome da meta: ");
            string description = ReadText("Descrição: ");
            int points = ReadInt("Pontos por conclusão/registro: ", 1);
            Goal goal;
            if (type == 1)
                goal = new SimpleGoal(name, description, points);
            else if (type == 2)
                goal = new EternalGoal(name, description, points);
            else
            {
                int target = ReadInt("Número de vezes necessárias: ", 1);
                int bonus = ReadInt("Pontos de bônus ao concluir: ", 0);
                goal = new ChecklistGoal(name, description, points, target, bonus);
            }
            manager.AddGoal(goal);
            Console.WriteLine("Meta criada com sucesso!");
            break;
        case "2":
            manager.ListGoals();
            break;
        case "3":
            manager.ListGoals();
            if (manager.GetGoalCount() == 0) break;
            int number = ReadInt("Número da meta que você realizou: ", 1);
            if (!manager.RecordGoal(number)) Console.WriteLine("Número de meta inválido.");
            break;
        case "4":
        case "5":
            string fileName = ReadText("Nome do arquivo (ex.: metas.txt): ");
            try
            {
                if (choice == "4")
                {
                    manager.SaveGoals(fileName);
                    Console.WriteLine("Metas e pontuação salvas com sucesso!");
                }
                else
                {
                    manager.LoadGoals(fileName);
                    Console.WriteLine("Metas e pontuação carregadas com sucesso!");
                    manager.DisplayScore();
                }
            }
            catch (Exception error) when (error is System.IO.IOException or
                UnauthorizedAccessException or FormatException or ArgumentException or OverflowException)
            {
                Console.WriteLine($"Não foi possível {(choice == "4" ? "salvar" : "carregar")}: {error.Message}");
            }
            break;
        case "6":
            Console.WriteLine("Até a próxima! Continue progredindo em suas metas.");
            return;
        default:
            Console.WriteLine("Opção inválida. Escolha um número de 1 a 6.");
            break;
    }
}

static string ReadText(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? value = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(value)) return value.Trim();
        Console.WriteLine("Digite um texto válido.");
    }
}

static int ReadInt(string prompt, int minimum)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int number) && number >= minimum)
            return number;
        Console.WriteLine($"Digite um número inteiro maior ou igual a {minimum}.");
    }
}
