using static System.MathF;
using static Qris.Q;

namespace Qris
{
    // Serial torsion springs in the moving frame of the neck. Every link
    // has fixed length. Hair keeps moving after the player stops and takes
    // longer to change direction near the tips. Nothing advances at Draw().
    public sealed class Drape
    {
        public const int Count=12;
        public readonly float[] angle=new float[Count];
        readonly float[] angularSpeed=new float[Count];
        public float drag,billow,tilt,direction=1,lag,down,glasses,gaze;
        public float cushion,rise,heel,wrists,shoulders,skein;
        float lastVx,lastVy,lastKnee,compressSpeed;
        public float heading=1,turnFrom=1,swimStroke,turnSpeed=8;
        public float crossing => Sat((1-turnFrom*direction)*.5f);
        public bool turning => Abs(direction)<1;
        public float sprint,aloft,afterLanding=10,stopped;
        bool airborne;
        bool ready;
        public void Settle(Passage p) { ready=false;Advance(p,0); }
        public void Advance(Passage p,float dt)
        {
            float speed=p.run;
            float rush=Sat(speed*.84f+p.wind*.69f+p.umbrella*.39f+p.wet*.77f+p.glide*.21f);
            float lift=Clamp(p.vy*.00128f,-1,1)*p.air*(1-p.wet);
            float w=p.time;
            bool inAir=p.floor==null;
            if(inAir){ aloft+=dt;afterLanding=9; }
            else { afterLanding=airborne?0:afterLanding+dt;aloft=0; }
            airborne=inAir;
            if(Abs(p.vx)>8||p.run>.78f||inAir) {
                sprint=Min(.54f,sprint+dt);stopped=0;
            } else {
                stopped+=dt;
                sprint=Max(0,sprint-1.09f*dt);
            }
            if(!ready) {
                direction=heading=turnFrom=p.face;drag=rush;billow=lift;lastVx=p.vx;lastVy=p.vy;
            }
            // Integrate after the keys and physics so there is no single
            // mirrored frame before a pivot. Releasing completes the turn.
            // Reversing retraces these poses from the current exposure.
            if(!turning) {
                turnFrom=direction;
                turnSpeed=p.swimming?5.81f:Lerp(8.14f,6.28f,Sat(Abs(p.vx)/Passage.RunSpeed));
            }
            bool wasTurning=turning;
            direction=Move(direction,p.face,turnSpeed*dt);
            if(p.swimming) {
                if(wasTurning&&!turning)swimStroke=.93f;
                if(!turning)swimStroke=Wrap(swimStroke+dt*(.72f+.79f*Sat((Abs(p.vy)+Abs(p.vx))/380)),1);
            }
            heading=ExpTo(heading,direction,19,dt);
            // Absorb a landing over several frames, even at 144 Hz. The
            // last few inches of the descent reach for the floor in advance.
            if(p.knee-lastKnee>.06f)compressSpeed=235*p.knee;
            lastKnee=p.knee;
            compressSpeed+=(-21*21*cushion-31*compressSpeed)*dt;
            cushion+=compressSpeed*dt;
            float reach=1;
            if(p.vy>75&&p.floor==null) {
                float aim=p.x+p.vx*.061f;
                foreach(var g in p.level.ledges)if(g.Solid&&g.Contains(aim,4)) {
                    float depth=g.Top(aim)-p.y;
                    if(depth>=0)reach=Min(reach,Smooth(0,.133f,depth/p.vy));
                }
            }
            if(!ready){sprint=p.run*.54f;rise=heel=p.air;wrists=shoulders=p.run;skein=speed;}
            rise=ExpTo(rise,p.air*(.36f+.64f*reach),19,dt);
            heel=ExpTo(heel,p.air*reach,29,dt);
            shoulders=ExpTo(shoulders,p.run,23,dt);
            wrists=ExpTo(wrists,shoulders,27,dt);
            skein=ExpTo(skein,wrists,12,dt);
            float v=(p.vx-lastVx)*p.face*.00125f;
            lag=Clamp((lag+v)*Exp(-6*dt),-.4f,.4f);
            down=Clamp((down+(p.vy-lastVy)*.00041f)*Exp(-8*dt),-.35f,.35f);
            lastVx=p.vx;lastVy=p.vy;
            drag=ExpTo(drag,rush,7.4f,dt);
            billow=ExpTo(billow,lift,7,dt);
            tilt=ExpTo(tilt,lag*.21f+down*.047f,11,dt);
            float pause=p.ending<=0&&p.floor!=null&&p.umbrella<.02f&&p.echo<.01f?Wrap(p.silence,13.8f):0;
            glasses=ExpTo(glasses,Bump(3.7f,4.32f,4.61f,5.38f,pause),pause>0?17:9,dt);
            gaze=ExpTo(gaze,Bump(7.42f,8.62f,10.26f,11.83f,pause),7,dt);
            float wind=.268f+1.33f*rush+lift*.63f+lag*.81f+down*.72f;
            wind=Lerp(wind,.33f+Sin(w*2.1f)*.21f,p.wet);
            wind*=.73f+.27f*direction*p.face;
            float gust=Sin(w*1.83f)*.11f+Sin(w*3.76f)*.042f;
            for(int i=0;i<Count;i++) {
                float u=i/(Count-1f);
                float wave=Sin(3.87f*w-u*7.51f)*(.047f+u*.237f)+Sin(2.31f*w-u*3.5f+.74f)*(.07f+u*.09f);
                float target=Clamp(wind+.065f*Sq(1-u)+gust+wave,-.12f,2.31f);
                if(i>0)target=Lerp(target,angle[i-1],.41f);
                if(!ready) {angle[i]=target;angularSpeed[i]=0;continue;}
                float frequency=26-16*u;
                float a=frequency*frequency*(target-angle[i])-1.46f*frequency*angularSpeed[i];
                angularSpeed[i]+=a*dt;
                angle[i]+=angularSpeed[i]*dt;
            }
            ready=true;
        }
    }
}
