using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // As três atividades são guardadas na MESMA lista da classe base.
        // O método ObterResumo() usa os métodos sobrescritos de cada modalidade.
        List<Atividade> atividades = new List<Atividade>
        {
            new Corrida(new DateTime(2026, 12, 1), 30, 4.8),
            new Ciclismo(new DateTime(2026, 12, 2), 45, 20.0),
            new Natacao(new DateTime(2026, 12, 3), 30, 40)
        };

        Console.WriteLine("MONITORAMENTO DE EXERCÍCIOS - CSE 210 / S07");
        Console.WriteLine();

        foreach (Atividade atividade in atividades)
        {
            Console.WriteLine(atividade.ObterResumo());
        }
    }
}
