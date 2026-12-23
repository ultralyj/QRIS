using System;
using System.Runtime.InteropServices;
using static System.MathF;

namespace Qris
{
    public static class Q
    {
        public const float Turn = PI * 2;
        public static float Lerp(float a, float b, float t) => a + (b - a) * t;
        public static float Sat(float v) => Max(0, Min(1, v));
        public static float Clamp(float v, float a, float b) => Max(a, Min(b, v));
        public static float Ease(float t) { t = Sat(t); return t * t * (3 - 2 * t); }
        public static float Smooth(float a, float b, float t) => Ease((t - a) / (b - a));
        public static float ExpTo(float a, float b, float rate, float dt) => Lerp(a, b, 1 - Exp(-rate * dt));
        public static float Move(float a, float b, float step) => a < b ? Min(a + step, b) : Max(a - step, b);
        public static float Wrap(float n, float range) => n - Floor(n / range) * range;
        public static float Fract(float n) => n - Floor(n);
        public static float Sq(float a) => a * a;
        public static float Bell(float t) => 4 * Sat(t) * (1 - Sat(t));
        public static float Bump(float a, float b, float c, float d, float t) => Smooth(a,b,t)*Smooth(d,c,t);
        public static V Polar(float angle, float radius) => new V(Cos(angle) * radius, Sin(angle) * radius);
        public static V Mix(V a, V b, float t) => a + (b - a) * t;
        public static V Bezier(V a, V b, V c, V d, float t)
        {
            float s = 1 - t;
            return a*(s*s*s)+b*(3*t*s*s)+c*(3*t*t*s)+d*(t*t*t);
        }
        public static float Hash(int n)
        {
            uint x = unchecked((uint)n + 0x9e3779b9);
            x ^= x >> 16; x *= 0x7feb352d;
            x ^= x >> 15; x *= 0x846ca68b;
            x ^= x >> 16;
            return (x >> 8) * (1f / 16777216);
        }
        public static float Range(int n,float lo,float hi) => Lerp(lo,hi,Hash(n));
    }

    [StructLayout(LayoutKind.Sequential)]
    public readonly struct V
    {
        public readonly float x, y;
        public V(float x, float y) { this.x=x; this.y=y; }
        public static implicit operator V((float x,float y) v) => new V(v.x,v.y);
        public static V operator +(V a, V b) => new V(a.x+b.x,a.y+b.y);
        public static V operator -(V a, V b) => new V(a.x-b.x,a.y-b.y);
        public static V operator *(V a, float k) => new V(a.x*k,a.y*k);
        public static V operator /(V a, float k) => new V(a.x/k,a.y/k);
        public float Length => Sqrt(x*x+y*y);
        public V Perp => new V(-y,x);
        public V Unit => this / Max(.00001f, Length);
        public override string ToString() => $"({x:0.0}, {y:0.0})";
    }

    [StructLayout(LayoutKind.Sequential)]
    public readonly struct Ink
    {
        public readonly uint rgba;
        private Ink(uint packed) { rgba=packed; }
        public Ink(byte r,byte g,byte b,byte a=255) { rgba=(uint)(r | g<<8 | b<<16 | a<<24); }
        public static implicit operator Ink(int hex) => new Ink((byte)(hex>>16),(byte)(hex>>8),(byte)hex);
        public byte R => (byte)rgba;
        public byte G => (byte)(rgba>>8);
        public byte B => (byte)(rgba>>16);
        public byte A => (byte)(rgba>>24);
        public Ink Alpha(float a) => a>=1?this:new Ink((rgba&0xffffff)|((uint)(A*Q.Sat(a)+.5f)<<24));
        public Ink To(Ink b, float t) {
            t=Q.Sat(t);
            return new Ink((byte)Q.Lerp(R,b.R,t),(byte)Q.Lerp(G,b.G,t),(byte)Q.Lerp(B,b.B,t),(byte)Q.Lerp(A,b.A,t));
        }
        public static Ink White => 0xffffff;
        public static Ink Paper => 0xfff4df;
        public static Ink Gold => 0xf4c26c;
        public static Ink Red => 0xd84832;
        public static Ink Dark => 0x192937;
        public static Ink Clear => default;
    }
}
