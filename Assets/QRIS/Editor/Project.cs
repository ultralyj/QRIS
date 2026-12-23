using System;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Qris.Editor
{
    public static class Project
    {
        public const string SceneFile="Assets/Scenes/QRIS.unity";
        const string Template="Assets/Scenes/SampleScene.unity";
        public static void Prepare()
        {
            if(!Application.isBatchMode)throw new InvalidOperationException("Run Prepare in a closed workspace via unity run.");
            PlayerSettings.companyName="Swallow Letters";
            PlayerSettings.productName="QRIS";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone,"studio.swallowletters.qris");
            PlayerSettings.bundleVersion="0.2.2";
            PlayerSettings.colorSpace=ColorSpace.Linear;
            PlayerSettings.usePlayerLog=true;
            PlayerSettings.resizableWindow=true;
            PlayerSettings.runInBackground=false;
            PlayerSettings.defaultScreenWidth=1280;
            PlayerSettings.defaultScreenHeight=720;
            PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
            PlayerSettings.SplashScreen.show=false;
            PlayerSettings.macRetinaSupport=true;
            QualitySettings.vSyncCount=1;
            var icon=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/QRIS/Icon.png");
            if(icon==null)throw new Exception("Missing app icon");
            foreach(var target in new[]{NamedBuildTarget.Unknown,NamedBuildTarget.Standalone}) {
                int[] sizes=PlayerSettings.GetIconSizes(target,IconKind.Application);
                if(sizes.Length==0)continue;
                var icons=Array.ConvertAll(sizes,n=>icon);
                PlayerSettings.SetIcons(target,icons,IconKind.Application);
            }

            if(AssetDatabase.LoadAssetAtPath<SceneAsset>(SceneFile)==null) {
                // Only rename the blank scene during initial bootstrap.
                if(AssetDatabase.LoadAssetAtPath<SceneAsset>(Template)!=null) {
                    string result=AssetDatabase.MoveAsset(Template,SceneFile);
                    if(!string.IsNullOrEmpty(result))throw new Exception(result);
                }
                Scene scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
                var camera=new GameObject("Main Camera",typeof(Camera),typeof(AudioListener));
                camera.tag="MainCamera";
                camera.transform.position=new Vector3(0,0,-10);
                var lens=camera.GetComponent<Camera>();
                lens.orthographic=true;lens.orthographicSize=4.5f;
                lens.clearFlags=CameraClearFlags.SolidColor;
                lens.backgroundColor=new Color(.037f,.064f,.10f,1);lens.cullingMask=0;
                lens.allowHDR=false;lens.allowMSAA=false;
                lens.GetUniversalAdditionalCameraData().renderPostProcessing=false;

                var stage=new GameObject("QRIS | The Journey",typeof(QRISPlayer));
                var ui=new GameObject("Watercolor",typeof(RectTransform),typeof(UnityEngine.Canvas));
                ui.layer=5;ui.GetComponent<UnityEngine.Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
                var sheet=new GameObject("Paper",typeof(RectTransform),typeof(RawImage),typeof(AspectRatioFitter));
                sheet.layer=5;sheet.transform.SetParent(ui.transform,false);
                var rect=sheet.GetComponent<RectTransform>();
                rect.pivot=new Vector2(.5f,.5f);rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;
                rect.offsetMin=rect.offsetMax=Vector2.zero;
                var fit=sheet.GetComponent<AspectRatioFitter>();
                fit.aspectMode=AspectRatioFitter.AspectMode.FitInParent;fit.aspectRatio=16f/9;
                var drawing=sheet.GetComponent<RawImage>();drawing.raycastTarget=false;
                stage.GetComponent<QRISPlayer>().PageSurface=drawing;
                if(!EditorSceneManager.SaveScene(scene,SceneFile))throw new Exception("Could not save scene");
            }else EditorSceneManager.OpenScene(SceneFile);
            var active=SceneManager.GetActiveScene();
            var surface=UnityEngine.Object.FindAnyObjectByType<QRISPlayer>().PageSurface;
            var title=Resources.Load<Texture2D>("Paintings/"+Art.Names[Art.Title]);
            if(!title)throw new Exception("Missing title painting");
            var fitter=surface.GetComponent<AspectRatioFitter>();
            if(surface.texture!=title||Mathf.Abs(fitter.aspectRatio-16f/9)>.0001f) {
                surface.texture=title;EditorUtility.SetDirty(surface);
                fitter.aspectRatio=16f/9;EditorUtility.SetDirty(fitter);
                if(!EditorSceneManager.SaveScene(active))throw new Exception("Could not update scene");
            }
            var fontTex="Assets/Resources/Paintings/Glyphs.png";
            if(AssetDatabase.LoadAssetAtPath<Texture2D>(fontTex).format==TextureFormat.Alpha8)
                AssetDatabase.ImportAsset(fontTex,ImportAssetOptions.ForceUpdate|ImportAssetOptions.ForceSynchronousImport);
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(SceneFile,true)};
            AssetDatabase.SaveAssets();
            Check();Validation.CheckBindings();Validation.PreparePaintings();
        }
        public static void Check()
        {
            var scene=EditorSceneManager.OpenScene(SceneFile);
            var player=UnityEngine.Object.FindAnyObjectByType<QRISPlayer>();
            if(player==null||!player.PageSurface||!Camera.main)throw new Exception("Incomplete scene");
            if(!player.PageSurface.texture||player.PageSurface.texture.name!=Art.Names[Art.Title])
                throw new Exception("Paper must display the current title before playback");
            var seen=new System.Collections.Generic.HashSet<string>();
            foreach(var name in Art.Names) {
                if(!seen.Add(name))throw new Exception("Duplicate painting "+name);
                var tex=Resources.Load<Texture2D>("Paintings/"+name);
                if(!tex)throw new Exception("Missing painting "+name);
                bool size=name=="InkBundMast"?tex.width==256&&tex.height==720:
                    name=="InkBundSamara"?tex.width==128&&tex.height==128:
                    tex.width>=(name.StartsWith("Ink")?480:1200);
                if(!size)throw new Exception($"Unexpected size of {name} ({tex.width} x {tex.height})");
                var importer=(TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(tex));
                if(importer.DoesSourceTextureHaveAlpha()&&name!="Glyphs"&&
                    !UnityEngine.Experimental.Rendering.GraphicsFormatUtility.HasAlphaChannel(tex.graphicsFormat))
                    throw new Exception("Missing transparency in "+name);
            }
            foreach(string id in new[]{"Ink","Page"}) {
                var shader=Resources.Load<Shader>(id);
                if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Invalid shader "+id);
            }
            if(Resources.Load<Texture2D>("Paintings/Glyphs").format==TextureFormat.Alpha8)
                throw new Exception("The lettering must use the red channel.");
            var covered=new System.Collections.Generic.HashSet<char>();
            foreach(string row in Resources.Load<TextAsset>("Glyphs").text.Split('\n'))
                if(int.TryParse(row.Split(' ')[0],out int code))covered.Add((char)code);
            var missing=new System.Collections.Generic.SortedSet<char>();
            foreach(var folder in new[]{"Core","View"})
                foreach(string file in System.IO.Directory.GetFiles("Assets/QRIS/"+folder,"*.cs",System.IO.SearchOption.AllDirectories))
                    foreach(string line in System.IO.File.ReadLines(file)) {
                        if(!line.Contains("\""))continue;
                        foreach(char c in line)if(c>=128&&!covered.Contains(c))missing.Add(c);
                    }
            if(missing.Count>0)throw new Exception("Run bash tools/font.sh to include: "+string.Join("",missing));
            var audio=Resources.LoadAll<AudioClip>("Sounds");
            foreach(var clip in audio)
                if(clip.channels!=2||clip.frequency!=48000||clip.length<=0)throw new Exception("Check audio import: "+clip.name);
            if(audio.Length<48)throw new Exception("Audio is missing");
            Debug.Log("QRIS | "+audio.Length+" stereo clips loaded.");
            Debug.Log("QRIS | Project check passed. "+scene.name+" · "+Art.Names.Length+" textures · "+PlayerSettings.colorSpace+" · "+Application.unityVersion);
        }
    }
}
