using System;

namespace TechCosmos.Core.Runtime
{
    /// <summary>
    /// Float3 常用数学运算（无引擎依赖）。
    /// </summary>
    public static class Float3Math
    {
        public static float Distance(Float3 a, Float3 b)
        {
            float dx = a.x - b.x;
            float dy = a.y - b.y;
            float dz = a.z - b.z;
            return (float)Math.Sqrt(dx * dx + dy * dy + dz * dz);
        }

        public static float SqrDistance(Float3 a, Float3 b)
        {
            float dx = a.x - b.x;
            float dy = a.y - b.y;
            float dz = a.z - b.z;
            return dx * dx + dy * dy + dz * dz;
        }

        public static Float3 Normalize(Float3 value)
        {
            float mag = (float)Math.Sqrt(value.x * value.x + value.y * value.y + value.z * value.z);
            if (mag <= 1e-6f) return Float3.Zero;
            return new Float3(value.x / mag, value.y / mag, value.z / mag);
        }

        public static float Dot(Float3 a, Float3 b) => a.x * b.x + a.y * b.y + a.z * b.z;

        public static Float3 Lerp(Float3 a, Float3 b, float t)
        {
            t = Math.Clamp(t, 0f, 1f);
            return new Float3(
                a.x + (b.x - a.x) * t,
                a.y + (b.y - a.y) * t,
                a.z + (b.z - a.z) * t);
        }
    }
}
