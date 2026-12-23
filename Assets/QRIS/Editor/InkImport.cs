using UnityEditor;
using UnityEngine;

namespace Qris.Editor
{
    // Inks are mixed in display space for the same colours as on paper.
    // The page shader converts the completed composition to Unity linear light.
    public class InkImport : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if(assetPath=="Assets/QRIS/Icon.png") {
                var icon=(TextureImporter)assetImporter;
                icon.textureType=TextureImporterType.Default;
                icon.alphaIsTransparency=true;icon.mipmapEnabled=false;
                icon.textureCompression=TextureImporterCompression.Uncompressed;
                icon.maxTextureSize=1024;icon.npotScale=TextureImporterNPOTScale.ToNearest;
                return;
            }
            if (!assetPath.StartsWith("Assets/Resources/Paintings/")) return;
            var t=(TextureImporter)assetImporter;
            t.textureType=TextureImporterType.Default;
            t.sRGBTexture=false;
            // Some standalone props (the train and its canopy) share the
            // title's naming scheme. Follow the PNG, regardless of its name.
            t.alphaSource=TextureImporterAlphaSource.FromInput;
            t.alphaIsTransparency=!assetPath.EndsWith("/Glyphs.png");
            t.npotScale=TextureImporterNPOTScale.None;
            t.isReadable=false;
            t.mipmapEnabled=true;
            t.wrapMode=TextureWrapMode.Clamp;
            t.filterMode=FilterMode.Trilinear;
            t.maxTextureSize=4096;
            t.textureCompression=TextureImporterCompression.Uncompressed;
            if(assetPath.EndsWith("/Glyphs.png")) {
                t.textureType=TextureImporterType.SingleChannel;
                var settings=new TextureImporterSettings();
                t.ReadTextureSettings(settings);
                settings.singleChannelComponent=TextureImporterSingleChannelComponent.Red;
                t.SetTextureSettings(settings);
            }
        }
        void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith("Assets/Resources/Sounds/")) return;
            var t=(AudioImporter)assetImporter;
            bool music=assetPath.EndsWith(".mp3");
            var s=t.defaultSampleSettings;
            s.loadType=music?AudioClipLoadType.Streaming:AudioClipLoadType.DecompressOnLoad;
            s.compressionFormat=music?AudioCompressionFormat.Vorbis:AudioCompressionFormat.PCM;
            s.quality=.84f;
            t.defaultSampleSettings=s;
            t.loadInBackground=music;
        }
    }
}
