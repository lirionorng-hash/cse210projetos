using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public sealed class GoalManager
{
    private List<Goal> _goals = new();
    private int _score;

    public int GetScore() => _score;
    public int GetGoalCount() => _goals.Count;

    public void AddGoal(Goal goal) => _goals.Add(goal);

    public void DisplayScore()
    {
        Console.WriteLine($"\nSua pontuação atual: {_score} pontos");
        // CRIATIVIDADE: gamificação extra — níveis e medalhas baseados na pontuação.
        // O programa mostra o nível atual e quantos pontos faltam para o próximo.
        int level = _score / 500 + 1;
        int nextLevel = level * 500;
        string medal = level >= 5 ? "Ouro" : level >= 3 ? "Prata" : "Bronze";
        Console.WriteLine($"Nível {level} | Medalha {medal} | Faltam {nextLevel - _score} pontos para o próximo nível.");
    }

    public void ListGoals()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("\nAinda não existem metas cadastradas.");
            return;
        }
        Console.WriteLine("\nSuas metas:");
        for (int i = 0; i < _goals.Count; i++)
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
    }

    public bool RecordGoal(int number)
    {
        if (number < 1 || number > _goals.Count) return false;
        Goal goal = _goals[number - 1];
        if (goal.IsComplete())
        {
            Console.WriteLine("Esta meta já está concluída. Não são concedidos pontos duplicados.");
            return true;
        }
        int earned = goal.RecordEvent();
        _score = checked(_score + earned);
        Console.WriteLine($"Parabéns! Você ganhou {earned} pontos.");
        DisplayScore();
        return true;
    }

    public void SaveGoals(string fileName)
    {
        var lines = new List<string> { "METAS-ETERNAS-v1", _score.ToString() };
        lines.AddRange(_goals.Select(goal => goal.GetStringRepresentation()));
        File.WriteAllLines(fileName, lines);
    }

    public void LoadGoals(string fileName)
    {
        string[] lines = File.ReadAllLines(fileName);
        if (lines.Length < 2 || lines[0] != "METAS-ETERNAS-v1")
            throw new FormatException("Formato de arquivo não reconhecido.");
        int loadedScore = int.Parse(lines[1]);
        if (loadedScore < 0) throw new FormatException("Pontuação inválida.");
        var loadedGoals = new List<Goal>();
        for (int i = 2; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;
            string[] parts = lines[i].Split('|');
            if (parts.Length < 5) throw new FormatException($"Registro inválido na linha {i + 1}.");
            string name = Goal.Decode(parts[1]);
            string description = Goal.Decode(parts[2]);
            int points = int.Parse(parts[3]);
            Goal goal = parts[0] switch
            {
                "SimpleGoal" when parts.Length == 5 =>
                    new SimpleGoal(name, description, points, bool.Parse(parts[4])),
                "EternalGoal" when parts.Length == 5 =>
                    new EternalGoal(name, description, points, int.Parse(parts[4])),
                "ChecklistGoal" when parts.Length == 7 =>
                    new ChecklistGoal(name, description, points, int.Parse(parts[4]), int.Parse(parts[5]), int.Parse(parts[6])),
                _ => throw new FormatException($"Tipo de meta inválido na linha {i + 1}.")
            };
            loadedGoals.Add(goal);
        }
        // Só substitui o estado atual depois que o arquivo inteiro for validado.
        _goals = loadedGoals;
        _score = loadedScore;
    }
}
