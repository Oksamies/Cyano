using System;
using System.Collections.Generic;

namespace Cyano.Data
{
    [Serializable]
    public class CyanoRoot
    {
        public string derived_from;
        public string base_snapshot;
        public List<CyanoTick> ticks;
    }

    [Serializable]
    public class CyanoTick
    {
        public string id;
        public string label;
        public string timestamp;
        public List<CyanoEvent> events;
    }

    [Serializable]
    public class CyanoEvent
    {
        public string id;
        public string region_hint;
        public double lat;
        public double lon;
        public float radius_km;
        public int bloom_index;
        public float intensity_delta;
        public float risk_delta;
        public string narrative;
        public CyanoSourceObservation source_observation;
    }

    [Serializable]
    public class CyanoSourceObservation
    {
        public string timestamp;
        public int bloom_index_raw;
        public string description;
    }
}
