Shader "QRIS/Ink"
{
    Properties
    {
        _MainTex ("Painting", 2D) = "white" {}
        _Grain ("Pigment", 2D) = "gray" {}
    }
    SubShader
    {
        Pass
        {
            Cull Off ZWrite Off ZTest Always
            Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
            CGPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "UnityCG.cginc"

            sampler2D _MainTex, _Grain;

            struct Stroke
            {
                float2 position : POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };
            struct Interpolant
            {
                float4 position : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
                float2 sheet : TEXCOORD1;
            };
            Interpolant Vert(Stroke v)
            {
                Interpolant o;
                o.position = float4(v.position * float2(.00125,-1.0/450) + float2(-1,1),0,1);
                o.sheet = v.position;
                #if !UNITY_UV_STARTS_AT_TOP
                    o.position.y *= -1;
                #endif
                o.color = v.color;
                o.uv = v.uv;
                return o;
            }

            // Separate ink recipes are batched by picture. UV never crosses
            // a recipe boundary within a triangle. All mixing here is in sRGB.
            half4 Frag(Interpolant i) : SV_Target
            {
                float2 uv = i.uv;
                half4 c = i.color;
                if (uv.x > 1.5)
                {
                    c.a *= tex2D(_MainTex,float2(uv.x-2,1-uv.y)).r;
                    return c;
                }
                if (uv.x >= -.1) return c * tex2D(_MainTex,float2(uv.x,1-uv.y));
                if (uv.x < -10) {
                    half4 wash=tex2D(_Grain,i.sheet/147.5);
                    half2 grain=tex2D(_Grain,(i.sheet+7*wash.rg)/396).rg;
                    half k=(wash.r-.5)*.217+(wash.g-.5)*.209+
                        (wash.a-.5)*.24+(grain.r-.5)*.27;
                    half water=smoothstep(.59,.99,grain.r*.44+wash.r*.56)*.25;
                    half3 stain=c.rgb*(1+k)+.47*k*half3(.76,.89,1);
                    c.rgb=lerp(c.rgb,lerp(stain,half3(1,.951,.87),water),uv.y);
                    return c;
                }
                if (uv.x < -7) return c;
                if (uv.x > -2.5)
                {
                    float2 pt = (uv + float2(1.5,-.5)) * 2;
                    half fall = saturate(1-length(pt));
                    c.a *= fall*fall*(fall+.22);
                    return c;
                }
                bool wash = uv.x > -4.5;
                float seed = floor(uv.y);
                float2 st = uv + float2(wash ? 4:6,-seed);
                float2 coord = st*.68 + float2(.231,.137)*seed;
                half2 n = tex2D(_Grain,coord).rg;
                half a = .58 + .47*n.r + .18*n.g;
                if (wash)
                {
                    half radius = length(st*2-1) + (n.r-.5)*.57 + (n.g-.5)*.18;
                    half edge = 1-smoothstep(.72,.94,radius);
                    c.a *= edge*saturate(a-.22+smoothstep(.57,.87,radius)*.31);
                    c.rgb *= 1.03-.18*smoothstep(.64,.88,radius);
                }
                else
                {
                    c.a *= saturate(a-.12);
                    c.rgb *= .78+.34*n.r+.10*n.g;
                }
                return c;
            }
            ENDCG
        }
    }
}
