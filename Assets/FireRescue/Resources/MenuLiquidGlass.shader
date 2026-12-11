Shader "Hidden/FireRescue/MenuLiquidGlass"
{
    Properties { _MainTex ("Title Art", 2D) = "white" {} }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            // Positions and dimensions use the menu's 1920 × 1080 reference frame.
            float4 _LensRect[6];
            // Corner radius, panel relationship, touch energy, focus.
            float4 _LensStyle[6];
            float4 _LensLight[6];
            int _LensCount;
            static const float2 Frame = float2(1920, 1080);

            float DistanceToLens(float2 local, float2 halfSize, float radius)
            {
                float2 edge = abs(local) - halfSize + radius;
                return length(max(edge, 0)) + min(max(edge.x, edge.y), 0) - radius;
            }

            float3 ApplyLens(float3 baseColor, float2 pixel, float4 rect, float4 style, float2 light)
            {
                float2 local = pixel - rect.xy;
                float2 halfSize = rect.zw;
                if (any(abs(local) > halfSize + 30))
                    return baseColor;

                float distance = DistanceToLens(local, halfSize, style.x);
                float aa = max(fwidth(distance) * .65, .6);
                float coverage = 1 - smoothstep(-aa, aa, distance);
                float shadowDistance = DistanceToLens(local - float2(0, 7 + style.z * 3), halfSize, style.x);
                float shadow = exp(-max(0, shadowDistance) * .14) * .29;
                baseColor *= 1 - shadow;
                if (coverage <= 0)
                    return baseColor;

                float2 centerline = clamp(local, -halfSize + style.x, halfSize - style.x);
                float2 gradient = local - centerline;
                float2 normal = gradient * rsqrt(max(dot(gradient, gradient), 1e-3));
                float depth = max(-distance, 0);
                float rim = exp(-depth / (10 + 3 * style.z));
                float2 pulled = pixel - normal * rim * (18 + style.z * 13)
                    - (local / halfSize) * (2 + 3 * style.z);
                float2 uv = float2(pulled.x / Frame.x, 1 - pulled.y / Frame.y);
                float clearOnPress = smoothstep(.08, .86, style.z);
                float blurWidth = lerp(1.6, .25, clearOnPress);
                float2 blur = blurWidth / Frame;
                float3 backdrop = tex2D(_MainTex, uv).rgb * .34;
                backdrop += tex2D(_MainTex, uv + float2(blur.x, blur.y)).rgb * .165;
                backdrop += tex2D(_MainTex, uv + float2(-blur.x, blur.y)).rgb * .165;
                backdrop += tex2D(_MainTex, uv + float2(blur.x, -blur.y)).rgb * .165;
                backdrop += tex2D(_MainTex, uv - blur).rgb * .165;

                // Settings controls refract the panel they sit over. Menu buttons reveal the artwork directly.
                float3 glass = lerp(backdrop, float3(.91, .91, .91), .82 * step(.5, style.y));
                float lightFalloff = exp(-dot((pixel - light) / float2(116, 54), (pixel - light) / float2(116, 54)));
                float top = saturate(-normal.y * .82 - normal.x * .24 + .14);
                float edge = exp(-depth * .45);
                float reflection = rim * (.05 + .13 * top) + edge * (.23 + .32 * top);
                reflection += rim * .17 * style.z * lightFalloff;
                reflection += edge * style.w * .21;
                glass = lerp(glass, float3(1, 1, 1), saturate(reflection));
                glass *= 1 - rim * max(0, normal.y) * .13;
                return lerp(baseColor, glass, coverage);
            }

            fixed4 frag(v2f_img input) : SV_Target
            {
                float2 pixel = float2(input.uv.x, 1 - input.uv.y) * Frame;
                float3 color = tex2D(_MainTex, input.uv).rgb;
                [unroll] for (int i = 0; i < 6; i++)
                {
                    if (i < _LensCount)
                        color = ApplyLens(color, pixel, _LensRect[i], _LensStyle[i], _LensLight[i].xy);
                }
                return fixed4(color, 1);
            }
            ENDCG
        }
    }
}
