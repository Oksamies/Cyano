using Unity.Mathematics;
using Cyano.Components;

namespace Cyano.Utils
{
    public static class GeoUtils
    {
        /// <summary>
        /// Converts Latitude/Longitude to Unity World Position (Meters).
        /// The world is centered at (0,0,0) corresponding to the center of the Lat/Lon bounds.
        /// </summary>
        public static float3 LatLonToWorld(double lat, double lon, TerrainSettingsData settings)
        {
            double latRange = settings.MaxLatitude - settings.MinLatitude;
            double lonRange = settings.MaxLongitude - settings.MinLongitude;

            // Avoid division by zero
            if (latRange == 0 || lonRange == 0) return float3.zero;

            double normalizedLat = (lat - settings.MinLatitude) / latRange;
            double normalizedLon = (lon - settings.MinLongitude) / lonRange;

            // Map to SizeKm (centered at 0,0)
            // X = Longitude (East-West)
            // Z = Latitude (North-South)
            // Convert km to meters
            float x = (float)((normalizedLon - 0.5) * settings.SizeKm.x * 1000.0); 
            float z = (float)((normalizedLat - 0.5) * settings.SizeKm.y * 1000.0);

            return new float3(x, 0, z);
        }

        /// <summary>
        /// Converts Unity World Position to Latitude/Longitude.
        /// </summary>
        public static (double lat, double lon) WorldToLatLon(float3 position, TerrainSettingsData settings)
        {
            double xRatio = (position.x / (settings.SizeKm.x * 1000.0)) + 0.5;
            double zRatio = (position.z / (settings.SizeKm.y * 1000.0)) + 0.5;

            double lat = settings.MinLatitude + (zRatio * (settings.MaxLatitude - settings.MinLatitude));
            double lon = settings.MinLongitude + (xRatio * (settings.MaxLongitude - settings.MinLongitude));

            return (lat, lon);
        }
    }
}
