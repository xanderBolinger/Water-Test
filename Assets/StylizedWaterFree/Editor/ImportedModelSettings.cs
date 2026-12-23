using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace StylizedWaterFree.Editor
{
    /// <summary>Preserves source attributes and displacement bounds of the included models.</summary>
    public sealed class ImportedModelSettings : AssetPostprocessor
    {
        [Serializable] private sealed class ModelBounds { public string name=string.Empty; public Vector3 center=Vector3.zero; public Vector3 size=Vector3.one; }
        [Serializable] private sealed class BoundsFile { public ModelBounds[] models=Array.Empty<ModelBounds>(); }
        private const string Root="Assets/StylizedWaterFree/";
        public override uint GetVersion()=>3;
        private void OnPreprocessModel()
        {
            if(!assetPath.StartsWith(Root+"Meshes/",StringComparison.Ordinal)||!assetPath.EndsWith(".dae",StringComparison.OrdinalIgnoreCase))return;
            var importer=(ModelImporter)assetImporter;
            importer.globalScale=1;importer.useFileScale=true;importer.importAnimation=false;
            importer.animationType=ModelImporterAnimationType.None;
            importer.materialImportMode=ModelImporterMaterialImportMode.None;
            importer.importNormals=ModelImporterNormals.Import;
            importer.importTangents=ModelImporterTangents.None;
            importer.meshCompression=ModelImporterMeshCompression.Off;
            importer.weldVertices=false;importer.optimizeMeshPolygons=false;importer.optimizeMeshVertices=false;
            importer.isReadable=true;importer.indexFormat=ModelImporterIndexFormat.UInt32;
        }
        private void OnPostprocessModel(GameObject root)
        {
            if(!assetPath.StartsWith(Root+"Meshes/",StringComparison.Ordinal)||!assetPath.EndsWith(".dae",StringComparison.OrdinalIgnoreCase))return;
            string path=Root+"Editor/ImportedModelBounds.json";
            if(!File.Exists(path))throw new InvalidOperationException("Missing included model bounds manifest: "+path);
            var manifest=JsonUtility.FromJson<BoundsFile>(File.ReadAllText(path));
            string name=Path.GetFileNameWithoutExtension(assetPath);
            foreach(var row in manifest.models)
            {
                if(row.name!=name)continue;
                foreach(var filter in root.GetComponentsInChildren<MeshFilter>(true))
                {
                    var mesh=filter.sharedMesh;
                    // Unity's COLLADA importer discards COLOR alpha and quantizes RGB.
                    // The source carries exact RG/BA in UV sets 1/2 for lossless restoration.
                    var rg=new List<Vector2>();var ba=new List<Vector2>();
                    mesh.GetUVs(1,rg);mesh.GetUVs(2,ba);
                    if(rg.Count==mesh.vertexCount&&ba.Count==mesh.vertexCount)
                    {
                        var colors=new Color[mesh.vertexCount];
                        for(int i=0;i<colors.Length;i++)colors[i]=new Color(rg[i].x,rg[i].y,ba[i].x,ba[i].y);
                        mesh.colors=colors;
                        // Preserve original normals too, including zero normals on degenerate tips.
                        var xy=new List<Vector2>();var z=new List<Vector2>();
                        mesh.GetUVs(3,xy);mesh.GetUVs(4,z);
                        if(xy.Count==mesh.vertexCount&&z.Count==mesh.vertexCount)
                        {
                            var normals=new Vector3[mesh.vertexCount];
                            for(int i=0;i<normals.Length;i++)normals[i]=new Vector3(xy[i].x,xy[i].y,z[i].x);
                            mesh.normals=normals;
                        }
                        var empty=new List<Vector2>();for(int channel=0;channel<=4;channel++)mesh.SetUVs(channel,empty);
                    }
                    mesh.bounds=new Bounds(row.center,row.size);
                }
                return;
            }
            throw new InvalidOperationException("Missing source bounds for "+assetPath);
        }
        private void OnPreprocessTexture()
        {
            if(!assetPath.StartsWith(Root+"Textures/Water/",StringComparison.Ordinal)&&assetPath!=Root+"Textures/Environment/Sand_Grain.png")return;
            var importer=(TextureImporter)assetImporter;
            importer.textureShape=TextureImporterShape.Texture2D;
            bool normal=Path.GetFileName(assetPath).StartsWith("Normal_",StringComparison.Ordinal);
            importer.textureType=normal?TextureImporterType.NormalMap:TextureImporterType.Default;
            importer.sRGBTexture=assetPath.EndsWith("Sand_Grain.png",StringComparison.Ordinal);
            importer.textureCompression=TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled=true;importer.wrapMode=TextureWrapMode.Repeat;
            importer.filterMode=FilterMode.Trilinear;importer.anisoLevel=4;
            importer.isReadable=false;importer.alphaSource=TextureImporterAlphaSource.FromInput;
        }
    }
    internal static class WaterEditorPreview
    {
        [InitializeOnLoadMethod]
        private static void Initialize()=>WaterRenderCapabilities.Install();
    }
}
