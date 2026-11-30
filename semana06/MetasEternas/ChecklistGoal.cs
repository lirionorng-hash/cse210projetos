using System;

public sealed class ChecklistGoal : Goal
{
    private readonly int _target;
    private readonly int _bonus;
    private int _amountCompleted;

    public ChecklistGoal(string name, string description, int points, int target, int bonus, int amountCompleted = 0)
        : base(name, description, points)
    {
        if (target <= 0 || bonus < 0 || amountCompleted < 0 || amountCompleted > target)
            throw new ArgumentOutOfRangeException(nameof(target), "Valores de checklist inválidos.");
        _target = target;
        _bonus = bonus;
        _amountCompleted = amountCompleted;
    }

    public override bool IsComplete() => _amountCompleted >= _target;

    public override int RecordEvent()
    {
        if (IsComplete()) return 0;
        _amountCompleted++;
        return GetPoints() + (IsComplete() ? _bonus : 0);
    }

    public override string GetDetailsString() =>
        $"[{(IsComplete() ? "X" : " ")}] {GetName()} ({GetDescription()}) — Concluída {_amountCompleted}/{_target} vezes";

    public override string GetStringRepresentation() =>
        $"ChecklistGoal|{GetBaseRepresentation()}|{_target}|{_bonus}|{_amountCompleted}";
}
