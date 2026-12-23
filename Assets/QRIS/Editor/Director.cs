using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using Debug=UnityEngine.Debug;
using Object=UnityEngine.Object;

namespace Qris.Editor
{
    // Render an input replay through the two real game shaders. Unity runs
    // this in batch with graphics enabled. No recording code ships in QRIS.
    public static class Director
    {
        const string Folder=Performance.Folder;
        sealed class Take
        {
            public string shot;
            public int first,length,fadeIn,fadeOut;
            public bool labels;
        }
        static List<Take> Edits()
        {
            var list=new List<Take>();
            foreach(string line in File.ReadAllLines("tools/preview.tsv")) {
                if(line.Length<2||line[0]=='#')continue;
                string[] data=line.Split('\t');
                list.Add(new Take {shot=data[0],first=int.Parse(data[1]),length=int.Parse(data[2]),
                    fadeIn=int.Parse(data[3]),fadeOut=int.Parse(data[4]),labels=data[5]=="words"});
            }
            return list;
        }
        static Process Encoder(int w,int h)
        {
            string path=Environment.GetEnvironmentVariable("QRIS_FFMPEG")??"ffmpeg";
            string filter="vflip,scale=in_range=full:out_range=tv:out_color_matrix=bt709:flags=lanczos+accurate_rnd,format=yuv420p";
            var info=new ProcessStartInfo {
                FileName=path,UseShellExecute=false,RedirectStandardInput=true,CreateNoWindow=true,
                Arguments=$"-loglevel error -nostdin -y -f rawvideo -pixel_format rgba -video_size {w}x{h} "+
                    $"-framerate {Performance.Rate} -i - -vf {filter} -colorspace bt709 -color_primaries bt709 "+
                    $"-color_trc bt709 -c:v libx264 -preset fast -threads 6 -crf 14 -movflags +faststart {Folder}/picture.mp4"
            };
            return Process.Start(info);
        }
        public static void Proof() => Run(false);
        public static void Record() => Run(true);
        static void Run(bool film)
        {
            if(!Application.isBatchMode)throw new InvalidOperationException("Use tools/preview.sh");
            Project.Check();
            int width=film?1920:1280,height=width*9/16;
            var list=Edits();
            Directory.CreateDirectory(Folder);
            var go=new GameObject("Proof sheet",typeof(RectTransform),typeof(RawImage)){hideFlags=HideFlags.HideAndDontSave};
            var page=go.GetComponent<RawImage>();
            var buffer=new RenderTexture(width,height,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);
            var sample=new Texture2D(width,height,TextureFormat.RGBA32,false,false);
            var raw=new byte[width*height*4];
            var canvas=new Canvas2D(Resources.Load<TextAsset>("Glyphs").text);
            var pen=new Painter(canvas);
            int total=0,index=0;
            var timer=Stopwatch.StartNew();
            var active=RenderTexture.active;
            bool writeSRGB=GL.sRGBWrite;
            try {
                using var paper=new PaperRenderer(page,width);
                using var run=new Performance();
                using var encoder=film?Encoder(width,height):null;
                Stream stream=encoder?.StandardInput.BaseStream;
                void Render(Game game,int frame,Take shot,bool endCard)
                {
                    if(!film&&frame!=shot.length/2&&frame!=0&&frame!=shot.length-1)return;
                    pen.Draw(game,!shot.labels);
                    if(endCard) {
                        float k=Q.Smooth(52,139,frame);
                        canvas.Text("We will go on.",447,521,25,Ink.Dark.Alpha(k),4);
                        canvas.Text("LLQ",447,607,18,Ink.Red.Alpha(k),6);
                    }
                    if(shot.fadeIn>frame) {
                        canvas.dissolve=1-frame/(float)shot.fadeIn;
                        canvas.travel=-1;canvas.centre=(.5f,.5f);
                    }
                    if(shot.fadeOut>0&&frame>=shot.length-shot.fadeOut) {
                        canvas.dissolve=(frame-(shot.length-shot.fadeOut)+1f)/shot.fadeOut;
                        canvas.travel=1;canvas.centre=(.5f,.5f);
                    }
                    GL.sRGBWrite=false;
                    paper.Present(canvas);
                    GL.sRGBWrite=true;
                    Graphics.Blit(page.texture,buffer,page.material);
                    RenderTexture.active=buffer;
                    sample.ReadPixels(new Rect(0,0,width,height),0,0,false);
                    if(film) {
                        sample.GetRawTextureData<byte>().CopyTo(raw);
                        stream.Write(raw,0,raw.Length);
                    } else {
                        string where=frame==0?"in":frame==shot.length-1?"out":"mid";
                        File.WriteAllBytes($"{Folder}/{index:00}-{shot.shot}-{where}.png",sample.EncodeToPNG());
                    }
                    total++;
                }
                run.Capture=(tag,n,g)=>{
                    if(index>=list.Count)return;
                    var shot=list[index];if(shot.shot!=tag||n<shot.first)return;
                    int f=n-shot.first;
                    Render(g,f,shot,false);
                    if(f==shot.length-1) {
                        Debug.Log($"QRIS | take {index:00} {tag} · {total} frames · {timer.Elapsed.TotalSeconds:F1}s");
                        index++;
                    }
                };
                run.Play();
                if(index!=list.Count-1||list[index].shot!="End")throw new InvalidDataException($"Take {index} was not reached");
                var cover=new Game(new TestRoute());
                for(int i=0;i<240;i++)cover.Advance(default,1/60f);
                for(int i=0;i<list[index].length;i++){
                    cover.Advance(default,1/60f);Render(cover,i,list[index],true);
                }
                if(film) {
                    stream.Flush();stream.Close();
                    if(!encoder.WaitForExit(120000)||encoder.ExitCode!=0)throw new IOException("Encoder error");
                }
                Debug.Log($"QRIS | Finished {total} frames in {timer.Elapsed.TotalSeconds:F1}s.");
            }
            finally {
                RenderTexture.active=active;GL.sRGBWrite=writeSRGB;
                buffer.Release();Object.DestroyImmediate(buffer);
                Object.DestroyImmediate(sample);Object.DestroyImmediate(go);
            }
        }
    }
}
