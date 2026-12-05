public class ChecklistGoal : Goal
{
    private int _bonus;
    private int _target;
    private int _completedCount;

    public ChecklistGoal(
        string name,
        string description,
        int points,
        int bonus,
        int target,
        int completedCount = 0)
        : base(name, description, points)
    {
        _bonus = bonus;
        _target = target;
        _completedCount = completedCount;
    }

    public override int RecordEvent()
    {
        if (_completedCount < _target)
        {
            _completedCount++;

            if (_completedCount == _target)
            {
                return GetPoints() + _bonus;
            }

            return GetPoints();
        }

        return 0;
    }

    public override bool IsComplete()
    {
        return _completedCount >= _target;
    }

    public override string GetDetailsString()
    {
        string check = IsComplete() ? "X" : " ";

        return $"[{check}] {GetName()} ({GetDescription()}) -- Currently completed: {_completedCount}/{_target}";
    }

    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal:{GetName()},{GetDescription()},{GetPoints()},{_bonus},{_target},{_completedCount}";
    }
}