using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace StylizedWaterFree.Editor
{
    /// <summary>Creates missing product assets only. Existing user edits and GUIDs are preserved.</summary>
    public static class WaterProductSetup
    {
        public const string Root="Assets/StylizedWaterFree";
        public const string PrefabPath=Root+"/Prefabs/Water/Stylized_Water.prefab";
        public const string DemoPath=Root+"/Scenes/Water_QuickStart.unity";
        public static readonly string[] PresetNames={"Tropical_Lagoon","Calm_Blue_Ocean","Clear_Shallow_Water"};

        [MenuItem("Tools/Stylized Water Free/Product/Create Missing Product Assets")]
        public static void CreateAssets()
        {
            RequireEditMode();RequireURP();
            foreach(string folder in new[]{"Materials/Water","Materials/Environment","Prefabs/Water","Scenes"})Folder(Root+"/"+folder);
            var source=AssetDatabase.LoadAssetAtPath<Material>(Root+"/Materials/Showcase/Tropical_Lagoon_Showcase.mat");
            if(source==null)throw new InvalidOperationException("Included showcase water material is missing; reimport the complete package.");
            for(int i=0;i<PresetNames.Length;i++)
            {
                string path=Root+"/Materials/Water/"+PresetNames[i]+".mat";
                if(AssetDatabase.LoadAssetAtPath<Material>(path)!=null)continue;
                Collision(path);var mat=new Material(source){name=PresetNames[i]};
                mat.SetFloat("_DebugView",0);mat.SetFloat("_UseDepth",1);mat.SetFloat("_UseOpaque",1);
                mat.SetFloat("_NormalFadeStart",30);mat.SetFloat("_NormalFadeEnd",120);mat.SetFloat("_FoamVariation",.28f);
                if(i==1)
                {
                    mat.SetColor("_ShallowColor",new Color(.035f,.32f,.60f));mat.SetColor("_DeepColor",new Color(.008f,.09f,.24f));
                    mat.SetVector("_Absorption",new Vector4(1.6f,.55f,.22f,0));mat.SetFloat("_Clarity",1.2f);mat.SetFloat("_DepthDistance",3.5f);
                    mat.SetFloat("_NormalStrength",.15f);mat.SetFloat("_WaveAmplitude",.02f);mat.SetFloat("_WaveLength",8);
                    mat.SetFloat("_Roughness",.30f);mat.SetFloat("_FoamStrength",.65f);mat.SetFloat("_FoamWidth",.10f);
                    mat.SetFloat("_RefractionStrength",.002f);
                }
                if(i==2)
                {
                    mat.SetColor("_ShallowColor",new Color(.04f,.72f,.69f));mat.SetColor("_DeepColor",new Color(.015f,.33f,.49f));
                    mat.SetVector("_Absorption",new Vector4(1.1f,.20f,.18f,0));mat.SetFloat("_Clarity",.45f);mat.SetFloat("_DepthDistance",5);
                    mat.SetFloat("_NormalStrength",.12f);mat.SetFloat("_WaveAmplitude",.012f);mat.SetFloat("_WaveLength",7);
                    mat.SetFloat("_Roughness",.28f);mat.SetFloat("_FoamStrength",.72f);mat.SetFloat("_RefractionStrength",.0018f);
                }
                AssetDatabase.CreateAsset(mat,path);
            }
            CreateReceiver("Sand_Caustics",true);CreateReceiver("Rock_Caustics",false);
            if(AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath)==null)
            {
                Collision(PrefabPath);
                // A preview scene keeps temporary generation objects out of the user's scene.
                var preview=EditorSceneManager.NewPreviewScene();
                try
                {
                    var go=new GameObject("Stylized Water",typeof(MeshFilter),typeof(MeshRenderer));
                    SceneManager.MoveGameObjectToScene(go,preview);
                    go.GetComponent<MeshFilter>().sharedMesh=Required<Mesh>("Meshes/Water_Grid_32m.dae");
                    var renderer=go.GetComponent<MeshRenderer>();renderer.sharedMaterial=Preset(0);
                    renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
                    PrefabUtility.SaveAsPrefabAsset(go,PrefabPath);
                }
                finally{EditorSceneManager.ClosePreviewScene(preview);}
            }
        }

        [MenuItem("Tools/Stylized Water Free/Add Water To Active Scene")]
        public static void AddWater()
        {
            RequireEditMode();RequireURP();
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            if(prefab==null)throw new InvalidOperationException("Reimport the supplied Stylized_Water prefab first.");
            var go=(GameObject)PrefabUtility.InstantiatePrefab(prefab,SceneManager.GetActiveScene());
            Undo.RegisterCreatedObjectUndo(go,"Add Stylized Water");Selection.activeGameObject=go;
        }

        [MenuItem("Tools/Stylized Water Free/Enable Depth And Color On Selected Camera")]
        public static void ConfigureSelectedCamera()
        {
            RequireEditMode();RequireURP();
            var camera=Selection.activeGameObject==null?null:Selection.activeGameObject.GetComponent<Camera>();
            if(camera==null||EditorUtility.IsPersistent(camera))throw new InvalidOperationException("Select a scene Camera first.");
            var data=camera.GetComponent<UniversalAdditionalCameraData>();
            if(data==null)data=Undo.AddComponent<UniversalAdditionalCameraData>(camera.gameObject);
            Undo.RecordObject(data,"Enable water camera textures");data.requiresDepthTexture=true;data.requiresColorTexture=true;
            EditorSceneManager.MarkSceneDirty(camera.gameObject.scene);
        }

        [MenuItem("Tools/Stylized Water Free/Open Quick Start Scene")]
        public static void OpenDemo()
        {
            RequireCleanScenes();CreateAssets();
            if(AssetDatabase.LoadAssetAtPath<SceneAsset>(DemoPath)!=null){EditorSceneManager.OpenScene(DemoPath,OpenSceneMode.Single);return;}
            Collision(DemoPath);
            var previous=SceneManager.GetActiveScene();var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
            SceneManager.SetActiveScene(scene);bool saved=false;
            try
            {
                PrefabUtility.InstantiatePrefab(Required<GameObject>("Prefabs/Water/Stylized_Water.prefab"),scene);
                MeshObject("Sloping Sand — Caustic Receiver",Required<Mesh>("Meshes/Quality_Seabed.dae"),Required<Material>("Materials/Environment/Sand_Caustics.mat"));
                Vector3[] positions={new Vector3(-2,-.8f,1),new Vector3(3,-.35f,5),new Vector3(-4,.12f,7)};
                for(int i=0;i<positions.Length;i++)
                {
                    var rock=MeshObject("Receiver Rock "+(i+1),Required<Mesh>("Meshes/Quality_Stone.dae"),Required<Material>("Materials/Environment/Rock_Caustics.mat"));
                    rock.transform.position=positions[i];rock.transform.localScale=new Vector3(1.3f,.65f,1);rock.transform.rotation=Quaternion.Euler(0,47*i,0);
                }
                var camera=new GameObject("Quick Start Camera",typeof(Camera),typeof(UniversalAdditionalCameraData)).GetComponent<Camera>();
                camera.tag="MainCamera";camera.transform.position=new Vector3(10,5,-10);camera.transform.LookAt(new Vector3(0,-.2f,4));
                camera.fieldOfView=48;camera.nearClipPlane=.05f;camera.farClipPlane=160;camera.clearFlags=CameraClearFlags.Skybox;
                var data=camera.GetComponent<UniversalAdditionalCameraData>();data.requiresDepthTexture=true;data.requiresColorTexture=true;
                data.renderPostProcessing=false;data.antialiasing=AntialiasingMode.SubpixelMorphologicalAntiAliasing;
                new GameObject("Audio Listener",typeof(AudioListener)).transform.SetParent(camera.transform,false);
                var sun=new GameObject("Sunlight",typeof(Light)).GetComponent<Light>();sun.type=LightType.Directional;
                sun.transform.rotation=Quaternion.Euler(43,215,0);sun.intensity=1.05f;sun.color=new Color(1,.96f,.87f);sun.shadows=LightShadows.Soft;
                RenderSettings.skybox=Required<Material>("Materials/Environment/Tropical_Sky.mat");RenderSettings.sun=sun;
                RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=new Color(.43f,.58f,.7f);
                RenderSettings.ambientEquatorColor=new Color(.3f,.42f,.47f);RenderSettings.ambientGroundColor=new Color(.22f,.25f,.23f);
                RenderSettings.fog=false;
                saved=EditorSceneManager.SaveScene(scene,DemoPath);if(!saved)throw new IOException("Could not save Quick Start scene.");
            }
            finally
            {
                if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);
                if(scene.IsValid()&&scene.isLoaded)EditorSceneManager.CloseScene(scene,true);
            }
            if(saved)EditorSceneManager.OpenScene(DemoPath,OpenSceneMode.Single);
        }
        [MenuItem("Tools/Stylized Water Free/Quick Start Preset/Tropical Lagoon")]
        public static void Tropical()=>SetDemoPreset(0);
        [MenuItem("Tools/Stylized Water Free/Quick Start Preset/Calm Blue Ocean")]
        public static void Ocean()=>SetDemoPreset(1);
        [MenuItem("Tools/Stylized Water Free/Quick Start Preset/Clear Shallow Water")]
        public static void Clear()=>SetDemoPreset(2);
        public static void SetDemoPreset(int index)
        {
            if(index<0||index>=PresetNames.Length)throw new ArgumentOutOfRangeException(nameof(index));
            if(SceneManager.GetActiveScene().path!=DemoPath)throw new InvalidOperationException("Open Water_QuickStart first.");
            MeshRenderer renderer=null;
            foreach(var candidate in UnityEngine.Object.FindObjectsOfType<MeshRenderer>())
            {
                if(candidate.gameObject.scene!=SceneManager.GetActiveScene()||candidate.sharedMaterial==null||candidate.sharedMaterial.shader.name!="Stylized Water Free/Water")continue;
                if(renderer!=null)throw new InvalidOperationException("Quick Start preset switching requires exactly one water renderer. Assign a material directly when using multiple surfaces.");
                renderer=candidate;
            }
            if(renderer==null)throw new InvalidOperationException("No active water renderer was found in Water_QuickStart.");
            if(!EditorApplication.isPlaying)Undo.RecordObject(renderer,"Switch water preset");
            renderer.sharedMaterial=Preset(index);
            if(!EditorApplication.isPlaying)
            {
                PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);EditorSceneManager.MarkSceneDirty(renderer.gameObject.scene);
            }
        }
        private static Material Preset(int i)=>Required<Material>("Materials/Water/"+PresetNames[i]+".mat");
        private static void CreateReceiver(string name,bool sand)
        {
            string path=Root+"/Materials/Environment/"+name+".mat";
            if(AssetDatabase.LoadAssetAtPath<Material>(path)!=null)return;
            Collision(path);var shader=Shader.Find("Stylized Water Free/Underwater Receiver");
            if(shader==null)throw new InvalidOperationException("Receiver shader missing.");
            var mat=new Material(shader){name=name};
            mat.SetColor("_BaseColor",sand?Color.white:new Color(.52f,.56f,.55f));
            mat.SetTexture("_BaseMap",sand?Required<Texture2D>("Textures/Environment/Sand_Grain.png"):Texture2D.whiteTexture);
            mat.SetTexture("_CausticMap",Required<Texture2D>("Textures/Water/Caustic_Cells.png"));
            mat.SetFloat("_TextureScale",.25f);mat.SetFloat("_CausticScale",.10f);mat.SetFloat("_CausticSpeed",.008f);
            mat.SetFloat("_CausticStrength",sand?.25f:.18f);mat.SetFloat("_CausticDepth",6);mat.SetFloat("_WaterLevel",0);
            AssetDatabase.CreateAsset(mat,path);
        }
        private static T Required<T>(string relative) where T:UnityEngine.Object
        {
            var asset=AssetDatabase.LoadAssetAtPath<T>(Root+"/"+relative);
            if(asset==null)
                foreach(var subAsset in AssetDatabase.LoadAllAssetsAtPath(Root+"/"+relative))
                    if(subAsset is T){asset=(T)subAsset;break;}
            if(asset==null)throw new InvalidOperationException("Missing included asset: "+relative);return asset;
        }
        private static GameObject MeshObject(string name,Mesh mesh,Material material)
        {
            var go=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));
            go.GetComponent<MeshFilter>().sharedMesh=mesh;go.GetComponent<MeshRenderer>().sharedMaterial=material;return go;
        }
        private static void RequireEditMode()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling)throw new InvalidOperationException("Finish compilation and exit Play Mode first.");
        }
        private static void RequireURP()
        {
            if(!(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset))throw new InvalidOperationException("An active URP project is required; no settings were changed.");
        }
        private static void RequireCleanScenes()
        {
            RequireEditMode();
            for(int i=0;i<SceneManager.sceneCount;i++)
            {
                var s=SceneManager.GetSceneAt(i);
                if(s.isDirty||string.IsNullOrEmpty(s.path))throw new InvalidOperationException("Save or close unsaved scenes first: "+s.name);
            }
        }
        private static void Collision(string path){if(File.Exists(path))throw new IOException("Asset collision: "+path);}
        private static void Folder(string path)
        {
            if(AssetDatabase.IsValidFolder(path))return;
            int slash=path.LastIndexOf('/');Folder(path.Substring(0,slash));AssetDatabase.CreateFolder(path.Substring(0,slash),path.Substring(slash+1));
        }
    }
}

