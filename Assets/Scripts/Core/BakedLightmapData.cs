using System;
using UnityEngine;

public class BakedLightmapData : ScriptableObject
{
    [Serializable]
    public struct LightmapEntry
    {
        public Texture2D color;
        public Texture2D dir;
        public Texture2D shadowMask;
    }

    [Serializable]
    public struct RendererEntry
    {
        public string hierarchyPath;
        public Vector3 localPos;
        public int occurrenceIndex;
        public int lightmapIndex;
        public Vector4 lightmapST;
    }

    public string sceneName;
    public LightmapsMode lightmapsMode = LightmapsMode.CombinedDirectional;
    public float[] ambientProbeSH; // 27 floats (SphericalHarmonicsL2)
    public LightmapEntry[] lightmaps;
    public RendererEntry[] renderers;
}
