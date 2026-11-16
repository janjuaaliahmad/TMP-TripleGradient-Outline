// Three-stop linear gradient for TextMeshPro UI text.
// Same mobile SDF feature set as "TextMeshPro/Mobile/Distance Field"
// (face, outline, underlay). The fill is replaced per pixel so a middle
// stop can sit anywhere between the two ends. Bevel is not supported.
// Glow is a blurred copy of the letters blended behind the underlay, like a
// Figma drop shadow with no offset, rather than TMP's additive glow.
Shader "TextMeshPro/Mobile/Distance Field Triple Gradient" {

Properties {
	_FaceColor		    ("Face Color", Color) = (1,1,1,1)
	_FaceDilate			("Face Dilate", Range(-1,1)) = 0

	_OutlineColor	    ("Outline Color", Color) = (0,0,0,1)
	_OutlineWidth		("Outline Thickness", Range(0,1)) = 0
	_OutlineSoftness	("Outline Softness", Range(0,1)) = 0

	_UnderlayColor	    ("Border Color", Color) = (0,0,0,.5)
	_UnderlayOffsetX 	("Border OffsetX", Range(-1,1)) = 0
	_UnderlayOffsetY 	("Border OffsetY", Range(-1,1)) = 0
	_UnderlayDilate		("Border Dilate", Range(-1,1)) = 0
	_UnderlaySoftness 	("Border Softness", Range(0,1)) = 0

	// TMP's own glow names, so ShaderUtilities pads the mesh and sets _ScaleRatioB for them.
	_GlowColor			("Glow Color", Color) = (1, 0.85, 0.3, 0.75)
	_GlowOffset			("Glow Spread", Range(-1,1)) = 0
	_GlowOuter			("Glow Blur", Range(0,1)) = 0.5

	_WeightNormal		("Weight Normal", float) = 0
	_WeightBold			("Weight Bold", float) = .5

	_ShaderFlags		("Flags", float) = 0
	_ScaleRatioA		("Scale RatioA", float) = 1
	_ScaleRatioB		("Scale RatioB", float) = 1
	_ScaleRatioC		("Scale RatioC", float) = 1

	_MainTex			("Font Atlas", 2D) = "white" {}
	_TextureWidth		("Texture Width", float) = 512
	_TextureHeight		("Texture Height", float) = 512
	_GradientScale		("Gradient Scale", float) = 5
	_ScaleX				("Scale X", float) = 1
	_ScaleY				("Scale Y", float) = 1
	_PerspectiveFilter	("Perspective Correction", Range(0, 1)) = 0.875
	_Sharpness			("Sharpness", Range(-1,1)) = 0

	_VertexOffsetX		("Vertex OffsetX", float) = 0
	_VertexOffsetY		("Vertex OffsetY", float) = 0

	_ClipRect			("Clip Rect", vector) = (-32767, -32767, 32767, 32767)
	_MaskSoftnessX		("Mask SoftnessX", float) = 0
	_MaskSoftnessY		("Mask SoftnessY", float) = 0

	_StencilComp		("Stencil Comparison", Float) = 8
	_Stencil			("Stencil ID", Float) = 0
	_StencilOp			("Stencil Operation", Float) = 0
	_StencilWriteMask	("Stencil Write Mask", Float) = 255
	_StencilReadMask	("Stencil Read Mask", Float) = 255

	_CullMode			("Cull Mode", Float) = 0
	_ColorMask			("Color Mask", Float) = 15

	_GradColorA			("Gradient Color A", Color) = (0.553, 0.192, 0, 1)
	_GradColorB			("Gradient Color B", Color) = (0.275, 0.078, 0.047, 1)
	_GradColorC			("Gradient Color C", Color) = (0.553, 0.192, 0, 1)
	_GradStopA			("Gradient Stop A", Range(0, 1)) = 0
	_GradStopB			("Gradient Stop B", Range(0, 1)) = 0.5
	_GradStopC			("Gradient Stop C", Range(0, 1)) = 1
	_GradAxis			("Gradient Axis", Float) = 1

	// Fixed-percentage mode: each colour is a solid band [Stop, StopEnd];
	// only the gaps between bands blend.
	[Toggle] _GradFixedOn ("Fixed Percentage Bands", Float) = 0
	_GradStopAEnd		("Gradient Stop A End", Range(0, 1)) = 0
	_GradStopBEnd		("Gradient Stop B End", Range(0, 1)) = 0.5
	_GradStopCEnd		("Gradient Stop C End", Range(0, 1)) = 1
	[Toggle] _GradGammaBlend ("Blend In Gamma Space", Float) = 0

	[Toggle] _OutlineGradOn ("Outline Gradient", Float) = 0
	_OutlineGradA		("Outline Gradient A", Color) = (0.945, 0.514, 0.204, 1)
	_OutlineGradB		("Outline Gradient B", Color) = (0.776, 0.129, 0.369, 1)
	_OutlineStopA		("Outline Stop A", Range(0, 1)) = 0
	_OutlineStopB		("Outline Stop B", Range(0, 1)) = 1
	_OutlineStopAEnd	("Outline Stop A End", Range(0, 1)) = 0
	_OutlineStopBEnd	("Outline Stop B End", Range(0, 1)) = 1
}

SubShader {
	Tags
	{
		"Queue"="Transparent"
		"IgnoreProjector"="True"
		"RenderType"="Transparent"
	}

	Stencil
	{
		Ref [_Stencil]
		Comp [_StencilComp]
		Pass [_StencilOp]
		ReadMask [_StencilReadMask]
		WriteMask [_StencilWriteMask]
	}

	Cull [_CullMode]
	ZWrite Off
	Lighting Off
	Fog { Mode Off }
	ZTest [unity_GUIZTestMode]
	Blend One OneMinusSrcAlpha
	ColorMask [_ColorMask]

	Pass {
		CGPROGRAM
		#pragma vertex VertShader
		#pragma fragment PixShader
		#pragma multi_compile __ OUTLINE_ON
		#pragma multi_compile __ UNDERLAY_ON UNDERLAY_INNER
		#pragma multi_compile __ GLOW_ON

		#pragma multi_compile __ UNITY_UI_CLIP_RECT
		#pragma multi_compile __ UNITY_UI_ALPHACLIP

		#include "UnityCG.cginc"
		#include "UnityUI.cginc"

		// Declared here instead of TMPro_Properties.cginc: that include only
		// resolves for shaders sitting in TextMesh Pro/Shaders/.
		uniform sampler2D	_MainTex;
		uniform float		_TextureWidth;
		uniform float		_TextureHeight;
		uniform float		_GradientScale;
		uniform float		_ScaleX;
		uniform float		_ScaleY;
		uniform float		_PerspectiveFilter;
		uniform float		_Sharpness;
		uniform float		_VertexOffsetX;
		uniform float		_VertexOffsetY;
		uniform float		_WeightNormal;
		uniform float		_WeightBold;
		uniform float		_ScaleRatioA;
		uniform float		_ScaleRatioB;
		uniform float		_ScaleRatioC;
		uniform fixed4		_FaceColor;
		uniform float		_FaceDilate;
		uniform fixed4		_OutlineColor;
		uniform float		_OutlineWidth;
		uniform float		_OutlineSoftness;
		uniform fixed4		_UnderlayColor;
		uniform float		_UnderlayOffsetX;
		uniform float		_UnderlayOffsetY;
		uniform float		_UnderlayDilate;
		uniform float		_UnderlaySoftness;
		uniform fixed4		_GlowColor;
		uniform float		_GlowOffset;
		uniform float		_GlowOuter;
		uniform float4		_ClipRect;
		uniform float		_MaskSoftnessX;
		uniform float		_MaskSoftnessY;

		fixed4 _GradColorA;
		fixed4 _GradColorB;
		fixed4 _GradColorC;
		float _GradStopA;
		float _GradStopB;
		float _GradStopC;
		float _GradAxis;
		float _GradFixedOn;
		float _GradStopAEnd;
		float _GradStopBEnd;
		float _GradStopCEnd;
		float _GradGammaBlend;
		float _OutlineGradOn;
		fixed4 _OutlineGradA;
		fixed4 _OutlineGradB;
		float _OutlineStopA;
		float _OutlineStopB;
		float _OutlineStopAEnd;
		float _OutlineStopBEnd;

		struct vertex_t
		{
			UNITY_VERTEX_INPUT_INSTANCE_ID
			float4	vertex			: POSITION;
			float3	normal			: NORMAL;
			fixed4	color			: COLOR;
			float4	texcoord0		: TEXCOORD0;
			float2	texcoord1		: TEXCOORD1;
		};

		struct pixel_t
		{
			UNITY_VERTEX_INPUT_INSTANCE_ID
			UNITY_VERTEX_OUTPUT_STEREO
			float4	vertex			: SV_POSITION;
			fixed4	faceColor		: COLOR;
			fixed4	outlineColor	: COLOR1;
			float4	texcoord0		: TEXCOORD0;
			half4	param			: TEXCOORD1;
			half4	mask			: TEXCOORD2;
			float3	localPos		: TEXCOORD5;

		    // Packed rather than adding interpolators: target 2.5 allows only 8.
		    #if (UNDERLAY_ON | UNDERLAY_INNER | GLOW_ON)
			float4	texcoord1		: TEXCOORD3;	// xy: underlay UV, z: vertex alpha
			half4	layerParam		: TEXCOORD4;	// xy: underlay scale/bias, zw: glow scale/bias
		    #endif
		};

		float _UIMaskSoftnessX;
		float _UIMaskSoftnessY;
		int _UIVertexColorAlwaysGammaSpace;

		void SwapStop(inout float pa, inout half3 ca, inout float pb, inout half3 cb)
		{
			if (pa <= pb)
				return;

			float pt = pa;
			pa = pb;
			pb = pt;
			half3 ct = ca;
			ca = cb;
			cb = ct;
		}

		// gradUV is written per vertex by TmpTripleGradient (mesh uv2): the
		// vertex's normalised 0..1 position across the whole text block.
		// It lives in text-local space, so it is immune to canvas batching
		// and identical in Scene view, Game view and every canvas mode.
		float GradientT(float2 gradUV)
		{
			return saturate(_GradAxis > 0.5 ? gradUV.y : gradUV.x);
		}

		// Gamma-space blending. Colour properties arrive in linear light in a
		// Linear project; lerping there makes bright ends dominate and dark
		// middles collapse. Figma blends in sRGB, so optionally do the same.
		bool BlendInGamma()
		{
			return _GradGammaBlend > 0.5 && !IsGammaSpace();
		}

		half3 ToBlendSpace(half3 c)
		{
			return BlendInGamma() ? LinearToGammaSpace(c) : c;
		}

		half3 FromBlendSpace(half3 c)
		{
			return BlendInGamma() ? GammaToLinearSpace(c) : c;
		}

		half3 Blend(half3 a, half3 b, float k)
		{
			return FromBlendSpace(lerp(ToBlendSpace(a), ToBlendSpace(b), saturate(k)));
		}

		// Single-stop mode (Figma style): stops are points; every gap blends.
		half3 TripleGradientPoints(float t)
		{
			float p0 = _GradStopA;
			float p1 = _GradStopB;
			float p2 = _GradStopC;
			half3 c0 = _GradColorA.rgb;
			half3 c1 = _GradColorB.rgb;
			half3 c2 = _GradColorC.rgb;
			SwapStop(p0, c0, p1, c1);
			SwapStop(p1, c1, p2, c2);
			SwapStop(p0, c0, p1, c1);

			if (t <= p0)
				return c0;
			if (t >= p2)
				return c2;
			if (t <= p1)
				return Blend(c0, c1, (t - p0) / max(p1 - p0, 1e-5));
			return Blend(c1, c2, (t - p1) / max(p2 - p1, 1e-5));
		}

		// Fixed-percentage mode: each colour is a solid band [start, end] and
		// only the gaps between bands blend. Bands arrive pre-sorted from C#:
		// A.start <= A.end <= B.start <= B.end <= C.start <= C.end.
		half3 TripleGradientBands(float t)
		{
			half3 cA = _GradColorA.rgb;
			half3 cB = _GradColorB.rgb;
			half3 cC = _GradColorC.rgb;
			float aEnd = _GradStopAEnd;
			float bStart = _GradStopB;
			float bEnd = _GradStopBEnd;
			float cStart = _GradStopC;

			if (t <= aEnd)
				return cA;
			if (t < bStart)
				return Blend(cA, cB, (t - aEnd) / max(bStart - aEnd, 1e-5));
			if (t <= bEnd)
				return cB;
			if (t < cStart)
				return Blend(cB, cC, (t - bEnd) / max(cStart - bEnd, 1e-5));
			return cC;
		}

		half3 TripleGradient(float2 gradUV)
		{
			float t = GradientT(gradUV);
			return _GradFixedOn > 0.5 ? TripleGradientBands(t) : TripleGradientPoints(t);
		}

		half3 OutlineGradientPoints(float t)
		{
			float p0 = _OutlineStopA;
			float p1 = _OutlineStopB;
			half3 c0 = _OutlineGradA.rgb;
			half3 c1 = _OutlineGradB.rgb;
			SwapStop(p0, c0, p1, c1);

			if (t <= p0)
				return c0;
			if (t >= p1)
				return c1;
			return Blend(c0, c1, (t - p0) / max(p1 - p0, 1e-5));
		}

		half3 OutlineGradientBands(float t)
		{
			half3 cA = _OutlineGradA.rgb;
			half3 cB = _OutlineGradB.rgb;
			float aEnd = _OutlineStopAEnd;
			float bStart = _OutlineStopB;

			if (t <= aEnd)
				return cA;
			if (t < bStart)
				return Blend(cA, cB, (t - aEnd) / max(bStart - aEnd, 1e-5));
			return cB;
		}

		half3 OutlineGradient(float2 gradUV)
		{
			float t = GradientT(gradUV);
			return _GradFixedOn > 0.5 ? OutlineGradientBands(t) : OutlineGradientPoints(t);
		}

		pixel_t VertShader(vertex_t input)
		{
			pixel_t output;

			UNITY_INITIALIZE_OUTPUT(pixel_t, output);
			UNITY_SETUP_INSTANCE_ID(input);
			UNITY_TRANSFER_INSTANCE_ID(input, output);
			UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

			float bold = step(input.texcoord0.w, 0);

			float4 vert = input.vertex;
			vert.x += _VertexOffsetX;
			vert.y += _VertexOffsetY;
			float4 vPosition = UnityObjectToClipPos(vert);

			float2 pixelSize = vPosition.w;
			pixelSize /= float2(_ScaleX, _ScaleY) * abs(mul((float2x2)UNITY_MATRIX_P, _ScreenParams.xy));

			float scale = rsqrt(dot(pixelSize, pixelSize));
			scale *= abs(input.texcoord0.w) * _GradientScale * (_Sharpness + 1);
			if (UNITY_MATRIX_P[3][3] == 0) scale = lerp(abs(scale) * (1 - _PerspectiveFilter), scale, abs(dot(UnityObjectToWorldNormal(input.normal.xyz), normalize(WorldSpaceViewDir(vert)))));

			float weight = lerp(_WeightNormal, _WeightBold, bold) / 4.0;
			weight = (weight + _FaceDilate) * _ScaleRatioA * 0.5;

			float layerScale = scale;

			scale /= 1 + (_OutlineSoftness * _ScaleRatioA * scale);
			float bias = (0.5 - weight) * scale - 0.5;
			float outline = _OutlineWidth * _ScaleRatioA * 0.5 * scale;

			if (_UIVertexColorAlwaysGammaSpace && !IsGammaSpace())
			{
				input.color.rgb = UIGammaToLinear(input.color.rgb);
			}
			float opacity = input.color.a;
		    #if (UNDERLAY_ON | UNDERLAY_INNER | GLOW_ON)
			opacity = 1.0;
		    #endif

			fixed4 faceColor = fixed4(input.color.rgb, opacity) * _FaceColor;
			faceColor.rgb *= faceColor.a;

			fixed4 outlineColor = _OutlineColor;
			outlineColor.a *= opacity;
			outlineColor.rgb *= outlineColor.a;

		    #if GLOW_ON
			float glowScale = layerScale / (1 + ((_GlowOuter * _ScaleRatioB) * layerScale));
			float glowBias = (.5 - weight) * glowScale - .5 - ((_GlowOffset * _ScaleRatioB) * .5 * glowScale);
		    #endif

		    #if (UNDERLAY_ON | UNDERLAY_INNER)
			layerScale /= 1 + ((_UnderlaySoftness * _ScaleRatioC) * layerScale);
			float layerBias = (.5 - weight) * layerScale - .5 - ((_UnderlayDilate * _ScaleRatioC) * .5 * layerScale);

			float x = -(_UnderlayOffsetX * _ScaleRatioC) * _GradientScale / _TextureWidth;
			float y = -(_UnderlayOffsetY * _ScaleRatioC) * _GradientScale / _TextureHeight;
			float2 layerOffset = float2(x, y);
		    #endif

			float4 clampedRect = clamp(_ClipRect, -2e10, 2e10);
			float2 maskUV = (vert.xy - clampedRect.xy) / (clampedRect.zw - clampedRect.xy);

			output.vertex = vPosition;
			output.faceColor = faceColor;
			output.outlineColor = outlineColor;
			output.texcoord0 = float4(input.texcoord0.x, input.texcoord0.y, maskUV.x, maskUV.y);
			output.param = half4(scale, bias - outline, bias + outline, bias);
			output.localPos = float3(input.texcoord1.xy, sqrt(min(1.0, outline * 2)));
			const half2 maskSoftness = half2(max(_UIMaskSoftnessX, _MaskSoftnessX), max(_UIMaskSoftnessY, _MaskSoftnessY));
			output.mask = half4(vert.xy * 2 - clampedRect.xy - clampedRect.zw, 0.25 / (0.25 * maskSoftness + pixelSize.xy));
			#if (UNDERLAY_ON || UNDERLAY_INNER)
			output.texcoord1 = float4(input.texcoord0 + layerOffset, input.color.a, 0);
			output.layerParam.xy = half2(layerScale, layerBias);
			#endif
			#if GLOW_ON
			output.texcoord1.z = input.color.a;
			output.layerParam.zw = half2(glowScale, glowBias);
			#endif

			return output;
		}

		fixed4 PixShader(pixel_t input) : SV_Target
		{
			UNITY_SETUP_INSTANCE_ID(input);

			half faceA = max(input.faceColor.a, 1e-4);
			input.faceColor.rgb = TripleGradient(input.localPos.xy) * faceA;
			if (_OutlineGradOn > 0.5)
			{
				half outlineA = max(input.outlineColor.a, 1e-4);
				input.outlineColor.rgb = OutlineGradient(input.localPos.xy) * outlineA;
			}
			input.outlineColor = lerp(input.faceColor, input.outlineColor, input.localPos.z);

			half sdf = tex2D(_MainTex, input.texcoord0.xy).a;
			half d = sdf * input.param.x;
			half4 c = input.faceColor * saturate(d - input.param.w);

		    #ifdef OUTLINE_ON
			c = lerp(input.outlineColor, input.faceColor, saturate(d - input.param.z));
			c *= saturate(d - input.param.y);
		    #endif

		    #if UNDERLAY_ON
			d = tex2D(_MainTex, input.texcoord1.xy).a * input.layerParam.x;
			c += float4(_UnderlayColor.rgb * _UnderlayColor.a, _UnderlayColor.a) * saturate(d - input.layerParam.y) * (1 - c.a);
		    #endif

		    #if UNDERLAY_INNER
			half sd = saturate(d - input.param.z);
			d = tex2D(_MainTex, input.texcoord1.xy).a * input.layerParam.x;
			c += float4(_UnderlayColor.rgb * _UnderlayColor.a, _UnderlayColor.a) * (1 - saturate(d - input.layerParam.y)) * sd * (1 - c.a);
		    #endif

		    #if GLOW_ON
			// Eased like a Gaussian blur, so a wide glow fades out without a visible rim.
			half glow = smoothstep(0, 1, sdf * input.layerParam.z - input.layerParam.w);
			c += float4(_GlowColor.rgb * _GlowColor.a, _GlowColor.a) * glow * (1 - c.a);
		    #endif

		    #if UNITY_UI_CLIP_RECT
			half2 m = saturate((_ClipRect.zw - _ClipRect.xy - abs(input.mask.xy)) * input.mask.zw);
			c *= m.x * m.y;
		    #endif

		    #if (UNDERLAY_ON | UNDERLAY_INNER | GLOW_ON)
			c *= input.texcoord1.z;
		    #endif

		    #if UNITY_UI_ALPHACLIP
			clip(c.a - 0.001);
		    #endif

			return c;
		}
		ENDCG
	}
}
}
