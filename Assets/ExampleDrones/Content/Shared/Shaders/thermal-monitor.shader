Shader "Custom/100X-RAY/ThermalVisionMonitor"
{
    Properties
    {
        [Header(RENDER SETTINGS)]
        [Space(5)]
        [NoScaleOffset] _RenderTex ("Render Texture", 2D) = "white" {}
        _Sharpness ("Sharpness", Range(0, 5)) = 2.5

        [Space(10)]

        [Header(DEPTH SETTINGS)]
        [Space(5)]
        _DepthColor ("Depth Color", Color) = (0.25, 0.25, 0.25, 1)
        _DepthBrightness ("Depth Intensity", Range(0, 5)) = 1.0

        [Space(10)]

        [Header(HOT SETTINGS)]
        [Space(5)]
        _HotColor ("Hot Color", Color) = (1.0, 1.0, 1.0, 0.75)
        _HotBrightness ("Hot Intensity", Range(0, 5)) = 1.0
    }
    SubShader
    {
        Cull Off 
        ZWrite Off
        ZTest Always

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0

            #include "UnityCG.cginc"

            struct appdata 
            { 
                float4 vertex : POSITION; 
                float2 uv : TEXCOORD0; 
            };

            struct v2f 
            { 
                float2 uv : TEXCOORD0; 
                float4 vertex : SV_POSITION; 
            };

            sampler2D _RenderTex;
            float4 _RenderTex_ST;
            float4 _RenderTex_TexelSize;
            
            half _Sharpness;
            half4 _DepthColor;
            half _DepthBrightness;
            half4 _HotColor;
            half _HotBrightness;

            // Стандартный перевод в градации серого
            inline float GetLuma(float3 rgb) 
            { 
                return dot(rgb, float3(0.2126, 0.7152, 0.0722)); 
            }

            // Получение размытой яркости для расчета контраста
            float GetBlurredLuma(float2 uv)
            {
                float2 offset = _RenderTex_TexelSize.xy * 2.0;
                float lumaAvg = GetLuma(tex2D(_RenderTex, uv).rgb);
                lumaAvg += GetLuma(tex2D(_RenderTex, uv + float2(offset.x, 0)).rgb);
                lumaAvg += GetLuma(tex2D(_RenderTex, uv + float2(-offset.x, 0)).rgb);
                lumaAvg += GetLuma(tex2D(_RenderTex, uv + float2(0, offset.y)).rgb);
                lumaAvg += GetLuma(tex2D(_RenderTex, uv + float2(0, -offset.y)).rgb);
                return lumaAvg / 5.0;
            }

            // Усиление контуров
            float ApplySharpness(float origLuma, float blurredLuma)
            {
                return origLuma + (origLuma - blurredLuma) * _Sharpness;
            }

            // Определение целей по зеленому каналу
            half GetTargetMask(float3 rgb)
            {
                half greenSurplus = rgb.g - (rgb.r + rgb.b) * 0.5;
                return smoothstep(0.1, 1.0, greenSurplus);
            }

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _RenderTex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                half4 centerColor = tex2D(_RenderTex, i.uv);
                
                // 1. Анализ яркости
                float origLuma = GetLuma(centerColor.rgb);
                float blurredLuma = GetBlurredLuma(i.uv);
                float enhancedLuma = ApplySharpness(origLuma, blurredLuma);

                // 2. Расчет базовой картинки (фон)
                float thermalBase = saturate((enhancedLuma / max(blurredLuma, 0.01)) * 0.5);
                half3 background = thermalBase * _DepthColor.rgb * _DepthBrightness;

                // 3. Выделение "зеленых" целей
                half targetMask = GetTargetMask(centerColor.rgb);
                
                // 4. Расчет цвета целей
                half3 hotTarget = saturate(enhancedLuma * _HotBrightness) * _HotColor.rgb;

                // 5. Финальное смешивание
                half3 finalRGB = lerp(background, hotTarget, targetMask);

                return fixed4(finalRGB, centerColor.a);
            }
            ENDCG
        }
    }
}