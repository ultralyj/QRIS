using System;
using static System.MathF;
using static Qris.Q;
namespace Qris
{
    public sealed partial class Painter
    {
        void Truss(float length,float h)
        {
            for(int j=0;j<15;j++) {
                float x=j*length/15-length*.5f;
                d.Line(x,-h+22,x+length/15,-h+6,2,mid);
                d.Line(x,-h+6,x+length/15,-h+22,2,mid);
            }
            d.Fill(-length/2,-h+22,length,5,night);
        }
        void TrainStop(Prop a)
        {
            float h=332,w=648;
            Ink col=night.To(mid,.3f);
            d.Gradient(-w/2,-h,w,283,col.Alpha(.46f),Cream.Alpha(0));
            for(int k=-1;k<=1;k+=2) {
                float x=211*k;
                d.Fill(x-7,-h,14,h,col);
                d.Taper((x,-h+84),(x-k*89,-h+9),8,12,col,col);
                d.Taper((x,-h+72),(x+k*75,-h+18),8,7,col,col);
                d.Fill(x-13,-41,26,41,night);
                d.Line(x+2,-h+12,x+2,-43,1.4f,mid);
                d.Fill(x-12,-58,24,2.8f,shine);
                d.Fill(x-12,-46,24,5,Gold);
                d.Line(82*k,-h,82*k,-h+69,2,night);
                d.Glow(81*k,-h+32,180,90,shine.Alpha(.53f));
            }
            d.Fill(-331,-h-7,662,14,night);d.Fill(-327,-h-10,654,3,Gold);
            Truss(w,h);
            d.Fill(-115,-h+62,230,61,night);
            d.Fill(-107,-h+67,214,2,shine);
            bool boarding=s.id==4&&a.bit>0;
            d.Text(s.id==4?(boarding?"杭州东 → 上海虹桥":a.x>7000?"上海虹桥":"杭州东"):s.id==3?"罗山路":"临港",
                0,-h+91,boarding?19:24,Cream,boarding?2.2f:5);
            d.Curve((-769,-328),(-526,-301),(-471,-304),(-211,-326),1.5f,night.Alpha(.7f));
            d.Curve((211,-326),(385,-302),(485,-264),(769,-327),1.42f,night.Alpha(.7f));
            if(a.bit==0)Bench(-152,0);
            if(a.bit!=0) {
                d.Line(260,-245,260,-12,6,night);d.Fill(240,-236,40,96,night);
                for(int j=0;j<2;j++) {
                    bool on=(p.flags&a.bit)!=0;
                    Ink i=(j==1)==on?(on?0x83eac0:Vermilion):mid;
                    d.Dot(260,-211+j*43,13,i);d.Glow(260,-211+j*43,51,i.Alpha(.59f));
                }
            }
        }
        void Shelter()
        {
            d.Gradient(-129,-238,258,235,mid.Alpha(.72f),mid.Alpha(.21f));
            for(int j=-1;j<=1;j+=2) {
                d.Fill(130*j-6,-238,12,240,night);
                d.Line(130*j,-194,171*j,-233,6,night);
                Lamp(164*j,-176,.58f,1,0,j);
            }
            d.Fill(-198,-249,396,18,night);d.Fill(-196,-254,392,4,Gold);
            d.Fill(-113,-232,226,5,Butter);
            d.Glow(0,-211,253,209,shine.Alpha(.74f));
            Bench(-84,0);
        }
        void Bench(float x,float y)
        {
            d.Fill(x,y-41,158,8,night);
            for(int j=0;j<3;j++)d.Fill(x+2,y-75+j*11,154,8,mid);
            for(int j=0;j<2;j++)d.Fill(x+19+113*j,y-78,6,78,night);
        }
        void Boxes()
        {
            for(int j=0;j<3;j++) {
                float x=j==2?4:j*76,y=j==2?-104:-52;
                d.Fill(x,y,74,52,j==1?0xa56542:0xe0a762);
                d.Line(x+37,y,x+37,y+52,6,0xfad18e);d.Fill(x+7,y+14,16,8,Cream);
                d.Stain(x,y,74,52,night.Alpha(.19f),j+1);
            }
            d.Line(87,-87,87,-51,3,Gold);d.Line(107,-87,107,-51,3,Gold);
            d.Line(85,-87,109,-87,5,night);
        }
        void Rooftop(int n,float awake)
        {
            d.Fade(.92f);
            d.Fill(34,-367,401,367,mid);
            d.Stain(34,-367,401,367,night.Alpha(.48f),14);
            d.Fill(19,-378,431,12,night);
            for(int j=0;j<3;j++) {
                float x=57+124*j;
                d.Fill(x,-316,105,176,night);
                d.Gradient(x+6,-309,93,164,awake>0?shine:mid,awake>0?Porcelain:leaf.To(mid,.64f));
                if(awake>0)d.Glow(x+50,-251,172,188,Butter.Alpha(.66f));
                d.Line(x+53,-311,x+53,-142,5,night); d.Fill(x,-259,105,5,night);
                d.Fill(x-9,-144,126,9,night);
                if(j==1){ d.Fill(x+64,-169,22,27,0xb96a4a);Spray(x+77,-168,3,-42,.62f,mid,leaf,n); }
            }
            d.Fill(92,-470,7,92,night);d.Line(73,-453,179,-476,3,mid);
            for(int j=0;j<6;j++)d.Line(83+j*16,-463-j*3,87+j*16,-438-j*3,2,night);
            d.Fill(318,-446,72,72,mid);
            d.Oval(354,-446,37,9,night);
            for(int j=0;j<3;j++)d.Fill(313,-432+j*19,82,3,Gold);
            for(int j=0;j<2;j++)Ivy(50+j*370,-365,211,leaf,n+j);
            d.Pop();
        }
        void Home(int n) => Luoshan(n);
        void Sprout(float x,float y,float size,int n)
        {
            d.At(x,y,size);
            d.Taper((0,0),(0,-33),26,39,mid,0xa35534);
            d.Fill(-21,-39,42,7,0xc4774d);
            for(int j=-1;j<2;j++)Spray(0,-38,j*27,-52-Hash(n+j)*40,.66f,night,leaf,n+j);
            d.Pop();
        }
        void Tea()
        {
            d.Fill(-247,-291,489,292,night);
            d.Gradient(-223,-254,444,254,0x9e4230,0xfbaa55);
            for(int j=0;j<23;j++)d.Fill(-220+j*19,-245,6,246,night.Alpha(.88f));
            for(int j=0;j<7;j++)d.Fill(-228,-245+j*41,457,4,mid);
            Eaves(-275,-293,550,night,23,true);
            for(int i=-1;i<2;i+=2) {
                d.Fill(i*232-7,-282,14,284,mid);
                Lamp(i*207,-203,.88f,1,0,i*21);
            }
            d.Glow(0,-90,293,231,shine.Alpha(.48f));
            d.Fill(-81,-102,184,103,night);d.Fill(-90,-109,202,12,mid);
            d.Oval(0,-111,68,5,Porcelain);d.Gem(35,-116,7,11,Vermilion);
        }
        void Camera()
        {
            d.Taper((0,-72),(-27,0),3,1.2f,night,night);
            d.Taper((0,-72),(27,0),3,1.2f,night,night);
            d.Taper((0,-72),(0,0),3,1.2f,night,night);
            d.Fill(-17,-90,34,21,night); d.Fill(-9,-94,17,5,night);
            d.Dot(0,-80,9,mid); d.Dot(0,-80,6,night);
            d.Dot(2,-82,2.5f,Porcelain);d.Dot(12,-86,1.5f,Amber);
        }
        void Camp()
        {
            d.At(-172,0,1);Camera();d.Pop();
            d.Fill(175,-32,92,31,mid);d.Fill(177,-36,89,6,Cream);
            d.Fill(187,-55,14,23,shine);d.Fill(187,-62,14,7,night);
            Lamp(234,-69,.43f,1,.1f,68);
            d.Glow(234,-32,160,109,shine.Alpha(.49f));
            d.Glow(0,-120,203,203,Porcelain.Alpha(.14f));
        }
        void LowClouds(int n)
        {
            for(int j=0;j<18;j++)d.Wash(-1500+j*174,20+22*Cos(t+j),280,73,mid.Alpha(.52f),j);
        }
    }
}
