using System;
using UnityEngine;

namespace SolarSystemAR.Core
{
    /// <summary>
    /// Phép tính khoảng cách dùng chung cho GPS và AR. Không phụ thuộc scene, nên
    /// kiểm thử được bằng EditMode test.
    /// </summary>
    public static class GeoMath
    {
        /// <summary>Bán kính trung bình của Trái Đất (IUGG), mét.</summary>
        public const double EarthMeanRadiusMetres = 6371008.8;

        /// <summary>
        /// Khoảng cách mặt cầu (haversine) giữa hai toạ độ GPS, đơn vị mét.
        /// Đủ chính xác cho quãng vài chục mét tới vài km.
        /// </summary>
        public static double HaversineMetres(double latitudeA, double longitudeA, double latitudeB, double longitudeB)
        {
            const double degToRad = Math.PI / 180.0;
            var phiA = latitudeA * degToRad;
            var phiB = latitudeB * degToRad;
            var deltaPhi = (latitudeB - latitudeA) * degToRad;
            var deltaLambda = (longitudeB - longitudeA) * degToRad;

            var sinPhi = Math.Sin(deltaPhi * 0.5);
            var sinLambda = Math.Sin(deltaLambda * 0.5);
            var h = sinPhi * sinPhi + Math.Cos(phiA) * Math.Cos(phiB) * sinLambda * sinLambda;
            return 2.0 * EarthMeanRadiusMetres * Math.Asin(Math.Min(1.0, Math.Sqrt(h)));
        }

        /// <summary>Khoảng cách trên mặt phẳng ngang XZ (bỏ qua chiều cao cầm máy).</summary>
        public static float HorizontalDistance(Vector3 a, Vector3 b)
        {
            var dx = a.x - b.x;
            var dz = a.z - b.z;
            return Mathf.Sqrt(dx * dx + dz * dz);
        }

        /// <summary>
        /// Ngưỡng coi là GPS và ARCore "lệch nhau": tối thiểu <paramref name="floorMetres"/>,
        /// hoặc 2 lần sai số GPS do thiết bị báo nếu lớn hơn.
        /// </summary>
        public static float DriftThresholdMetres(float horizontalAccuracyMetres, float floorMetres = 8f)
        {
            var accuracy = float.IsNaN(horizontalAccuracyMetres) || horizontalAccuracyMetres < 0f
                ? 0f
                : horizontalAccuracyMetres;
            return Mathf.Max(floorMetres, 2f * accuracy);
        }
    }
}
