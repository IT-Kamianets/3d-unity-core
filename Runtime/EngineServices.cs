using System;
using System.Collections.Generic;
using UnityEngine;

namespace ITKamianets.Engine.Core
{
    /// <summary>
    /// A small registry of replaceable services, one instance per type. Packages use a default
    /// when nothing is registered (e.g. PlayerPrefs for <see cref="IEngineStorage"/>), so a game
    /// only registers what it wants to change: a cloud storage, a test double.
    ///
    /// Cleared when Play mode starts, so nothing leaks between sessions with fast Enter Play Mode.
    /// </summary>
    public static class EngineServices
    {
        private static readonly Dictionary<Type, object> Services = new Dictionary<Type, object>();

        /// <summary>Registers or replaces the service for <typeparamref name="T"/>.</summary>
        public static void Set<T>(T service) where T : class
        {
            if (service == null)
            {
                Services.Remove(typeof(T));
            }
            else
            {
                Services[typeof(T)] = service;
            }
        }

        public static T Get<T>() where T : class
        {
            if (TryGet<T>(out var service))
            {
                return service;
            }

            throw new InvalidOperationException($"No {typeof(T).Name} is registered in EngineServices.");
        }

        public static bool TryGet<T>(out T service) where T : class
        {
            if (Services.TryGetValue(typeof(T), out var value))
            {
                service = (T)value;
                return true;
            }

            service = null;
            return false;
        }

        public static void Remove<T>() where T : class
        {
            Services.Remove(typeof(T));
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            Services.Clear();
        }
    }
}
