using System;

namespace TechCosmos.Core.Runtime
{
    /// <summary>
    /// 引擎无关的三维向量，供各 Tech-Cosmos 框架在契约层传递位置/方向。
    /// 项目层负责与 Unity Vector3 等类型互转。
    /// </summary>
    [Serializable]
    public struct Float3 : IEquatable<Float3>
    {
        public float x;
        public float y;
        public float z;

        public Float3(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        public static Float3 Zero => new Float3(0f, 0f, 0f);

        public bool Equals(Float3 other) => x == other.x && y == other.y && z == other.z;

        public override bool Equals(object obj) => obj is Float3 other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(x, y, z);

        public static bool operator ==(Float3 a, Float3 b) => a.Equals(b);

        public static bool operator !=(Float3 a, Float3 b) => !a.Equals(b);

        public static Float3 operator +(Float3 a, Float3 b) => new Float3(a.x + b.x, a.y + b.y, a.z + b.z);

        public static Float3 operator -(Float3 a, Float3 b) => new Float3(a.x - b.x, a.y - b.y, a.z - b.z);

        public static Float3 operator *(Float3 a, float scalar) => new Float3(a.x * scalar, a.y * scalar, a.z * scalar);

        public override string ToString() => $"({x:F2}, {y:F2}, {z:F2})";

        public bool IsZero() => x == 0f && y == 0f && z == 0f;
    }
}
