#include <metal_stdlib>
using namespace metal;
struct Vertex { packed_float2 p; uchar4 tint; packed_float2 uv; };
struct VSOut { float4 position [[position]]; float2 uv; half4 tint;float2 sheet; };

vertex VSOut ink_vertex(uint id [[vertex_id]],const device Vertex *points [[buffer(0)]]) {
    Vertex v=points[id];
    return { float4(float2(v.p)/float2(800,-450)+float2(-1,1),0,1), v.uv, half4(v.tint)/255.h, float2(v.p) };
}
constexpr sampler brushSampler(filter::linear, address::clamp_to_edge, mip_filter::linear);
constexpr sampler repeatSampler(filter::linear, address::repeat);
fragment half4 ink_fragment(VSOut in [[stage_in]], texture2d<half> pic [[texture(0)]],
                           texture2d<half> grain [[texture(1)]]) {
    float2 uv=in.uv;
    half4 tint=in.tint;
    if(uv.x>1.5f) { tint.a*=pic.sample(brushSampler,uv-float2(2,0)).r;return tint; }
    if(uv.x>=-.1f) return pic.sample(brushSampler,uv)*tint;
    if(uv.x < -10) {
        half4 wash=grain.sample(repeatSampler,in.sheet/147.5f);
        half2 g=grain.sample(repeatSampler,(in.sheet+7*float2(wash.rg))/396.f).rg;
        half k=(wash.r-.5h)*.217h+(wash.g-.5h)*.209h+(wash.a-.5h)*.24h+(g.r-.5h)*.27h;
        half water=smoothstep(.59h,.99h,g.r*.44h+wash.r*.56h)*.25h;
        half3 stain=tint.rgb*(1.h+k)+.47h*k*half3(.76,.89,1);
        tint.rgb=mix(tint.rgb,mix(stain,half3(1,.951,.87),water),half(uv.y));
        return tint;
    }
    if(uv.x < -7) return tint;
    if(uv.x > -2.5) {
        float2 pt=(uv+float2(1.5,-.5))*2;
        half fall=saturate(1.h-half(length(pt)));
        tint.a*=fall*fall*(fall+.22h);
        return tint;
    }
    bool plume=uv.x>-4.5;
    float s=floor(uv.y);
    float2 st=(uv+float2(plume?4:6,-s));
    float2 coord=st*.68f + float2(s*.231f,s*.137f);
    half2 n=grain.sample(repeatSampler,coord).rg;
    half a=.58h + .47h*n.r+.18h*n.g;
    if(plume) {
        half radius=half(length(st*2-1)) + (n.r-.5h)*.57h+(n.g-.5h)*.18h;
        half edge=1.h-smoothstep(.72h,.94h,radius);
        tint.a*=edge*saturate(a-.22h+smoothstep(.57h,.87h,radius)*.31h);
        tint.rgb*=1.03h-.18h*smoothstep(.64h,.88h,radius);
    } else {
        tint.a*=saturate(a-.12h);
        tint.rgb*=.78h+.34h*n.r+.10h*n.g;
    }
    return tint;
}
struct PostOut { float4 position [[position]]; float2 uv; };
struct Uniforms { float4 look; float4 water; float4 wash; float4 halo; };
vertex PostOut page_vertex(uint id [[vertex_id]]) {
    float2 uv=float2((id<<1)&2,id&2);
    return { float4(uv*float2(2,-2)+float2(-1,1),0,1), uv };
}
fragment half4 page_fragment(PostOut in [[stage_in]],texture2d<half> scene [[texture(0)]],
                             texture2d<half> grain [[texture(1)]], constant Uniforms &u [[buffer(0)]]) {
    float2 uv=in.uv;
    float t=u.look.x, h=u.water.w;
    half3 col=scene.sample(brushSampler,uv).rgb;
    if(uv.y>h) {
        float d=uv.y-h, scale=min(1.f,d*21.f);
        float2 n=float2(grain.sample(repeatSampler,float2(uv.x*.79+t*.02,d*14-t*.052)).rg)-.5;
        float2 st=uv+float2(n.x*.044f*scale+sin(d*218+t*1.6f)*.0022f,
                              -d*2.06f+(n.y*.032f+n.x*.027f)*scale);
        half3 r=scene.sample(brushSampler,st).rgb;
        half3 lake=half3(u.water.rgb);
        col=mix(mix(r,col,.25h),lake,half(.35+min(.52,d*1.53)));
        float foam=smoothstep(.11f,.39f,n.x)*smoothstep(.05f,.25f,n.y);
        col+=half3(.84h,.92h,.97h)*half(.17f*foam+.14f*(1-smoothstep(0.f,.0028f,d)));
    }
    half g=dot(col,half3(.254h,.655h,.091h));
    col=mix(g*half3(1.02h,1.012h,.979h),col,half(u.look.y));
    half2 q=half2(uv-.5);
    col*=half(u.look.z)*(1.h-dot(q,q)*half(u.look.w));
    if (u.halo.w>0 || u.wash.z>0)
    {
        // Large blooms flow along the paper fibres. At the wet rim
        // the pigment settles into a narrow band of darker colour.
        float2 fibre=float4(grain.sample(repeatSampler,uv*float2(.56,.36)+.19)).rg-.5;
        float spot=float4(grain.sample(repeatSampler,uv*float2(1.18,.75)+fibre*.034)).r-.5;
        float stain=fibre.x*.211 + fibre.y*.037 + spot*.052;
        if (u.halo.w>0)
        {
            float dist=length((uv-u.halo.xy)*float2(1,.5625));
            float delta=dist+stain*.46-u.halo.z*.876;
            float rim=1-smoothstep(0.f,.067,abs(delta));
            float wet=1-smoothstep(-.15,.11,delta);
            half tone=dot(col,half3(.25,.66,.09));
            col+=(col-tone)*(u.halo.w*.41*wet);
            col+=half3(.16,.117,.059)*(u.halo.w*rim);
        }
        if (u.wash.z>0)
        {
            float distanceToCentre=length((uv-u.wash.xy)*float2(1,.61));
            float reach=mix(-.238f,1.072f,u.wash.w>0?u.wash.z:1-u.wash.z);
            float delta=(reach-distanceToCentre+stain)*u.wash.w;
            float edge=1-smoothstep(.0,.096,abs(delta+.031));
            float amount=smoothstep(-.085,.066,delta);
            if (u.wash.w==0) {amount=smoothstep(0.f,1.f,u.wash.z);edge=0;}
            half3 white=half3(1,.969,.906)+fibre.x*.043+fibre.y*.024;
            col=mix(col,white,half(amount));
            col*=1-edge*.044;
        }
    }
    half2 n=grain.sample(repeatSampler,in.position.xy/512.f).ba-.5h;
    col+=n.x*.034h+n.y*.019h;
    return half4(col,1.h);
}
