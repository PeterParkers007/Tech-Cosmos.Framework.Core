using System;

namespace TechCosmos.Core.Runtime
{
    /// <summary>
    /// 不透明实体句柄。框架层不解析其含义，由项目映射到角色、单位、网络 ID 等。
    /// </summary>
    [Serializable]
    public readonly struct EntityHandle : IEquatable<EntityHandle>
    {
        public int Id { get; }
        public int Generation { get; }

        public EntityHandle(int id, int generation = 0)
        {
            Id = id;
            Generation = generation;
        }

        public static EntityHandle Invalid => new EntityHandle(-1, -1);

        public bool IsValid => Id >= 0;

        public bool Equals(EntityHandle other) => Id == other.Id && Generation == other.Generation;

        public override bool Equals(object obj) => obj is EntityHandle other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Id, Generation);

        public static bool operator ==(EntityHandle a, EntityHandle b) => a.Equals(b);

        public static bool operator !=(EntityHandle a, EntityHandle b) => !a.Equals(b);

        public override string ToString() => IsValid ? $"Entity({Id}:{Generation})" : "Entity(Invalid)";
    }
}
