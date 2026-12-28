using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Nostravector
{
    /// <summary>
    /// A few threads of our own for long work that nobody waits for, like the pictures of far worlds. They give way to everything else, so the
    /// game does not stand still while they paint, and there are never as many of them as the computer has cores.
    /// </summary>
    public sealed class Quietly : TaskScheduler
    {
        public static readonly Quietly Own = new Quietly();
        static readonly int Hands = Math.Max(1, Math.Min(4, Environment.ProcessorCount / 3));
        public override int MaximumConcurrencyLevel => Hands;

        readonly BlockingCollection<Task> waiting = new BlockingCollection<Task>();
        int begun;

        void Begin()
        {
            if (Interlocked.Exchange(ref begun, 1) != 0) return;
            for (int i = 0; i < Hands; i++)
                new System.Threading.Thread(() => { mine = true; foreach (var t in waiting.GetConsumingEnumerable()) TryExecuteTask(t); }) { IsBackground = true, Priority = System.Threading.ThreadPriority.Lowest, Name = "Quietly " + i }.Start();
        }
        [ThreadStatic] static bool mine;

        protected override void QueueTask(Task task) { Begin(); waiting.Add(task); }
        protected override bool TryExecuteTaskInline(Task task, bool queued) => mine && !queued && TryExecuteTask(task);
        protected override IEnumerable<Task> GetScheduledTasks() => waiting.ToArray();

        public static Task<T> Run<T>(Func<T> work, CancellationToken stop) => Task.Factory.StartNew(work, stop, TaskCreationOptions.None, Own);
        /// <summary>Every row of something, by as many of them as are free.</summary>
        public static void Rows(int count, CancellationToken stop, Action<int> row) =>
            Parallel.For(0, count, new ParallelOptions { TaskScheduler = Own, MaxDegreeOfParallelism = Hands, CancellationToken = stop }, row);
    }
}
