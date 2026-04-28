Shader "UI/TutorialMask"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (0,0,0,0.75)

        // 挖孔参数（屏幕空间，单位像素）
        _HoleCenter ("Hole Center (screen px)", Vector) = (0,0,0,0)
        _HoleSize   ("Hole Size (screen px)",   Vector) = (0,0,0,0)
        _HoleRadius ("Hole Corner Radius (px)", Float)  = 8

        // 边缘软化宽度（像素）
        _EdgeSoft ("Edge Softness (px)", Float) = 4

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags { "Queue"="Overlay" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }

        Stencil {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            struct appdata {
                float4 vertex : POSITION;
                float4 color  : COLOR;
                float2 uv     : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f {
                float4 vertex    : SV_POSITION;
                fixed4 color     : COLOR;
                float2 uv        : TEXCOORD0;
                float4 worldPos  : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            float4    _MainTex_ST;
            fixed4    _Color;
            float4    _HoleCenter;
            float4    _HoleSize;
            float     _HoleRadius;
            float     _EdgeSoft;
            float4    _ClipRect;

            v2f vert(appdata v) {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.worldPos = v.vertex;
                o.vertex   = UnityObjectToClipPos(v.vertex);
                o.uv       = TRANSFORM_TEX(v.uv, _MainTex);
                o.color    = v.color * _Color;
                return o;
            }

            // 带圆角矩形的 SDF
            float roundedBoxSDF(float2 p, float2 halfSize, float r) {
                float2 q = abs(p) - halfSize + r;
                return length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - r;
            }

            fixed4 frag(v2f i) : SV_Target {
                fixed4 col = i.color;
                col.a *= UnityGet2DClipping(i.worldPos.xy, _ClipRect);

                // 将当前像素转换到屏幕坐标
                float2 screenPos = float2(
                    i.vertex.x,
                    _ScreenParams.y - i.vertex.y   // 翻转 Y 与 Unity 屏幕坐标一致
                );

                float2 holeHalfSize = _HoleSize.xy * 0.5;
                float  dist = roundedBoxSDF(screenPos - _HoleCenter.xy, holeHalfSize, _HoleRadius);

                // dist<0 在孔内，dist>0 在孔外
                // 软边：在 [-EdgeSoft, EdgeSoft] 范围内做平滑过渡
                float alpha = smoothstep(-_EdgeSoft, _EdgeSoft, dist);

                col.a *= alpha;
                return col;
            }
            ENDCG
        }
    }
}