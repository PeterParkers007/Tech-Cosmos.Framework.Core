using System.Collections.Generic;

namespace TechCosmos.Core.Runtime
{
    /// <summary>
    /// 通用键值黑板，用于框架契约层携带扩展参数。各系统互不认识，通过项目 Adapter 写入/读取。
    /// </summary>
    public sealed class Blackboard
    {
        private readonly Dictionary<string, object> _values = new();

        public void Set<T>(string key, T value) => _values[key] = value;

        public bool TryGet<T>(string key, out T value)
        {
            if (_values.TryGetValue(key, out var raw) && raw is T typed)
            {
                value = typed;
                return true;
            }

            value = default;
            return false;
        }

        public T Get<T>(string key, T defaultValue = default)
            => TryGet(key, out T value) ? value : defaultValue;

        public bool Contains(string key) => _values.ContainsKey(key);

        public void Remove(string key) => _values.Remove(key);

        public void Clear() => _values.Clear();

        /// <summary>浅拷贝黑板内容。</summary>
        public Blackboard Clone()
        {
            var clone = new Blackboard();
            clone.MergeFrom(this);
            return clone;
        }

        /// <summary>将其它黑板中的键合并到当前黑板（后者覆盖同名键）。</summary>
        public void MergeFrom(Blackboard other)
        {
            if (other == null) return;
            foreach (var pair in other._values)
                _values[pair.Key] = pair.Value;
        }

        public int Count => _values.Count;
    }
}
