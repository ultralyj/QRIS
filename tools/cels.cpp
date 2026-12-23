// Read-only measurements of animation contact sheets. Flags ink in a gutter,
// measures the opaque silhouette, foot contact and the eye-line for registration.
// Pipe straight RGBA from ffmpeg. A palette test estimates the knot and shoe.
#include <cstdio>
#include <cstdlib>
#include <vector>
#include <cmath>
#include <algorithm>
using namespace std;
struct Bounds {
 int x=4096,y=4096,r=-1,b=-1,n=0;
 float sumX=0,sumY=0;
 void add(int i,int j){x=min(x,i);y=min(y,j);r=max(r,i);b=max(b,j);n++;sumX+=i;sumY+=j;}
 float cx(){return sumX/max(1,n);}
 float cy(){return sumY/max(1,n);}
};
int main(int argc,char **argv) {
 int w=atoi(argv[1]),h=atoi(argv[2]),cols=argc>3?atoi(argv[3]):4,rows=argc>4?atoi(argv[4]):2;
 int ty=argc>5?atoi(argv[5]):h/rows;
 vector<unsigned char> a(w*h*4);
 if(fread(a.data(),4,w*h,stdin)!=w*h)return 4;
 for(int n=0;n<rows*cols;n++){
  int l=w*(n%cols)/cols,t=n/cols*ty,r=w*(n%cols+1)/cols,b=(n/cols+1==rows?h:t+ty);
  Bounds shape,faint,feet,eye,head,strap,torso;
  for(int v=t;v<b;v++)for(int u=l;u<r;u++) {
   int o=4*(v*w+u),alpha=a[o+3];
   if(alpha>32)faint.add(u-l,v-t);
   if(alpha>=151)shape.add(u-l,v-t);
  }
  int height=shape.b-shape.y+1;
  for(int v=t;v<b;v++)for(int u=l;u<r;u++) {
   int o=4*(v*w+u),red=a[o],g=a[o+1],blue=a[o+2],alpha=a[o+3];
   if(alpha<151)continue;
   int x=u-l,y=v-t;
   float s=(y-shape.y)/float(height);
   if(y>shape.b-8)feet.add(x,y);
   if(s<.162f&&red>191&&g>114&&blue>81&&red>g*1.093f)eye.add(x,y);
   if(s<.071f)head.add(x,y);
   if(s>.285f&&s<.495f&&red>120&&red>2.06f*g&&g<99)strap.add(x,y);
   if(s>.24f&&s<.426f&&red>145&&red>1.2f*g&&g>74)torso.add(x,y);
  }
  printf("%d  %3d %3d %3d %3d h%3d  feet%3d:%3d eye%3.0f,%3.0f top%3.0f waist%3.0f,%3.0f body%3.0f  %d\n",
     n,shape.x,shape.y,shape.r,shape.b,height,feet.x,feet.r,eye.cx(),eye.cy(),head.cx(),strap.cx(),strap.cy(),torso.cx(),
     min(min(faint.x,r-l-faint.r),min(faint.y,b-t-faint.b)));
 }
}
