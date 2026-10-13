// texture  R // outline  G // background  B // mask  A
// update 240604 HDR outline i.texcord3.w
// update 240702 pragma USE_UI + softmask https://github.com/olegknyazev/SoftMask
Shader "Gs/Shaders/Additive"
{
    Properties
    {
        _MainTex("MainTex", 2D) = "white" {}
        _Tiles("Tiles", Vector) = (1,1,0,15) // (x, y, startframe, fps)
        _OffsetSpeed("Offset Speed", Vector) = (0,0,0,0)
        [MaterialToggle] _isTexOffset ("Offset Texture Only", Float ) = 0
        _Emission("Emission", Float) = 2
        [HDR]_Color("Color", Color) = (1,1,1,1)
        [MaterialToggle] _UseChannel ("Use separated channel", Float ) = 0
        [Enum(RGB1,1, RGB255,255)] _ColorMode("Stream RGB Mode", Float) = 1
        [HDR]_OutlineColor("Outline Color", Color) = (1,1,1,1)
        [HDR]_BackgroundColor("Background Color", Color) = (0.5,0.5,0.5,1)
        [MaterialToggle] _Usedepth ("Use depth", Float ) = 0
        _Depthpower ("Depth power", Float ) = 1
        [Enum(Cull Off,0, Cull Front,1, Cull Back,2)] _CullMode("Culling", Float) = 0
        [HideInInspector] _texcoord( "", 2D ) = "white" {}

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255

        _ColorMask ("Color Mask", Float) = 15

        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
        
        // Soft Mask support
        [PerRendererData] _SoftMask("Mask", 2D) = "white" {}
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

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull[_CullMode]
        Lighting Off
        ZWrite Off
        ZTest LEqual
        Blend SrcAlpha One
        ColorMask [_ColorMask]

        Pass
        {
            Name "Default"
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0

            #pragma multi_compile_particles
            #pragma multi_compile_fog
            #include "UnityShaderVariables.cginc"

            #include "UnityCG.cginc"
            #include "UnityUI.cginc"
            
            // Soft Mask Support
            #include "Packages/com.olegknyazev.softmask/Assets/Shaders/Resources/SoftMask.cginc"

            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            
            // Soft Mask Support
            #pragma multi_compile __ SOFTMASK_SIMPLE SOFTMASK_SLICED SOFTMASK_TILED

            struct appdata_t
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float4 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                float4 texcoord1 : TEXCOORD1;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                float4 worldPosition : TEXCOORD4;
                UNITY_VERTEX_OUTPUT_STEREO
                UNITY_FOG_COORDS(1)
                #ifdef SOFTPARTICLES_ON
				    float4 projPos : TEXCOORD5;
                #endif
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
                float4 texcoord1 : TEXCOORD1;
                float4 texcoord3 : TEXCOORD3;
                SOFTMASK_COORDS(2)
            };

            #if UNITY_VERSION >= 560
            UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
            #else
				uniform sampler2D_float _CameraDepthTexture;
            #endif

            //Don't delete this comment
            // uniform sampler2D_float _CameraDepthTexture;

            uniform sampler2D _MainTex;
            uniform float4 _MainTex_ST;
            uniform sampler2D _Noise;
            uniform float4 _Noise_ST;
            uniform float4 _Tiles;
            uniform float4 _OffsetSpeed;
            uniform fixed _isTexOffset;
            uniform float4 _Color;
            uniform float4 _BackgroundColor;
            uniform float4 _OutlineColor;
            uniform float _ColorMode;
            uniform float _Emission;
            uniform fixed _Usedepth;
            uniform fixed _UseChannel;
            uniform float _Depthpower;
            fixed4 _TextureSampleAdd;
            float4 _ClipRect;

            v2f vert(appdata_t v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                UNITY_TRANSFER_INSTANCE_ID(v, o);

                o.worldPosition = v.vertex;
                o.vertex = UnityObjectToClipPos(o.worldPosition);
                #ifdef SOFTPARTICLES_ON
					o.projPos = ComputeScreenPos (o.vertex);
					COMPUTE_EYEDEPTH(o.projPos.z);
                #endif

                //o.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);

                o.color = v.color;
                o.texcoord = v.texcoord;
                o.texcoord1 = v.texcoord;
                o.texcoord3 = v.texcoord1;
                UNITY_TRANSFER_FOG(o, o.vertex);
                SOFTMASK_CALCULATE_COORDS(o, v.vertex) // Soft Mask Support
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float lp = 1;
                #ifdef SOFTPARTICLES_ON
                    float sceneZ = LinearEyeDepth (SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture, UNITY_PROJ_COORD(i.projPos)));
                    float partZ = i.projPos.z;
                    float fade = saturate ((sceneZ-partZ) / _Depthpower);
                    lp *= lerp(1, fade, _Usedepth);
                    i.color.a *= lp;
                #endif


                // --- FLIPBOOK ---
                float2 uv0_MainTex = i.texcoord.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                // customData1.x offset tile
                    float Tile = (_Time.y * _Tiles.w + _Tiles.z + i.texcoord3.x) % (_Tiles.x*_Tiles.y);
                    Tile = floor(fmod(Tile + float(0.00001), _Tiles.x * _Tiles.y));
                    float2 tileCount = float2(1.0, 1.0) / _Tiles.xy;
                    float tileY = floor((Tile + float(0.5)) * tileCount.x);
                    float tileX = (Tile - _Tiles.x * tileY);
                    float2 uvOffset = uv0_MainTex + (_Time.y * _OffsetSpeed.xy) % 1 + 1;
                float2 spriteUvOffset = uvOffset * tileCount % tileCount + float2(tileX, tileY) * tileCount;
                float2 spriteUv = (uv0_MainTex + float2(tileX, tileY)) * tileCount;
                // --- FLIPBOOK END ---

                float4 mainTexOffset = tex2D(_MainTex, spriteUvOffset);
                float4 mainTex = _isTexOffset ? tex2D(_MainTex, spriteUv) : mainTexOffset;

                // --- CHANNEL ---
                float3 olColor = mainTex.g * _OutlineColor.rgb * _OutlineColor.a;
                // main Color
                float3 txtColor = saturate(mainTexOffset.r - mainTex.g) * _Color.rgb * i.color * _Color.a;
                // background Color
                float3 bgColor = saturate(mainTex.b - mainTex.g - mainTexOffset.r) * _BackgroundColor.rgb * _BackgroundColor.a;
                float removeAlpha = saturate(
                    mainTex.g * (1 - _OutlineColor.a)
                    + saturate(mainTexOffset.r - mainTex.g) * (1 - _Color.a)
                    + saturate(mainTex.b - mainTex.g - mainTexOffset.r) * (1 - _BackgroundColor.a));
                float4 temp_output_channel_0 = float4(saturate(txtColor + olColor + bgColor).xyz, (mainTex.a - removeAlpha) * i.color.a);
                // --- CHANNEL END---

                float4 temp_output_noChannel_0 = mainTex * _Color * i.color;
                float4 finalResult = _UseChannel ? temp_output_channel_0 : temp_output_noChannel_0;
                fixed4 col = finalResult + _TextureSampleAdd;

                UNITY_APPLY_FOG_COLOR(i.fogCoord, col, fixed4(0,0,0,1));
                col.a *= SOFTMASK_GET_MASK(i); // Soft Mask Support

                #ifdef UNITY_UI_CLIP_RECT
                col.a *= UnityGet2DClipping(i.worldPosition.xy, _ClipRect);
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                clip (col.a - 0.001);
                #endif
                return col;
            }
            ENDCG
        }
    }
}