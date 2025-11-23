using Unity.Entities;
using Unity.Mathematics;

namespace Cyano.Components
{
    // Represents a CyanoBacteria event
    public struct CyanoEventData : IComponentData
    {
        public float Severity; // Mapped from bloom_index
        public int BloomIndex;
        public float Age;
        public float3 TargetPosition; // Calculated from Lat/Lon
        // We can't store strings in IComponentData easily without BlobAssets or FixedString
        // For now, we'll skip the ID and Narrative in the component data for simplicity, 
        // or use a FixedString if identification is needed.
    }

    // Geospatial coordinates
    public struct CoordinateData : IComponentData
    {
        public double Latitude;
        public double Longitude;
    }

    // Configuration for the terrain entity
    public struct TerrainSettingsData : IComponentData
    {
        public double MinLatitude;
        public double MaxLatitude;
        public double MinLongitude;
        public double MaxLongitude;
        public float2 SizeKm; // 100x60
    }
}
