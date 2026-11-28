using System;
using System.Collections.Generic;
using UnityEngine;

namespace ITKamianets.Engine.Core
{
    /// <summary>
    /// Typed events between parts that should not know each other: the game core publishes
    /// <c>RoundEnded</c>, the HUD and audio subscribe. An event is any struct or class; its type
    /// is the channel.
    ///
    /// <code>
    /// public struct RoundEnded { public int Winner; }
    /// EngineEvents.Subscribe&lt;RoundEnded&gt;(OnRoundEnded);   // OnEnable
    /// EngineEvents.Unsubscribe&lt;RoundEnded&gt;(OnRoundEnded); // OnDisable
    /// EngineEvents.Publish(new RoundEnded { Winner = 1 });
    /// </code>
    ///
    /// Local to this process: it does not cross the network. Cleared when Play mode starts.
    /// </summary>
    public static class EngineEvents
    {
        private static readonly Dictionary<Type, Delegate> Handlers = new Dictionary<Type, Delegate>();
        // Each type's subscribers as an array, made once per change instead of once per publish.
        private static readonly Dictionary<Type, Delegate[]> Lists = new Dictionary<Type, Delegate[]>();

        public static void Subscribe<T>(Action<T> handler)
        {
            Handlers.TryGetValue(typeof(T), out var existing);
            Handlers[typeof(T)] = Delegate.Combine(existing, handler);
            Lists.Remove(typeof(T));
        }

        public static void Unsubscribe<T>(Action<T> handler)
        {
            if (!Handlers.TryGetValue(typeof(T), out var existing))
            {
                return;
            }

            var remaining = Delegate.Remove(existing, handler);
            Lists.Remove(typeof(T));
            if (remaining == null)
            {
                Handlers.Remove(typeof(T));
            }
            else
            {
                Handlers[typeof(T)] = remaining;
            }
        }

        /// <summary>
        /// Calls every subscriber. One failing subscriber is logged and does not stop the others.
        /// Subscribing or unsubscribing inside a handler takes effect from the next publish.
        /// </summary>
        public static void Publish<T>(T message)
        {
            if (!Handlers.TryGetValue(typeof(T), out var handlers))
            {
                return;
            }

            if (!Lists.TryGetValue(typeof(T), out var list))
            {
                list = handlers.GetInvocationList();
                Lists[typeof(T)] = list;
            }

            // The array is not changed by a subscribe inside a handler (that makes a new one), so this loop is safe.
            foreach (var handler in list)
            {
                try
                {
                    ((Action<T>)handler)(message);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            Handlers.Clear();
            Lists.Clear();
        }
    }
}
