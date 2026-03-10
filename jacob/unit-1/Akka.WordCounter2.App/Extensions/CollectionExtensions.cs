using System.Collections.Immutable;

namespace Akka.WordCounter2.App.Extensions
{
    internal static class CollectionExtensions
    {
        internal static IImmutableDictionary<string, int> Merge(this IEnumerable<IImmutableDictionary<string, int>> counts)
        {
            var mergedCounts = counts.Aggregate(ImmutableDictionary<string, int>.Empty,
                (acc, next) =>
                {
                    foreach (var (word, count) in next)
                    {
                        acc = acc.SetItem(word, acc.GetValueOrDefault(word, 0) + count);
                    }

                    return acc;
                });
            return mergedCounts;
        }
    }
}
