using static System.MathF;
using static Qris.Q;
namespace Qris
{
    public sealed partial class Painter
    {
        static readonly int MeadowInk=Art.Id("InkYangTufts");
        const float PupStart=5710,PupStop=6124;
        static float PupDash(Passage a)=>Smooth(.025f,1.19f,MeadowAge(a.level.marks[2]));

        // Interacting early can leave almost three metres between the actors.
        // Keep his planted heel at the original marker until she has passed.
        void MeadowCompanion()
        {
            float start=s.Exit.x+90;
            float lag=p.x-start-154;
            float speed=Sat((lag+68)/136);
            float travel=lag>68?lag:68*Sq(speed);
            Partner(start+travel,s.Exit.y,p.x<start?-1:1,p.run*speed,
                travel*Turn/169+.17f*Turn,1,0);
        }

        // Each ledge has its own track. Leave under the long grass and only
        // re-enter behind a second tuft. The two gaps remain entirely empty
        // even when the player hovers motionless in the updraft or doubles back.
        static bool MeadowTrack(Passage a,out V foot,out float run,out float opacity,
            out int facing,out bool holding)
        {
            float at=a.x;
            float speed=Sat(Abs(a.vx)/Passage.RunSpeed);
            float x,y;
            run=0;facing=1;opacity=1;
            holding=(a.flags&1)==0;
            if(holding||at<=3270) {
                float join=holding?0:Smooth(.08f,.97f,MeadowAge(a.level.marks[0]));
                float follow=Clamp(at-116,2252,2822);
                x=Lerp(2146,follow,join);
                y=670-94*Sat((x-1520)/660)-29*Bell(join);
                run=Max(Bell(join),join*speed*Bump(2252,2284,2792,2822,follow));
                opacity=Smooth(3070,2942,at);
                if(join>.7f&&(run>.26f?a.vx<0:x>at))facing=-1;
                if(join<.078f)holding=true;
            } else if(at<=7440) {
                if((a.flags&4)==0) {
                    float enter=Smooth(3990,4600,at);
                    // Already in his starting pose at either edge of E's reach.
                    float follow=Clamp(at-84,4780,PupStart);
                    x=Lerp(4633,follow,enter);
                    y=450+110*Sat((x-4570)/961)-21*Bell(enter);
                    run=speed*Max(Bell(enter),Bump(4780,4810,5673,PupStart,follow));
                    if(run>.28f?a.vx<0:x>at)facing=-1;
                } else {
                    // Once called he chases the puffballs, even if she turns
                    // back or jumps immediately. His paws never pin a new line.
                    float dash=PupDash(a),leave=Smooth(6320,6630,at);
                    x=Lerp(PupStart,PupStop,dash)+66*leave*dash;
                    float leap=Bell(Smooth(.55f,.99f,dash));
                    y=560-Max(24*leap,17*Bell(leave)*dash);
                    run=Max(Bell(dash),speed*Bell(leave));
                }
                opacity=Bump(3990,4170,6500,6600,at);
            } else {
                float enter=Smooth(9240,9840,at);
                float follow=Max(10016,at-129-141*Smooth(0,1.43f,a.ending));
                x=Lerp(9879,follow,enter);
                y=576-21*Bell(enter);
                float chase=speed*Smooth(10016,10065,follow);
                run=Max(chase,speed*Bell(enter));
                opacity=Smooth(9260,9420,at);
                if(run>.26f?a.vx<0:x>at)facing=-1;
            }
            foot=(x,y);
            return opacity>.001f;
        }

        static readonly (int x,int h,int radius,int lean)[] Puffballs={
            (6042,39,10,-7),(6058,56,13,3),(6072,28,8,5),(6113,46,12,-3),(6133,60,11,7)
        };

