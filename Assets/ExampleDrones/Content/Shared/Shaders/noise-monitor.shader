Shader "Custom/100X-RAY/NoiseMonitor"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1) // Основной цвет (будет меняться в Image)
        
        _NoiseIntensity ("Noise Intensity", Range(0,10)) = 1
        _NoiseAlpha ("Noise Alpha", Range(0,1)) = 0.1
        _PixelSize ("Pixel Size", Float) = 256
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="True" }
        Cull Off ZWrite Off ZTest Always

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR; // Цвет из компонента Image
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR; // Передаем цвет во фрагментный шейдер
            };

            fixed4 _Color;
            float _NoiseIntensity;
            float _NoiseAlpha;
            float _PixelSize;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color * _Color; 
                return o;
            }

            float rand(float2 co)
            {
                return frac(sin(dot(co, float2(12.9898, 78.233))) * 43758.5453);
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 resolution = _ScreenParams.xy;
                float2 uvGrid = floor(i.uv * resolution / _PixelSize) * (_PixelSize / resolution);

                float seed = uvGrid.x + uvGrid.y * 57.0 + _Time.y;
                float n = rand(float2(seed, seed)) - 0.5;
                n *= _NoiseIntensity; 

                fixed4 finalColor = i.color;
                finalColor.rgb += n; // Добавляем шум к выбранному цвету
                
                finalColor.a *= _NoiseAlpha; 

                return finalColor;
            }
            ENDCG
        }
    }
}