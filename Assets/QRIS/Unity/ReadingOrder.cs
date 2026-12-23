using System;
using System.Collections.Generic;
using UnityEngine;

namespace Qris
{
    public sealed partial class PaperRenderer
    {
        // The order is a hint, never a condition for drawing a frame.
        // A changed painting, early jump or gallery visit loads on demand.
        readonly int[] touched=new int[Art.Names.Length];
        readonly bool[] wanted=new bool[Art.Names.Length];
        int[][] chapters;
        ResourceRequest request;
        int pending,chapter=-1,next,resident;

        static int[][] ReadOrder()
        {
            var text=Resources.Load<TextAsset>("ReadingOrder");
            if(!text)return Array.Empty<int[]>();
            var lines=text.text.TrimEnd().Split('\n');
            return Array.ConvertAll(lines,line=>{
                var ids=new List<int>();
                foreach(var name in line.Trim().Split(' ')) {
                    int id=Array.IndexOf(Art.Names,name);
                    if(id>Art.Title)ids.Add(id);
                }
                return ids.ToArray();
            });
        }

        public void TurnPage(Game game,Canvas2D canvas)
        {
            int frame=Time.frameCount;
            for(int j=0;j<canvas.nBatch;j++)touched[canvas.batches[j].image]=frame;
            chapters??=ReadOrder();
            int target=game.screen switch {
                Page.Title=>game.book.stage,
                Page.Still when !game.walk.replay=>game.book.stage,
                Page.Walk=>game.walk.index,
                Page.Table or Page.Map or Page.Home=>9,
                _=>chapter
            };
            if(target<0||target>=chapters.Length)return;
            var list=chapters[target];
            if(target!=chapter) {
                chapter=target;next=0;
                Array.Clear(wanted,0,wanted.Length);
                foreach(int id in list)wanted[id]=true;
            }
            if(request!=null&&request.isDone) {
                if(request.asset is Texture2D loaded)Paint(pending,loaded);
                request=null;
            }
            // One outstanding read keeps the upload work spread over many
            // frames, including the title and the chapter-end illustration.
            while(request==null&&next<list.Length) {
                pending=list[next++];
                if(!paints[pending])request=Resources.LoadAsync<Texture2D>("Paintings/"+Art.Names[pending]);
            }
            if(resident<=48||Application.isEditor)return;
            // Drop at most one cold picture after the draw has been submitted.
            // Never unload a scene reference, a visible page or its type atlas.
            int oldest=frame-180,drop=-1;
            for(int id=Art.Title+1;id<paints.Length;id++) {
                if(wanted[id]||touched[id]>=oldest||!paints[id])continue;
                drop=id;oldest=touched[id];
            }
            if(drop<0)return;
            var material=paints[drop];
            var texture=material.mainTexture;
            material.mainTexture=null;
            paints[drop]=null;resident--;
            Release(material);
            if(texture)Resources.UnloadAsset(texture);
        }
    }
}
