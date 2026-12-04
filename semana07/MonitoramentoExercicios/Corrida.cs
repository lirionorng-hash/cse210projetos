using System;

public class Corrida : Atividade
{
    private double _distanciaKm;

    public Corrida(DateTime data, int duracaoMinutos, double distanciaKm)
        : base(data, duracaoMinutos)
    {
        if (distanciaKm <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(distanciaKm));
        }

        _distanciaKm = distanciaKm;
    }

    public override string ObterNome() => "Corrida";

    public override double ObterDistancia() => _distanciaKm;

    public override double ObterVelocidade() => ObterDistancia() / ObterDuracaoMinutos() * 60;

    public override double ObterRitmo() => ObterDuracaoMinutos() / ObterDistancia();
}
