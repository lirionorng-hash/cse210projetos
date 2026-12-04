using System;
using System.Globalization;

// Classe base: contém somente os dados que todas as atividades possuem.
public abstract class Atividade
{
    private DateTime _data;
    private int _duracaoMinutos;

    protected Atividade(DateTime data, int duracaoMinutos)
    {
        if (duracaoMinutos <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(duracaoMinutos), "A duração deve ser maior que zero.");
        }

        _data = data;
        _duracaoMinutos = duracaoMinutos;
    }

    protected int ObterDuracaoMinutos()
    {
        return _duracaoMinutos;
    }

    // Cada modalidade calcula estas informações de sua própria maneira.
    public abstract double ObterDistancia();
    public abstract double ObterVelocidade();
    public abstract double ObterRitmo();
    public abstract string ObterNome();

    // Este método é compartilhado, sem precisar ser repetido nas classes filhas.
    public string ObterResumo()
    {
        CultureInfo cultura = CultureInfo.GetCultureInfo("pt-BR");
        string dataFormatada = _data.ToString("dd MMM yyyy", cultura);
        string distancia = ObterDistancia().ToString("0.0", cultura);
        string velocidade = ObterVelocidade().ToString("0.0", cultura);
        string ritmo = ObterRitmo().ToString("0.00", cultura);

        return $"{dataFormatada} {ObterNome()} ({_duracaoMinutos} min) - " +
               $"Distância: {distancia} km, Velocidade: {velocidade} km/h, Ritmo: {ritmo} min/km";
    }
}
