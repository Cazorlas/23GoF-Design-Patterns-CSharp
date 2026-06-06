namespace InterpreterSample;

public class Context
{
    private readonly Dictionary<string, int> _variables = new();

    public void Assign(string name, int value)
    {
        _variables[name] = value;
    }

    public int GetValue(string name)
    {
        if (_variables.TryGetValue(name, out var value))
        {
            return value;
        }

        throw new InvalidOperationException($"Variable '{name}' was not assigned.");
    }
}
