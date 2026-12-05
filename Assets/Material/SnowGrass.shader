Shader "Custom/SnowGrass"
{
    Properties
    {
        _Color ("Grass Color", Color) = (0.3, 0.6, 0.2, 1)
        _MainTex ("Grass Texture", 2D) = "white" {}
        _SnowColor ("Snow Color", Color) = (1, 1, 1, 1)
        _SnowAmount ("Snow Amount", Range(0, 1)) = 0.5
        _SnowSharp ("Edge Softness", Range(0.01, 0.5)) = 0.1
        _Glossiness ("Smoothness", Range(0, 1)) = 0.1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows
        #pragma target 3.0

        sampler2D _MainTex;
        fixed4 _Color, _SnowColor;
        half _SnowAmount, _SnowSharp, _Glossiness;

        struct Input
        {
            float2 uv_MainTex;
            float3 worldNormal;
        };

        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            fixed4 grass = tex2D(_MainTex, IN.uv_MainTex) * _Color;
            float up = dot(normalize(IN.worldNormal), float3(0, 1, 0));
            float threshold = 1 - _SnowAmount;
            float mask = smoothstep(threshold - _SnowSharp, threshold + _SnowSharp, up);
            o.Albedo = lerp(grass.rgb, _SnowColor.rgb, mask);
            o.Smoothness = _Glossiness;
        }
        ENDCG
    }
}