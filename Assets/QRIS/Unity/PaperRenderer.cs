using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Qris
{
    // Single streaming mesh per page. The sorting order is author-defined,
    // so there is no depth fight between a lantern, a hand and a strand of hair.
    public sealed partial class PaperRenderer : IDisposable
    {
        readonly Mesh mesh = new Mesh { name="QRIS | Ink strokes" };
        readonly CommandBuffer draw = new CommandBuffer { name="QRIS | Watercolor" };
        readonly Texture2D pigment;
        readonly Material[] paints = new Material[Art.Names.Length];
        readonly Material paper;
        readonly Shader ink;
        readonly RawImage page;
        SubMeshDescriptor[] submeshes=new SubMeshDescriptor[16];
        RenderTexture scene;
        int room, capacity;
        readonly int width;
        static readonly Bounds Whole = new Bounds(new Vector3(800,450,0),new Vector3(6000,4800,100));
        static readonly int Grain=Shader.PropertyToID("_Grain"),Look=Shader.PropertyToID("_Look"),Water=Shader.PropertyToID("_Water");
        static readonly int Wash=Shader.PropertyToID("_Wash"),Halo=Shader.PropertyToID("_Halo");
        const MeshUpdateFlags Flags=MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices |
                                    MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontResetBoneBounds;
        public PaperRenderer(RawImage output,int targetWidth=0)
        {
            page=output;
            width=targetWidth;
            mesh.MarkDynamic();
            pigment=new Texture2D(512,512,TextureFormat.RGBA32,false,true) {
                name="QRIS | Fibre",wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Bilinear };
            pigment.LoadRawTextureData(Pigment.Bake());pigment.Apply(false,true);
            ink=Resources.Load<Shader>("Ink");
            paper=new Material(Resources.Load<Shader>("Page")) {name="QRIS | Cotton paper"};
            paper.SetTexture(Grain,pigment);page.material=paper;
            Paint(0);Paint(Art.Title);
        }
        Material Paint(int id,Texture2D loaded=null)
        {
            var material=paints[id];
            if(material)return material;
            var tex=loaded?loaded:Resources.Load<Texture2D>("Paintings/"+Art.Names[id]);
            if(!tex)throw new MissingReferenceException("Missing painting "+Art.Names[id]);
            material=paints[id]=new Material(ink) {mainTexture=tex,name="Pigment | "+tex.name};
            resident++;
            material.SetTexture(Grain,pigment);
            return material;
        }

        void Fit(int output)
        {
            // Work in 16-pixel increments to preserve the virtual aspect exactly.
            int unit=Mathf.Clamp(Mathf.CeilToInt(Mathf.Min(Screen.width/16f,Screen.height/9f)),90,160);
            if(output>0)unit=output/16;
            if(scene!=null&&scene.width==unit*16&&scene.IsCreated())return;
            if(scene!=null){scene.Release();Release(scene);}
            var descriptor=new RenderTextureDescriptor(unit*16,unit*9,RenderTextureFormat.ARGB32,0) {
                sRGB=false,msaaSamples=4,useMipMap=false,autoGenerateMips=false };
            descriptor.msaaSamples=SystemInfo.GetRenderTextureSupportedMSAASampleCount(descriptor);
            scene=new RenderTexture(descriptor) {name="QRIS | Wet page",filterMode=FilterMode.Bilinear,
                wrapMode=TextureWrapMode.Clamp};
            scene.Create();page.texture=scene;
        }
        void Upload(Canvas2D c)
        {
            if(room<c.nVert) {
                room=c.vertices.Length;
                mesh.SetVertexBufferParams(room,
                    new VertexAttributeDescriptor(VertexAttribute.Position,VertexAttributeFormat.Float32,2),
                    new VertexAttributeDescriptor(VertexAttribute.Color,VertexAttributeFormat.UNorm8,4),
                    new VertexAttributeDescriptor(VertexAttribute.TexCoord0,VertexAttributeFormat.Float32,2));
                if(mesh.GetVertexBufferStride(0)!=20)throw new InvalidOperationException("Incorrect vertex layout.");
                mesh.bounds=Whole;
            }
            if(capacity<c.nIndex) {
                capacity=c.indices.Length;
                mesh.SetIndexBufferParams(capacity,IndexFormat.UInt32);
            }
            mesh.SetVertexBufferData(c.vertices,0,0,c.nVert,0,Flags);
            mesh.SetIndexBufferData(c.indices,0,0,c.nIndex,Flags);
            if(submeshes.Length<c.nBatch)Array.Resize(ref submeshes,c.nBatch*2);
            for(int j=0;j<c.nBatch;j++) {
                Batch b=c.batches[j];
                submeshes[j]=new SubMeshDescriptor(b.start,b.count,MeshTopology.Triangles) {
                    bounds=Whole,firstVertex=0,vertexCount=c.nVert };
            }
            mesh.SetSubMeshes(submeshes,0,c.nBatch,Flags);
        }
        public void Present(Canvas2D c,int outputWidth=0)
        {
            c.Finish();Fit(outputWidth>0?outputWidth:width);Upload(c);
            draw.Clear();
            draw.SetRenderTarget(scene);
            draw.ClearRenderTarget(false,true,new Color(.99f,.966f,.888f,1));
            for(int j=0;j<c.nBatch;j++)
                if(c.batches[j].count>0)
                    draw.DrawMesh(mesh,Matrix4x4.identity,Paint(c.batches[j].image),j,0);
            Graphics.ExecuteCommandBuffer(draw);
            paper.SetVector(Look,new Vector4(c.time,c.colour,c.light,c.vignette));
            paper.SetVector(Wash,new Vector4(c.centre.x,c.centre.y,c.dissolve,c.travel));
            paper.SetVector(Halo,new Vector4(c.source.x,c.source.y,c.ripple,c.strength));
            paper.SetVector(Water,new Vector4(c.waterInk.R/255f,c.waterInk.G/255f,c.waterInk.B/255f,c.water));
        }
        public byte[] Photograph(Canvas2D c)
        {
            // Render the ink again at full scale, independent of window size,
            // then bake in the same reflection, saturation and paper shaders.
            const int w=2560,h=1440;
            var oldTarget=RenderTexture.active;
            bool oldWrite=GL.sRGBWrite;
            var photo=RenderTexture.GetTemporary(w,h,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);
            Texture2D pixels=null;
            try {
                GL.sRGBWrite=false;
                Present(c,w);
                GL.sRGBWrite=true;
                Graphics.Blit(scene,photo,paper);
                RenderTexture.active=photo;
                pixels=new Texture2D(w,h,TextureFormat.RGB24,false,false);
                pixels.ReadPixels(new Rect(0,0,w,h),0,0,false);
                return pixels.EncodeToPNG();
            }
            finally {
                RenderTexture.active=oldTarget;
                GL.sRGBWrite=oldWrite;
                RenderTexture.ReleaseTemporary(photo);
                Release(pixels);
            }
        }
        static void Release(Object obj)
        {
            if(!obj)return;
            #if UNITY_EDITOR
            if(!Application.isPlaying){Object.DestroyImmediate(obj);return;}
            #endif
            Object.Destroy(obj);
        }
        public void Dispose()
        {
            draw.Release();
            if(page){page.texture=null;page.material=null;}
            Release(mesh);Release(paper);Release(pigment);
            if(scene) {scene.Release();Release(scene);}
            foreach(var m in paints)Release(m);
        }
    }
}
