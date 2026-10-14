using System;
using System.Threading.Tasks;

namespace OD_YoutubeMusic_plugin.services;

/// <summary>
/// Shares one fetch between all callers: concurrent callers await the same request,
/// and the result is reused until <paramref name="ttl"/> expires or <see cref="Invalidate"/> is called.
/// </summary>
public class CachedValue<T>(Func<Task<T>> fetch, TimeSpan ttl)
{
    private readonly object _lock = new();
    private Task<T>? _current;
    private DateTime _fetchedAt = DateTime.MinValue;

    public Task<T> Get()
    {
        lock (_lock)
        {
            if (_current != null && (!_current.IsCompleted || DateTime.UtcNow - _fetchedAt < ttl))
                return _current;

            _fetchedAt = DateTime.UtcNow;
            return _current = fetch();
        }
    }

    public void Invalidate()
    {
        lock (_lock)
        {
            // keep an in-flight request, it will be replaced on the next Get after it completes
            if (_current is { IsCompleted: true })
                _current = null;
            _fetchedAt = DateTime.MinValue;
        }
    }
}
