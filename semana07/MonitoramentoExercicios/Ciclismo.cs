using System;

public class Ciclismo : Atividade
{
    private double _velocidadeKmh;

    public Ciclismo(DateTime data, int duracaoMinutos, double velocidadeKmh)
        : base(data, duracaoMinutos)
    {
        if (velocidadeKmh <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(velocidadeKmh));
        }

        _velocidadeKmh = velocidadeKmh;
    }

    public override string ObterNome() => "Ciclismo";

    public override double ObterDistancia() => ObterVelocidade() * ObterDuracaoMinutos() / 60;

    public override double ObterVelocidade() => _velocidadeKmh;

    public override double ObterRitmo() => 60 / ObterVelocidade();
}
