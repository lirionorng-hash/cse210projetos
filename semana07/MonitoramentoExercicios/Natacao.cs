using System;

public class Natacao : Atividade
{
    private int _numeroVoltas;
    private const double MetrosPorVolta = 50;

    public Natacao(DateTime data, int duracaoMinutos, int numeroVoltas)
        : base(data, duracaoMinutos)
    {
        if (numeroVoltas <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(numeroVoltas));
        }

        _numeroVoltas = numeroVoltas;
    }

    public override string ObterNome() => "Natação";

    public override double ObterDistancia() => _numeroVoltas * MetrosPorVolta / 1000;

    public override double ObterVelocidade() => ObterDistancia() / ObterDuracaoMinutos() * 60;

    public override double ObterRitmo() => ObterDuracaoMinutos() / ObterDistancia();
}
