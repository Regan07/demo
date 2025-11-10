using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Reflection;

namespace Avalia.Urdal.DAL.Infrastructure
{
    /// <summary>
    /// Caches reflection metadata to avoid repeated allocations of Reflection.RuntimePropertyInfo and lookups.
    /// Thread-safe and app-wide.
    /// </summary>
    public static class TypeMetadataCache
    {
        private static readonly ConcurrentDictionary<Type, PropertyInfo[]> _propertiesCache = new();
        private static readonly ConcurrentDictionary<Type, IReadOnlyDictionary<string, PropertyInfo>> _propMapInsensitiveCache = new();

        /// <summary>
        /// Get cached public instance properties for a type.
        /// </summary>
        public static PropertyInfo[] GetProperties(Type type)
        {
            if (type == null) throw new ArgumentNullException(nameof(type));
            return _propertiesCache.GetOrAdd(type, t => t.GetProperties(BindingFlags.Instance | BindingFlags.Public));
        }

        /// <summary>
        /// Get a cached case-insensitive map from property name to PropertyInfo for the type.
        /// </summary>
        public static IReadOnlyDictionary<string, PropertyInfo> GetPropertyMapInsensitive(Type type)
        {
            if (type == null) throw new ArgumentNullException(nameof(type));
            return _propMapInsensitiveCache.GetOrAdd(type, BuildInsensitiveMap);
        }

        /// <summary>
        /// Try get a property by name (case-insensitive) from cache.
        /// </summary>
        public static bool TryGetPropertyInsensitive(Type type, string name, out PropertyInfo propertyInfo)
        {
            propertyInfo = null;
            if (type == null || string.IsNullOrEmpty(name)) return false;
            var map = GetPropertyMapInsensitive(type);
            return map.TryGetValue(name, out propertyInfo);
        }

        private static IReadOnlyDictionary<string, PropertyInfo> BuildInsensitiveMap(Type type)
        {
            var comparer = StringComparer.OrdinalIgnoreCase;
            var dict = new Dictionary<string, PropertyInfo>(comparer);
            foreach (var p in GetProperties(type))
            {
                // First one wins to keep behavior deterministic
                if (!dict.ContainsKey(p.Name))
                {
                    dict[p.Name] = p;
                }
            }
            return dict;
        }
    }
}
