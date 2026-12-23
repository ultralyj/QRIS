using System;
using static System.MathF;
using static Qris.Q;
namespace Qris
{
    public sealed partial class Painter
    {
        void Ground(Ledge g)
        {
            if(g.kind==Land.Causeway){SeaCrossing(g.Y);return;}
            if(g.kind==Land.Beam||g.kind==Land.Mist){LightPath(g);return;}
            float alpha=g.alpha;
            if(g.kind==Land.Petal&&g.drop>=0)
                alpha*=1-Smooth(.58f,.89f,g.drop)*Smooth(2.86f,2.19f,g.drop);
            if(alpha<=.005f) {
                if(g.move==MoveKind.Still&&g.kind==Land.Lantern)Reflections(g,shine);
                return;
            }
            float w=g.w;
            int n=(int)g.x*11+429;
            d.Grade(g.X,g.Y,g.dy/g.w,alpha);
            if(s.id==5&&(g.kind==Land.Arch||g.kind==Land.Garden)) {
                BrickArcade(g);
                d.Pop();
                return;
            }
            switch(g.kind) {
                case Land.Arch:case Land.Room:
                    if(s.id==3)LuoshanRoof(w,n);
                    else StoneBays(g);
                    break;
                case Land.Pier:
                    TimberDeck(g);
                    break;
                case Land.Rail:
                    int bay=d.nVert;
                    StationDeck(g);
                    BoardingEdge(g,bay);
                    break;
                case Land.Garden:
                    if(s.id==3) {
                        LuoshanRoof(w,n);
                        break;
                    }
                    int pieces=(int)Max(1,Round(w/584));
                    for(int j=0;j<pieces;j++) GardenPillar(w/pieces*j,w/pieces,n+5*j);
                    if(s.id==1)Fencing(0,0,w,39,night.Alpha(.53f),true);
                    break;
                case Land.Roof:
                    if(s.id==6)KyotoRoof(w,n);
                    else LuoshanRoof(w,n);
                    break;
                case Land.Isle:case Land.Lawn:case Land.Ice:
                    if(g.kind==Land.Ice)IceShelf(w,n,s.water-g.Y);
                    else {
                        Cliff(g,n);
                        Grass(0,0,w,n,g.kind==Land.Isle?24:44,g.kind==Land.Lawn);
                    }
                    break;
                case Land.Lift:case Land.Lantern:
                    if(s.id==4&&g.kind==Land.Lift&&g.move==MoveKind.Still)InkStationLanding(g);
                    else if(g.kind==Land.Lantern||g.move==MoveKind.Float)WindStep(g,n);
                    else {
                        StepStone(w,n);
                        Pendant(w*.5f,22,49,8,mid,n);
                    }
                    break;
                case Land.Leaf:case Land.Petal:
                    LandingLeaf(g,n);
                    break;
                case Land.Train:
                    InkExpress(0,0,w,true);break;
            }
            d.Pop();
        }
        static readonly int LightPaths=Art.Id("InkLightPaths"),WindSteps=Art.Id("InkWindSteps");
        void WindStep(Ledge g,int seed)
        {
            bool lantern=g.kind==Land.Lantern;
            bool fan=lantern&&(g.need!=0||g.move==MoveKind.Float);
            bool golden=s.id==3;
            float row=fan?652:golden?103:387;
            float w=g.w,scale=w/1646,sy=Max(.133f,scale)*1.14f;
            float clock=p.book.quiet?0:t;
            bool flip=!fan&&Hash(seed)>.5f;
            float glow=1-Smooth(.52f,1,g.alpha);
            d.Glow(w*.5f,7,w*.76f,45,shine.Alpha(.24f+glow*.61f));
            if(lantern) {
                // Hang the original paper lantern from the ring at the base
                // of the fan. Only the lamp swings, never the landing line.
                float x=w*.5f+(fan?-9*scale:0),at=sy*(fan?170:149);
                float sway=p.book.quiet?0:.066f*Sin(clock*2.17f+seed);
                PaperChochin((x,at),(int)Range(seed+7,0,4),1.04f,1,sway);
            }
            d.Image(WindSteps,-64*scale,-38*sy,1774*scale,236*sy,
                flip?1:0,(row-38)/887,flip?0:1,(row+198)/887,Ink.White);
            if(!lantern)LightSeam(w,golden?(Ink)0x955121:0x974d57);
            // A short wake traces the coming direction of a moving step.
            float speed=p.book.quiet||g.period<=0?0:Sin(Turn*(clock/g.period+g.phase));
            for(int j=0;j<11;j++) {
                int k=seed+19*j;
                float age=Fract(clock*Range(k,.36f,.74f)+Hash(k+1));
                float x=w*Range(k+2,.04f,.96f)-g.dx*speed*age*.14f;
                float y=Range(k+3,2,13)+age*(Range(k+4,15,33)-g.alt*speed*.12f);
                float brightness=Bell(age)*(.72f+glow*.27f);
                d.Dot(x,y,Range(k+5,.7f,2.1f),Butter.Alpha(brightness));
                if(j%4==0)d.Glow(x,y,8,shine.Alpha(brightness));
            }
            if(p.floor==g)d.Glow(Clamp(p.x-g.X,0,w),1,43,11,Cream.Alpha(.7f));
        }
        // A few reflections suggest a missing span, without drawing a rail.
        void Reflections(Ledge g,Ink light)
        {
            float clock=p.book.quiet?0:t;
            for(int i=0;i<6;i++) {
                int k=(int)g.x*13+31*i;
                float u=(i+Range(k,.16f,.85f))/6;
                float y=g.y+g.dy*u+Range(k+1,-4,9)+3*Sin(clock*1.15f+k);
                float shimmer=.57f+.27f*Sin(clock*1.9f+k);
                d.Glow(g.x+g.w*u,y,11,light.Alpha(shimmer*.8f));
                d.Dot(g.x+g.w*u,y,Range(k+2,.9f,2.2f),light.Alpha(shimmer));
            }
        }
        void LightPath(Ledge g)
        {
            bool aurora=g.kind==Land.Mist;
            float w=g.w,a=g.alpha,clock=p.book.quiet?0:t;
            int seed=(int)g.x*13;
            Ink light=aurora?0xb8fff2:s.id==0?0xffedbf:0xffdb8c;
            if(a<=.005f) {
                if(!aurora)Reflections(g,light);
                return;
            }
            // Each brushstroke has a different painted lip. Register that line
            // to the collision surface, including the sloping roof in Luoshan.
            float row=aurora?661:s.id==0?108:384;
            float scale=Max(.159f,w/1580);
            float front=p.book.quiet?1.19f:1.19f*Smooth(0,.85f,a);
            bool flip=!aurora&&g.x>4400;
            d.Grade(g.X,g.Y,g.dy/w,Smooth(0,.62f,a));
            d.Glow(w*.5f,8,w*.7f,58,light.Alpha(.32f*Sat(front)));
            float border=Clamp(front-.19f,0,1),end=Min(1,front);
            void Paint(float from,float to,float rightAlpha)
            {
                if(to<=from)return;
                float u=(25+from*1724)/1774,v=(25+to*1724)/1774;
                d.WashImage(LightPaths,from*w,-15*scale,(to-from)*w,208*scale,
                    flip?1-u:u,(row-15)/887,flip?1-v:v,(row+193)/887,Ink.White,Ink.White,1,rightAlpha);
            }
            Paint(0,border,1);
            Paint(border,end,Sat((front-end)/.19f));
            if(!aurora)LightSeam(w*end,s.id==0?(Ink)0x376576:0xa95539);
            if(front<1.19f)d.Glow(w*end,1,40,28,light.Alpha(.9f*Bell(front/1.19f)));
            if(p.floor==g)d.Glow(Clamp(p.x-g.X,0,w),3,56,15,light.Alpha(.73f));
            for(int j=0;j<9;j++) {
                int k=seed+j*83;
                float u=Range(k,.02f,.98f),age=Fract(clock*Range(k+1,.18f,.47f)+Hash(k+2));
                float strength=Smooth(u,u+.12f,front)*Bell(age);
                float x=w*u+Sin(k+age*4)*4,y=3-age*Range(k+3,8,26);
                if(j%4==0)d.Glow(x,y,10,light.Alpha(.52f*strength));
                d.Dot(x,y,Range(k+4,.85f,2.2f),light.Alpha(.89f*strength));
            }
            d.Pop();
        }
        void LightSeam(float length,Ink colour)
        {
            if(length<6)return;
            d.Brush((0,.8f),(.32f*length,1.1f),(.71f*length,1.2f),(length,.8f),
                .4f,2.4f,.4f,colour.Alpha(.65f),colour.Alpha(.63f),15);
            d.Brush((0,-.5f),(.27f*length,-.9f),(.76f*length,-.32f),(length,-.5f),
                .2f,1.7f,.3f,Cream.Alpha(.96f),Butter.Alpha(.84f),15);
        }
        void Grass(float a,float y,float w,int seed,float height,bool flowers)
        {
            if(s.id==7){MeadowGrass(a,y,w,seed,height);return;}
            int count=(int)(w*.16f);
            for(int j=0;j<count;j++) {
                int n=seed+58*j;
                float x=a+Range(n,3,w-3),k=Range(n+1,.2f,1.08f);
                float h=height*k*(.76f+.34f*Sin(x*.035f));
                float dx=Sin(x*.018f+t*1.65f)*h*.32f+Range(n+4,-13,12)-h*.23f;
                Ink l=leaf.To(mid,Hash(n+3));
                d.Taper((x,y+2),(x+dx,y-h),Range(n+5,1.7f,5.3f),.02f,night,l);
                if(j%5==0) {
                    d.Dot(x+dx,y-h,Range(n+8,1.2f,2.9f),j%2==0?shine:Porcelain);
                    if(flowers&&j%15==0)Flower(x+dx,y-h,6,j%2==0?Cream:Sun,Amber,t*.23f);
                }
                if(j%17==0)Spray(x,y,dx,-1.36f*h,.49f,mid,l,n);
            }
        }
        void Fencing(float x,float y,float w,float h,Ink col,bool ornate)
        {
            int count=(int)Max(1,Round(w/157));
            float step=(w-18)/count;
            for(int j=0;j<=count;j++) {
                float u=x+9+step*j;
                d.Fill(u-2.2f,y-h,4.4f,h,col);d.Fill(u-4,y-h+3,8,3,col);
                d.Dot(u,y-h-2,3.7f,col);
                if(j==count)continue;
                if(ornate) {
                    d.Fill(u,y-h,step,3,col);d.Fill(u,y-h+9,step,1,col);
                    for(int k=1;k<6;k++) {
                        float a=u+step*k/6;
                        d.Fill(a-.67f,y-h+9,1.34f,h-9,col);
                        if(k==3)d.Gem(a,y-h*.43f,3,7,col);
                    }
                    d.Arc(u+step*.5f,y-2,step*.33f,h*.71f,PI,Turn,1.3f,col,18);
                } else {
                    d.Curve((u,y-h+9),(u+.33f*step,y-h+30),(u+.67f*step,y-h+30),(u+step,y-h+9),1.87f,col,13);
                }
            }
        }
        void LongBridge(float x,float y,float w,Ink color,int count)
        {
            d.Fill(x,y,w,9,color);d.Fill(x,y+12,w,3,color);
            for(int j=0;j<count;j++){
                float a=x+w/count*j,b=x+w/count*(j+1);
                d.Fill(a,y,9,351,color);
                d.Triangle((a,y+9),(a+41,y+9),(a,y+48),color);
                d.Taper((a,y+53),(a+53,y+11),6,6,color,color);
                d.Line(a,y-106,a,y,3.2f,color);
                d.Line(a-14,y-94,a+19,y-94,3.3f,color);
                d.Curve((a,y-94),(a+96,y-74),(b-83,y-74),(b,y-94),1.5f,color,16);
            }
        }
    }
}
