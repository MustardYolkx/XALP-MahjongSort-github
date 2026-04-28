Shader "Custom/SpriteDissolve_Pro"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        
        [Header(Dissolve Settings)]
        _NoiseTex ("Noise Texture (Shape)", 2D) = "white" {} // 噪点图
        _DissolveAmount ("Dissolve Amount", Range(0, 1)) = 0 // 消失进度
        
        [Header(Edge Settings)]
        _EdgeWidth ("Edge Width", Range(0, 0.2)) = 0.05
        [HDR] _EdgeColor ("Edge Color", Color) = (1, 2, 5, 1)

        [HideInInspector] _RendererColor ("RendererColor", Color) = (1,1,1,1)
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex   : SV_POSITION;
                fixed4 color    : COLOR;
                float2 texcoord : TEXCOORD0; // 主纹理UV
                float2 noiseUV  : TEXCOORD1; // 修正后的噪声UV
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _MainTex_TexelSize; // Unity内置：z=宽, w=高

            sampler2D _NoiseTex;
            float4 _NoiseTex_ST; // 必须对应面板上的 Tiling/Offset

            fixed4 _Color;
            float _DissolveAmount;
            float _EdgeWidth;
            fixed4 _EdgeColor;

            v2f vert(appdata_t IN)
            {
                v2f OUT;
                OUT.vertex = UnityObjectToClipPos(IN.vertex);
                OUT.texcoord = IN.texcoord;
                
                // --- 核心：自动比例修正逻辑 ---
                // 计算图片的宽高比
                float aspect = _MainTex_TexelSize.z / _MainTex_TexelSize.w;
                
                // 获取材质面板上的 Tiling 和 Offset
                float2 uv = TRANSFORM_TEX(IN.texcoord, _NoiseTex);
                
                // 抵消拉伸：如果宽大于高，就让UV的X轴反向拉伸
                uv.x = uv.x * aspect;
                
                OUT.noiseUV = uv;
                OUT.color = IN.color * _Color;
                return OUT;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                fixed4 mainColor = tex2D(_MainTex, IN.texcoord);
                
                // 采样噪声图
                float noise = tex2D(_NoiseTex, IN.noiseUV).r;

                // 溶解裁切
                clip(noise - _DissolveAmount);

                // 边缘颜色计算
                float edge = step(noise, _DissolveAmount + _EdgeWidth);
                fixed4 finalColor = lerp(mainColor, _EdgeColor, edge);

                // 保持原图透明度
                finalColor.a = mainColor.a;
                finalColor.rgb *= IN.color.rgb;
                
                // Sprite 渲染必须的 Alpha 预乘
                finalColor.rgb *= finalColor.a;

                return finalColor;
            }
            ENDCG
        }
    }
}