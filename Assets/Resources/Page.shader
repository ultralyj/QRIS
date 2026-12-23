Shader "QRIS/Paper"
{
    Properties
    {
        [PerRendererData] _MainTex ("Ink", 2D) = "white" {}
        _Grain ("Dry grain", 2D) = "gray" {}
        _Look ("Time, saturation, exposure, edge", Vector) = (0,1,1,.09)
        _Wash ("Bloom Centre", Vector) = (.5,.5,0,0)
        _Halo ("Resonance", Vector) = (.5,.5,0,0)
        _Water ("Water tint, waterline", Vector) = (.2,.4,.5,2)
    }
    SubShader
    {
        Tags { "Queue"="Overlay" "RenderType"="Opaque" }
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "UnityCG.cginc"
            sampler2D _MainTex, _Grain;
            float4 _Look, _Water, _Wash, _Halo;
            struct Corners
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };
            struct Interpolant
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
            };
            Interpolant Vert(Corners v)
            {
                Interpolant o;
                o.position = UnityObjectToClipPos(v.vertex);
                o.uv = float2(v.uv.x,1-v.uv.y);
                return o;
            }

            half4 Frag(Interpolant i) : SV_Target
            {
                float2 uv = i.uv;
                float t = _Look.x, h = _Water.w;
                half3 col = tex2D(_MainTex,uv).rgb;
                if (uv.y > h)
                {
                    float d=uv.y-h, scale=min(1,d*21);
                    float2 n=tex2D(_Grain,float2(uv.x*.79+t*.02,d*14-t*.052)).rg-.5;
                    float2 st=uv+float2(n.x*.044*scale+sin(d*218+t*1.6)*.0022,
                                        -d*2.06+(n.y*.032+n.x*.027)*scale);
                    half3 reflection=tex2D(_MainTex,st).rgb;
                    col=lerp(lerp(reflection,col,.25),_Water.rgb,.35+min(.52,d*1.53));
                    float foam=smoothstep(.11,.39,n.x)*smoothstep(.05,.25,n.y);
                    col+=half3(.84,.92,.97)*(.17*foam+.14*(1-smoothstep(0,.0028,d)));
                }
                half g=dot(col,half3(.254,.655,.091));
                col=lerp(g*half3(1.02,1.012,.979),col,_Look.y);
                half2 q=uv-.5;
                col*=_Look.z*(1-dot(q,q)*_Look.w);
                if (_Halo.w>0 || _Wash.z>0)
                {
                    // Large blooms flow along the paper fibres. At the wet rim
                    // the pigment settles into a narrow band of darker colour.
                    float2 fibre=tex2D(_Grain,uv*float2(.56,.36)+.19).rg-.5;
                    float spot=tex2D(_Grain,uv*float2(1.18,.75)+fibre*.034).r-.5;
                    float stain=fibre.x*.211 + fibre.y*.037 + spot*.052;
                    if (_Halo.w>0)
                    {
                        float dist=length((uv-_Halo.xy)*float2(1,.5625));
                        float delta=dist+stain*.46-_Halo.z*.876;
                        float rim=1-smoothstep(0,.067,abs(delta));
                        float wet=1-smoothstep(-.15,.11,delta);
                        half tone=dot(col,half3(.25,.66,.09));
                        col+=(col-tone)*(_Halo.w*.41*wet);
                        col+=half3(.16,.117,.059)*(_Halo.w*rim);
                    }
                    if (_Wash.z>0)
                    {
                        float distanceToCentre=length((uv-_Wash.xy)*float2(1,.61));
                        float reach=lerp(-.238,1.072,_Wash.w>0?_Wash.z:1-_Wash.z);
                        float delta=(reach-distanceToCentre+stain)*_Wash.w;
                        float edge=1-smoothstep(.0,.096,abs(delta+.031));
                        float amount=smoothstep(-.085,.066,delta);
                        if (_Wash.w==0) {amount=smoothstep(0,1,_Wash.z);edge=0;}
                        half3 white=half3(1,.969,.906)+fibre.x*.043+fibre.y*.024;
                        col=lerp(col,white,amount);
                        col*=1-edge*.044;
                    }
                }
                half2 dry=tex2D(_Grain,i.position.xy/512).ba-.5;
                col+=dry.x*.034+dry.y*.019;
                #ifndef UNITY_COLORSPACE_GAMMA
                    col = GammaToLinearSpace(saturate(col));
                #endif
                return half4(col,1);
            }
            ENDCG
        }
    }
}
