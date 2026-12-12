namespace Provident.Foundations.WinForms.Controls;

internal sealed class DeferredActionQueue
{
    private readonly object _sync = new();
    private readonly Queue<Action> _targets = [];

    public void Enqueue(Action target)
    {
        ArgumentNullException.ThrowIfNull(target);

        lock (_sync)
        {
            _targets.Enqueue(target);
        }
    }

    public Action[] Drain()
    {
        lock (_sync)
        {
            Action[] targets = [.. _targets];
            _targets.Clear();
            return targets;
        }
    }

    public void Clear()
    {
        lock (_sync)
        {
            _targets.Clear();
        }
    }
}
