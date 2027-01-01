using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

#if NETSTANDARD2_1
namespace System.Runtime.CompilerServices
{
    internal static class IsExternalInit
    {
    }

    [AttributeUsage(AttributeTargets.Parameter, AllowMultiple = false, Inherited = false)]
    internal sealed class CallerArgumentExpressionAttribute : Attribute
    {
        public CallerArgumentExpressionAttribute(string parameterName) => ParameterName = parameterName;

        public string ParameterName { get; }
    }
}
#endif

namespace ThimbleAcres.Sim
{
    internal static class Guard
    {
        public static void NotNull([NotNull] object? argument, [CallerArgumentExpression(nameof(argument))] string? paramName = null)
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }
        }
    }

    internal sealed class SimplePriorityQueue<TElement, TPriority>
        where TPriority : IComparable<TPriority>
    {
        private readonly List<(TElement Element, TPriority Priority)> _heap = [];

        public int Count => _heap.Count;

        public void Clear() => _heap.Clear();

        public void Enqueue(TElement element, TPriority priority)
        {
            _heap.Add((element, priority));
            int i = _heap.Count - 1;
            while (i > 0)
            {
                int parent = (i - 1) >> 1;
                if (_heap[i].Priority.CompareTo(_heap[parent].Priority) >= 0)
                {
                    break;
                }

                (_heap[i], _heap[parent]) = (_heap[parent], _heap[i]);
                i = parent;
            }
        }

        public TElement Dequeue()
        {
            if (_heap.Count == 0)
            {
                throw new InvalidOperationException("The priority queue is empty.");
            }

            TElement top = _heap[0].Element;
            int last = _heap.Count - 1;
            _heap[0] = _heap[last];
            _heap.RemoveAt(last);

            int i = 0;
            int count = _heap.Count;
            while (true)
            {
                int left = (i << 1) + 1;
                if (left >= count)
                {
                    break;
                }

                int right = left + 1;
                int smallest = (right < count && _heap[right].Priority.CompareTo(_heap[left].Priority) < 0) ? right : left;
                if (_heap[i].Priority.CompareTo(_heap[smallest].Priority) <= 0)
                {
                    break;
                }

                (_heap[i], _heap[smallest]) = (_heap[smallest], _heap[i]);
                i = smallest;
            }

            return top;
        }
    }
}
