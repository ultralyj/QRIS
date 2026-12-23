using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Linq;
using System.Collections.Generic;
using System.IO;

namespace Qris.Editor
{
    public static class Validation
    {
        [MenuItem("QRIS/验证九章玩法与存档")]
        public static void Run() => Play(false);
        public static void PreparePaintings() => Play(true);
        // The replay suite starts at Controls, after Unity resolves its input
        // paths. Also check the actual map against each supported device here.
        public static void CheckBindings()
        {
            if(!Application.isBatchMode)return;
            var devices=new List<InputDevice>();
            try {
                var keys=InputSystem.AddDevice<Keyboard>();devices.Add(keys);
                devices.Add(InputSystem.AddDevice<Gamepad>());
                devices.Add(InputSystem.AddDevice<Mouse>());
                using var input=new TravelerInput();
                var map=input.Actions;
                map.devices=devices.ToArray();
                int paths=0;
                foreach(var action in map.actions)
                    foreach(var binding in action.bindings) {
                        if(!action.controls.Any(c=>InputControlPath.Matches(binding.effectivePath,c)))
                            throw new System.InvalidOperationException($"Unresolved {action.name} binding {binding.effectivePath}");
                        paths++;
                    }
                void Require(string action,InputControl key) {
                    if(!map.FindAction(action,true).controls.Contains(key))
                        throw new System.InvalidOperationException($"Missing {key.name} on {action}");
                }
                Require("Up",keys.upArrowKey);Require("Down",keys.downArrowKey);
                Require("Left",keys.leftArrowKey);Require("Right",keys.rightArrowKey);
                Debug.Log($"QRIS | {paths} keyboard, gamepad and mouse bindings resolved.");
            } finally {
                foreach(var device in devices)InputSystem.RemoveDevice(device);
            }
        }
        static void Play(bool collect)
        {
            TestRoute.Edges();
            // Sample a real route so that changing the art or the camera
            // changes the prefetch order without another hand-written list.
            var order=new List<string>[10];
            for(int i=0;i<order.Length;i++)order[i]=new List<string>();
            var canvas=new Canvas2D(Resources.Load<TextAsset>("Glyphs").text);
            var brush=new Painter(canvas);
            void Record(Game g) {
                int id=g.screen==Page.Walk?g.walk.index:g.screen==Page.Still?g.chapter:
                    g.screen==Page.Table||g.screen==Page.Map||g.screen==Page.Home?9:-1;
                if(id<0)return;
                brush.Draw(g);canvas.Finish();
                for(int j=0;j<canvas.nBatch;j++) {
                    var b=canvas.batches[j];
                    if(b.count==0||b.image<=Art.Title)continue;
                    string name=Art.Names[b.image];
                    if(!order[id].Contains(name))order[id].Add(name);
                }
            }
            int[] rates={24,30,45,60,75,90,120,144};
            foreach(int rate in rates) {
                for(int j=0;j<2;j++) {
                    int frames=0;
                    bool sample=collect&&rate==24&&j==0;
                    var route=new TestRoute {OnFrame=(g,c)=>{
                        if(sample&&frames%3==0)Record(g);
                        frames++;
                    }};
                    route.Journey(rate,j==1);
                    Debug.Log($"QRIS | {rate} Hz · assist {j==1} · {frames} frames · all 18 letters and 3 endings");
                }
            }
            if(collect) {
                const string path="Assets/Resources/ReadingOrder.txt";
                string table=string.Join("\n",System.Array.ConvertAll(order,row=>string.Join(" ",row)))+"\n";
                if(!File.Exists(path)||File.ReadAllText(path)!=table) {
                    File.WriteAllText(path,table);
                    AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
                }
            }
            if(TestRoute.NarrativeMatrix()!=0)throw new System.InvalidOperationException("An input route skipped or reordered the story.");
            Debug.Log("QRIS | 64/64 narrative journeys passed with 0 or 18 letters, 37 captions and 3 endings.");
            Debug.Log("QRIS | Playthroughs and bookmark verification passed.");
        }
    }
}
