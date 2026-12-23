using System;
using System.IO;

namespace Qris
{
    // All three files live together on one volume for an atomic replacement.
    // Never replace the backup with a corrupt or partially written bookmark.
    public sealed class Bookmark
    {
        readonly string path, scratch, previous;
        public bool Recovered {get;private set;}
        public Bookmark(string path)
        {
            this.path=path;scratch=path+".new";previous=path+".prev";
        }
        static string Valid(string name)
        {
            if(!File.Exists(name))return null;
            string data=File.ReadAllText(name);
            return Album.TryRead(data,out _)?data:null;
        }
        public string Read()
        {
            var preferred=Valid(path);
            if(preferred!=null)return preferred;
            var other=Valid(scratch)??Valid(previous);
            Recovered=other!=null;
            return other??"";
        }
        public void Put(string data)
        {
            if(!Album.TryRead(data,out _))throw new InvalidDataException("Bad journal format");
            string current=Valid(path);
            if(data==current)return;
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            // A complete scratch file can be the only usable copy if power
            // was lost while the very first bookmark was being installed.
            if(current==null&&Valid(scratch)!=null&&Valid(previous)==null)File.Copy(scratch,previous,true);
            File.WriteAllText(scratch,data);
            if(File.Exists(path))File.Replace(scratch,path,current!=null?previous:null);
            else File.Move(scratch,path);
            Recovered=false;
        }
    }
}
