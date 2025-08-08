using System;
using System.Diagnostics.Tracing;

namespace Blazor.Services;

public class Counterable(int initialCount = 0)
{
    public int Counter { get; set; } = initialCount;

    public void IncrementCounter()
    {
        Counter += 1;
    }

    public void DecrementCounter()
    {
        if (Counter > 0)
        {
            Counter -= 1;
        }
    }

    public void Reset()
    {
        Counter = 0;

    }
}
