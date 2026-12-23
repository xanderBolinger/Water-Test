using UnityEditor;
using UnityEngine;

namespace StylizedWaterFree.Editor
{
    /// <summary>Editor-only grouped controls. No material values are reset on selection.</summary>
    public sealed class WaterMaterialInspector : ShaderGUI
    {
        private bool colors=true, waves=true, foam=true, lighting=true, advanced;
        public override void OnGUI(MaterialEditor editor, MaterialProperty[] properties)
        {
            EditorGUILayout.HelpBox("Horizontal URP water. Duplicate a supplied preset before customizing. Enable camera Depth/Opaque textures. URP Renderer Copy Depth Mode must be After Opaques so depth exists before transparent water; see Quick Start. This inspector never changes shared settings.", MessageType.Info);
            Group(ref colors,"Colors & water clarity",()=> {
                Draw(editor,properties,"_ShallowColor","Shallow color","Tint scattered into shallow water. The seabed remains visible.");
                Draw(editor,properties,"_DeepColor","Deep color","Color approached as the seabed gets deeper.");
                Draw(editor,properties,"_DepthDistance","Color transition depth (m)","Higher values spread the shallow-to-deep transition across greater depth.");
                Draw(editor,properties,"_Clarity","Water density","Lower values reveal more sand and rocks. Higher values obscure them sooner.");
                Draw(editor,properties,"_Absorption","Advanced RGB absorption","Attenuation per metre. Red usually absorbs faster than green and blue; W is unused.");
            });
            Group(ref waves,"Waves & surface detail",()=> {
                Draw(editor,properties,"_WaveAmplitude","Wave height (m)","Four gentle waves; maximum combined displacement is 1.45 times this value. Keep the mesh horizontal and subdivided.");
                Draw(editor,properties,"_WaveLength","Wave length (m)","Base world-space wavelength. Larger values produce broader waves.");
                Draw(editor,properties,"_WaveSpeed","Wave movement","Phase rate; zero stops vertex waves.");
                Draw(editor,properties,"_WaveDirection","Wave direction X / Z","World-space direction in X/Y fields; Z/W are unused.");
                Draw(editor,properties,"_NormalStrength","Ripple strength","Reduce this to calm shimmer without removing vertex waves.");
                Draw(editor,properties,"_NormalA","Normal layer A","Mipmapped repeating normal texture.");
                Draw(editor,properties,"_NormalB","Normal layer B","Second independent normal texture.");
                Draw(editor,properties,"_NormalScale","Layer tiling A / B","Repeats per world metre in X/Y fields. Smaller numbers make larger patterns.");
                Draw(editor,properties,"_NormalSpeedA","Layer A scroll X / Z","UV motion per second in X/Y fields.");
                Draw(editor,properties,"_NormalSpeedB","Layer B scroll X / Z","Independent UV motion per second in X/Y fields.");
                Draw(editor,properties,"_NormalFadeStart","Distance fade start (m)","Camera distance at which surface detail starts softening.");
                Draw(editor,properties,"_NormalFadeEnd","Distance fade end (m)","At this distance, 12% of the normal slopes remain. Keep greater than Start.");
            });
            Group(ref foam,"Shoreline foam",()=> {
                Draw(editor,properties,"_FoamWidth","Intersection depth width (m)","Vertical depth band around opaque shore and rocks; not a horizontal beach-distance measurement.");
                Draw(editor,properties,"_FoamStrength","Foam amount","Zero disables visible foam.");
                Draw(editor,properties,"_FoamScale","Foam detail scale","World frequency of the broken foam pattern.");
                Draw(editor,properties,"_FoamSpeed","Foam movement","Moves foam detail and broad width variation; zero freezes both.");
                Draw(editor,properties,"_FoamVariation","Width variation","Breaks the foam edge into uneven slowly moving patches.");
            });
            Group(ref lighting,"Highlights & refraction",()=> {
                Draw(editor,properties,"_Roughness","Surface roughness","Higher values broaden and soften sun highlights.");
                Draw(editor,properties,"_SunStrength","Sun highlight strength","Keep restrained to avoid white shimmer.");
                Draw(editor,properties,"_ReflectionStrength","Sky reflection strength","Fresnel-weighted sunny sky approximation; does not mirror scene objects.");
                Draw(editor,properties,"_RefractionStrength","Refraction amount","Screen-space distortion of opaque objects. Requires camera Opaque and Depth textures; small values look clearer.");
            });
            EditorGUILayout.HelpBox("Caustics belong to underwater sand/rock materials. Use Materials/Environment/Sand_Caustics or Rock_Caustics and match their Water Level to this surface's world Y.",MessageType.Info);
            Group(ref advanced,"Compatibility & diagnostics",()=> {
                Draw(editor,properties,"_UseDepth","Use available camera depth","Off forces constant-depth fallback and disables shoreline foam.");
                Draw(editor,properties,"_UseOpaque","Use available camera color","Off uses conventional alpha transparency and disables refraction.");
                Draw(editor,properties,"_FallbackDepth","Fallback depth (m)","Used when camera depth is unavailable. Cannot recover a real shoreline.");
                Draw(editor,properties,"_DebugView","Diagnostic view","Return to Off for normal rendering.");
                editor.RenderQueueField();
            });
        }
        private static void Group(ref bool open,string title,System.Action body)
        {
            open=EditorGUILayout.BeginFoldoutHeaderGroup(open,title);
            if(open){EditorGUI.indentLevel++;body();EditorGUI.indentLevel--;}
            EditorGUILayout.EndFoldoutHeaderGroup();
        }
        internal static void Draw(MaterialEditor editor,MaterialProperty[] properties,string name,string label,string tip)
        {
            var property=FindProperty(name,properties,false);
            if(property!=null)editor.ShaderProperty(property,new GUIContent(label,tip));
        }
    }
    public sealed class CausticMaterialInspector : ShaderGUI
    {
        public override void OnGUI(MaterialEditor editor,MaterialProperty[] properties)
        {
            EditorGUILayout.HelpBox("Assign this opaque receiver to underwater sand or rocks. Caustics do not automatically affect other shaders. Match Water Level to the water surface's world Y.",MessageType.Info);
            foreach(var p in properties)
            {
                string tip=p.name=="_WaterLevel"?"Horizontal water height in world metres. Surfaces above this receive no caustics.":
                    p.name=="_CausticStrength"?"Subtle projected light on the opaque surface; zero disables it.":
                    p.name=="_CausticScale"?"Pattern repeats per world metre; lower values create larger cells.":
                    p.name=="_CausticSpeed"?"Animation speed; zero freezes the projected pattern.":
                    p.name=="_CausticDepth"?"Depth over which projected illumination fades.":p.displayName;
                editor.ShaderProperty(p,new GUIContent(p.displayName,tip));
            }
        }
    }
}
