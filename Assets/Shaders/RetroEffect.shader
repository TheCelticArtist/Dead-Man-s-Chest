Shader "DeadMansChest/Retro Effect"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off ZTest Always Cull Off Blend Off

        Pass
        {
            Name "RetroEffect"

            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            // Blit.hlsl gives the full screen vertex shader (Vert) and the screen image (_BlitTexture)
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            #pragma vertex Vert
            #pragma fragment Frag

            float _RetroEnabled;     // 0 = off, 1 = on
            float _RetroPixelSize;   // size of a "big pixel" in screen pixels (1 = no pixelation)
            float _RetroColorLevels; // shades per color channel
            float _RetroDithering;   // 0..1
            float _RetroScanlines;   // 0..1
            float _RetroNoise;       // 0..1
            float _RetroColorBleed;  // 0..1
            float _RetroWobble;      // 0..1
            float _RetroGamma;       // brightness option: 1 = normal, more = brighter (works also with the effect off)

            // 4x4 ordered dithering pattern
            static const float Bayer[16] =
            {
                 0.0,  8.0,  2.0, 10.0,
                12.0,  4.0, 14.0,  6.0,
                 3.0, 11.0,  1.0,  9.0,
                15.0,  7.0, 13.0,  5.0
            };

            float Random(float2 p)
            {
                return frac(sin(dot(p, float2(12.9898, 78.233))) * 43758.5453);
            }

            half3 SampleScreen(float2 uv)
            {
                return SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_PointClamp, uv).rgb;
            }

            // GAMMA: brightens (more than 1) or darkens (less than 1) the dark and middle tones.
            // Works on sRGB colors. If the value was never sent (0), it counts as 1 = no change.
            half3 ApplyGamma(half3 srgbColor)
            {
                float gamma = _RetroGamma > 0.001 ? _RetroGamma : 1.0;
                return pow(saturate(srgbColor), 1.0 / gamma);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv = input.texcoord;

                // Effect off: return the image as it is, with only the gamma
                if (_RetroEnabled < 0.5)
                {
                    half3 plain = LinearToSRGB(saturate(SampleScreen(uv)));
                    return half4(SRGBToLinear(ApplyGamma(plain)), 1.0);
                }

                // PIXEL SIZE: work on a smaller grid of "big pixels"
                float2 gridSize = _ScreenParams.xy / max(_RetroPixelSize, 1.0);
                float2 pixel = floor(uv * gridSize);

                // WOBBLE: the rows slide sideways with a slow wave, like a worn VHS tape
                float wobble = sin(pixel.y * 0.15 + _Time.y * 4.0) * _RetroWobble * 1.5;
                float2 pixelUV = (pixel + 0.5 + float2(wobble, 0.0)) / gridSize;

                // COLOR BLEED: red and blue are read a little to the sides
                float bleed = _RetroColorBleed * 1.5 / gridSize.x;
                half3 color;
                color.r = SampleScreen(pixelUV + float2(bleed, 0.0)).r;
                color.g = SampleScreen(pixelUV).g;
                color.b = SampleScreen(pixelUV - float2(bleed, 0.0)).b;

                // From here on we work in sRGB (the colors as they look on screen), like old consoles did
                color = LinearToSRGB(saturate(color));

                // GAMMA: brightness option, before the color levels so the dithering stays even
                color = ApplyGamma(color);

                // NOISE: grain that changes every frame
                float noise = Random(pixel + frac(_Time.y) * 100.0) - 0.5;
                color += noise * _RetroNoise * 0.3;

                // DITHERING + COLOR LEVELS: fewer shades per channel, mixed with an ordered pattern
                float levels = max(_RetroColorLevels, 2.0) - 1.0;
                uint2 cell = uint2(pixel) % 4;
                float dither = (Bayer[cell.y * 4 + cell.x] + 0.5) / 16.0 - 0.5;
                color = floor(color * levels + 0.5 + dither * _RetroDithering) / levels;

                // SCANLINES: every other row is darker
                if (fmod(pixel.y, 2.0) >= 1.0)
                    color *= 1.0 - _RetroScanlines * 0.6;

                return half4(SRGBToLinear(saturate(color)), 1.0);
            }
            ENDHLSL
        }
    }
}
