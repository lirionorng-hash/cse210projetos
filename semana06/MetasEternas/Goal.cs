using System;
using System.Text;

public abstract class Goal
{
    private readonly string _name;
    private readonly string _description;
    private readonly int _points;

    protected Goal(string name, string description, int points)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("O nome não pode estar vazio.");
        if (points <= 0) throw new ArgumentOutOfRangeException(nameof(points));
        _name = name.Trim();
        _description = description.Trim();
        _points = points;
    }

    public string GetName() => _name;
    public string GetDescription() => _description;
    public int GetPoints() => _points;
    public abstract bool IsComplete();
    public abstract int RecordEvent();
    public abstract string GetDetailsString();
    public abstract string GetStringRepresentation();

    protected string GetBaseRepresentation() =>
        $"{Encode(_name)}|{Encode(_description)}|{_points}";

    protected static string Encode(string text) =>
        Convert.ToBase64String(Encoding.UTF8.GetBytes(text));

    public static string Decode(string text) =>
        Encoding.UTF8.GetString(Convert.FromBase64String(text));
}