        // The seeds trace the jump from the last tuft into the first updraft.
        // The initial burst uses the same bookmark-safe clock as the puppy.
        // A few later seeds continue to show the way after a long pause.
        void Dandelions()
        {
            float age=MeadowAge(s.marks[2]);
            float nose=Lerp(PupStart,PupStop,PupDash(p))+20;
            Ink white=0xfffcef,honey=0xe4b04b,leaf=0x456944;
            for(int j=0;j<Puffballs.Length;j++) {
                int n=j*71+35;
                var plant=Puffballs[j];
                float x=plant.x,r=plant.radius;
                float hit=Smooth(x-15,x+8,nose);
                float bend=plant.lean+3*Sin(2.37f*t+j*.7f)+hit*6+11*Bell(hit);
                V top=(x+bend,560-plant.h+hit*6+10*Bell(hit));
                d.Brush((x,561),(x-3,548),top+(V)(-4,11),top,1.89f,1.55f,1,leaf,0x9d9f55,8);
                d.Wash(x-1,559,9,3,leaf.Alpha(.42f),n);
                for(int i=0;i<4;i++) {
                    float reach=Range(n+i,9,21)*(i%2==0?1:-1);
                    d.Brush((x,560),(x,555),(x+reach*.52f,550),(x+reach,Range(n+i+9,544,558)),
                        .5f,5.4f,.2f,leaf.Alpha(.95f),((Ink)0x8e9d39).Alpha(.71f),6);
                }
                d.Wash(top.x,top.y,3,2.4f,honey,n);
                d.Glow(top.x,top.y,r*2,white.Alpha(.56f-.29f*hit));
                d.Wash(top.x,top.y,r,r*.92f,white.Alpha(.38f-.29f*hit),n+13);
                for(int i=0;i<21;i++) {
                    float angle=i*Turn/21+Range(i+n,-.09f,.09f);
                    V edge=top+Polar(angle,r*Range(i+n+2,.78f,1.07f));
                    float alpha=i%5==0?.47f:1-hit;
                    d.Taper(top,edge,.61f,1.36f,white.Alpha(.4f*alpha),white.Alpha(.86f*alpha));
                    d.Wash(edge.x,edge.y,2.96f,2.4f,white.Alpha(.93f*alpha),n+i);
                }
                if(hit<=0)continue;
                for(int i=0;i<7;i++) {
                    int k=n+i*113;
                    float v=(age-.79f-.063f*j-Range(k,0,.12f))/Range(k+1,1.46f,2.04f);
                    if(v>0&&v<1)Seed(top,v,k,hit);
                }
                if(age>1.31f)for(int i=0;i<3;i++) {
                    int k=n+i*19;
                    Seed(top,Fract(t*Range(k,.31f,.46f)+Hash(k+5)),k,Smooth(1.31f,2.59f,age));
                }
            }
            void Seed(V top,float v,int k,float power) {
                float phi=t*3.2f+k;
                float alpha=power*Bump(0,.047f,.72f,1,v);
                V pos=Bezier(top,top+(V)(Range(k+2,-96,158),Range(k+3,-157,-51)),
                    (6471,482),(Range(k+4,6400,6690),Range(k+5,56,211)),v);
                pos+=Polar(phi,17*Bell(v));
                d.At(pos.x,pos.y,Range(k+6,.74f,1.24f),.55f+Sin(phi)*.68f,alpha);
                d.Glow(0,0,11,white.Alpha(.61f));
                d.Taper((0,0),(-1,8),1,1.5f,white,honey);
                for(int i=-2;i<=2;i++) {
                    V tip=Polar(-PI/2+i*.6f,5.3f);
                    d.Taper((0,0),tip,.81f,1.48f,white,white.Alpha(.87f));
                }
                d.Pop();
            }
        }

        void MeadowPup()
        {
            // A player can turn all the way back before taking off. Keep the
            // line in their hand even after the grounded marker is off camera.
            if((p.flags&3)==1&&!Seen(RestingBird.x,412))DrawSwallow(0);
            if(Seen(6340,430))Dandelions();
            if(MeadowTrack(p,out V foot,out float run,out float opacity,out int side,out bool holding)
                &&Seen(foot.x,90)) {
                d.Fade(opacity);
                PaintPup(foot.x,foot.y,side,run,1-run,holding);
                d.Pop();
            }
            // The centres of the patches coincide with the first or last
            // footprints. The leaves turn outwards as the puppy passes through.
            void Patch(int n,float x,float y,float scale,float slope=0)
            {
                if(!Seen(x,130))return;
                float near=Smooth(89,24,Abs(foot.x-x))*opacity;
                float rise=Sin(t*1.8f+n*7.1f)*.017f+near*run*.128f*side;
                float u=(n%2)*.5f,v=(n/2)*.5f;
                d.Grade(x,y+2,slope,1);
                d.At(0,0,scale,rise);
                d.Image(MeadowInk,-347,n<2?-435:-422,768,512,u,v,u+.5f,v+.5f,Ink.White);
                d.Pop();d.Pop();
            }
            Patch(0,2819,576,.167f);
            Patch(1,4633,457,.168f,110f/961);
            Patch(2,6190,560,.16f);
            Patch(3,9879,576,.195f);
        }
    }
}
