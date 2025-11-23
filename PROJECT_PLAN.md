# CYANOBACTERIA MAP VIEWER
- Main longtitude/langtitude
    - The main top left and bottom right corners of the world
- Terrain 100km x 60km
    - Height maps (GeoTIFF) (Assets/SOURCE_DATA/PROCESSED_HEIGHT_MAPS/)
    - Satellite images for texture (To be manually downloaded from sources)
    - Transform calculated from main longtitude/langtitude
- CyanoBacteria events (Events)
    - Entities spawned from source data
    - Mutate transforms and other properties Voxel columns (entities) based on the data
    - Transforms are calculated from longtitude/langtituted

# Used Unity features
- ECS
- DOTS
- Terrain (height map and texture from satellite)
    - *Note: Currently using Unity's built-in Terrain system. Consider switching to a custom Mesh-based solution later for better ECS integration or performance if needed.*
- Shaders
- Frustrum culling
- Camera (mouse click&drag movement + scroll in and out)
- New UI system for viewing data of events