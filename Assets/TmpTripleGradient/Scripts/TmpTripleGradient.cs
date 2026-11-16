using TMPro;
using UnityEngine;

/// <summary>
/// Three-stop fill for a <see cref="TMP_Text"/>. TextMeshPro's own gradient only has
/// two ends (or four corners), so a middle colour has to be evaluated in the shader.
/// Stops are percentages along the whole text block, matching a Figma linear gradient.
/// </summary>
[ExecuteAlways]
[DisallowMultipleComponent]
[RequireComponent(typeof(TMP_Text))]
public class TmpTripleGradient : MonoBehaviour
{
    public enum Axis
    {
        [InspectorName("Horizontal (left → right)")]
        Horizontal = 0,
        [InspectorName("Vertical (bottom → top)")]
        Vertical = 1,
    }

    public enum OutlineMode
    {
        Off = 0,
        Solid = 1,
        Gradient = 2,
    }

    public enum ShadowMode
    {
        Off = 0,
        [InspectorName("Outer (drop shadow)")]
        Outer = 1,
        Inner = 2,
    }

    private const string ShaderName = "TextMeshPro/Mobile/Distance Field Triple Gradient";

    [SerializeField] private Axis _axis = Axis.Vertical;

    [Tooltip("Off: one gradient spans the whole text, however many lines it has.\n" +
             "On: every line gets its own full gradient.")]
    [SerializeField] private bool _perLineGradient;

    [Tooltip("Off: each colour is a Figma-style stop; neighbours blend.\n" +
             "On: each colour holds a solid range; only the gaps blend.")]
    [SerializeField] private bool _enableFixedPercentage;

    [Tooltip("Match Figma / Photoshop blending so a dark middle colour doesn't collapse to a thin line.")]
    [SerializeField] private bool _gammaSpaceBlend;

    [SerializeField] private Color _colorA = new Color(0.553f, 0.192f, 0f, 1f);
    [SerializeField] [Range(0f, 100f)] private float _stopAPercent = 0f;
    [SerializeField] [Range(0f, 100f)] private float _stopAEndPercent = 0f;

    [SerializeField] private Color _colorB = new Color(0.275f, 0.078f, 0.047f, 1f);
    [SerializeField] [Range(0f, 100f)] private float _stopBPercent = 50f;
    [SerializeField] [Range(0f, 100f)] private float _stopBEndPercent = 50f;

    [SerializeField] private Color _colorC = new Color(0.553f, 0.192f, 0f, 1f);
    [SerializeField] [Range(0f, 100f)] private float _stopCPercent = 100f;
    [SerializeField] [Range(0f, 100f)] private float _stopCEndPercent = 100f;
    [SerializeField] [Range(-1f, 1f)] private float _faceDilate;

    [SerializeField] private OutlineMode _outlineMode = OutlineMode.Off;
    [SerializeField] private Color _outlineColor = Color.black;
    [SerializeField] [Range(0f, 1f)] private float _outlineThickness;
    [SerializeField] [Range(0f, 1f)] private float _outlineSoftness;
    [SerializeField] [HideInInspector] private bool _gradientOutline;
    [SerializeField] [HideInInspector] private bool _outlineModeSet;
    [SerializeField] private Color _outlineGradientA = new Color(0.945f, 0.514f, 0.204f, 1f);
    [SerializeField] [Range(0f, 100f)] private float _outlineStopAPercent;
    [SerializeField] [Range(0f, 100f)] private float _outlineStopAEndPercent;
    [SerializeField] private Color _outlineGradientB = new Color(0.776f, 0.129f, 0.369f, 1f);
    [SerializeField] [Range(0f, 100f)] private float _outlineStopBPercent = 100f;
    [SerializeField] [Range(0f, 100f)] private float _outlineStopBEndPercent = 100f;

    [SerializeField] private ShadowMode _shadow = ShadowMode.Off;
    [SerializeField] private Color _shadowColor = new Color(0f, 0f, 0f, 0.5f);
    [SerializeField] [Range(-1f, 1f)] private float _shadowOffsetX;
    [SerializeField] [Range(-1f, 1f)] private float _shadowOffsetY;
    [SerializeField] [Range(-1f, 1f)] private float _shadowDilate;
    [SerializeField] [Range(0f, 1f)] private float _shadowSoftness;

    [SerializeField] private bool _glow;
    [SerializeField] private Color _glowColor = new Color(1f, 0.85f, 0.3f, 0.75f);
    [SerializeField] [Range(-1f, 1f)] private float _glowDilate;
    [SerializeField] [Range(0f, 1f)] private float _glowSoftness = 0.5f;

    [Header("Curve")]
    [Tooltip("Bend the text along an arc (title / banner style). Glyphs are offset and rotated per character.")]
    [SerializeField] private bool _curve;

    [Tooltip("Arc height as a percentage of the text width. Positive arches up (ends lower than the middle), negative sags.")]
    [SerializeField] [Range(-100f, 100f)] private float _curveHeightPercent = 20f;

    [Tooltip("Rotate each glyph to follow the arc's tangent. Off keeps letters upright and only shifts them.")]
    [SerializeField] private bool _curveRotateGlyphs = true;

    [SerializeField] [HideInInspector] private bool _styleCaptured;

    private TMP_Text _text;
    private Material _sourceMaterial;
    private Material _instance;
    private bool _applied;
    private Axis _appliedAxis;
    private bool _appliedPerLine;
    private bool _appliedCurve;
    private float _appliedCurveHeight;
    private bool _appliedCurveRotate;
    private Vector4[] _lineBounds = new Vector4[4];
    private Color _appliedA;
    private Color _appliedB;
    private Color _appliedC;
    private float _appliedStopA;
    private float _appliedStopB;
    private float _appliedStopC;
    private bool _appliedFixedPercentage;
    private bool _appliedGammaBlend;
    private float _appliedStopAEnd;
    private float _appliedStopBEnd;
    private float _appliedStopCEnd;
    private float _appliedOutlineStopAEnd;
    private float _appliedOutlineStopBEnd;
    private Color _appliedOutlineColor;
    private float _appliedFaceDilate;
    private OutlineMode _appliedOutlineMode;
    private float _appliedOutlineThickness;
    private float _appliedOutlineSoftness;
    private bool _appliedGradientOutline;
    private Color _appliedOutlineA;
    private Color _appliedOutlineB;
    private float _appliedOutlineStopA;
    private float _appliedOutlineStopB;
    private ShadowMode _appliedShadow;
    private Color _appliedShadowColor;
    private float _appliedShadowOffsetX;
    private float _appliedShadowOffsetY;
    private float _appliedShadowDilate;
    private float _appliedShadowSoftness;
    private bool _appliedGlow;
    private Color _appliedGlowColor;
    private float _appliedGlowDilate;
    private float _appliedGlowSoftness;

    private void OnEnable()
    {
        _text = GetComponent<TMP_Text>();
        _text.OnPreRenderText -= WriteGradientUv;
        _text.OnPreRenderText += WriteGradientUv;
        CaptureStyleFromFont();
        EnsureOutlineMode();
        EnsureMaterial();
        Apply(force: true);
        // Regenerate so the current mesh carries our uv2 straight away.
        _text.ForceMeshUpdate();
    }

    private void OnDisable()
    {
        if (_text != null)
        {
            _text.OnPreRenderText -= WriteGradientUv;
            RestoreSourceMaterial();
            // Let TMP rebuild its own uv2 now that we no longer own it.
            _text.ForceMeshUpdate();
            return;
        }

        RestoreSourceMaterial();
    }

    /// <summary>Snapshot of fill stops, shadow and glow. Outline is left on the component.</summary>
    public struct Style
    {
        public Color ColorA;
        public float StopAPercent;
        public Color ColorB;
        public float StopBPercent;
        public Color ColorC;
        public float StopCPercent;
        public ShadowMode Shadow;
        public Color ShadowColor;
        public float ShadowOffsetX;
        public float ShadowOffsetY;
        public float ShadowDilate;
        public float ShadowSoftness;
        public bool Glow;
        public Color GlowColor;
        public float GlowDilate;
        public float GlowSoftness;
    }

    public Style CaptureStyle()
    {
        return new Style
        {
            ColorA = _colorA,
            StopAPercent = _stopAPercent,
            ColorB = _colorB,
            StopBPercent = _stopBPercent,
            ColorC = _colorC,
            StopCPercent = _stopCPercent,
            Shadow = _shadow,
            ShadowColor = _shadowColor,
            ShadowOffsetX = _shadowOffsetX,
            ShadowOffsetY = _shadowOffsetY,
            ShadowDilate = _shadowDilate,
            ShadowSoftness = _shadowSoftness,
            Glow = _glow,
            GlowColor = _glowColor,
            GlowDilate = _glowDilate,
            GlowSoftness = _glowSoftness,
        };
    }

    public void ApplyStyle(Style style)
    {
        _colorA = style.ColorA;
        _stopAPercent = style.StopAPercent;
        _colorB = style.ColorB;
        _stopBPercent = style.StopBPercent;
        _colorC = style.ColorC;
        _stopCPercent = style.StopCPercent;
        _shadow = style.Shadow;
        _shadowColor = style.ShadowColor;
        _shadowOffsetX = style.ShadowOffsetX;
        _shadowOffsetY = style.ShadowOffsetY;
        _shadowDilate = style.ShadowDilate;
        _shadowSoftness = style.ShadowSoftness;
        _glow = style.Glow;
        _glowColor = style.GlowColor;
        _glowDilate = style.GlowDilate;
        _glowSoftness = style.GlowSoftness;
        Apply(force: true);
    }

    /// <summary>
    /// Runs inside TMP's mesh generation, right before upload. Writes each vertex's
    /// normalised 0..1 position across the whole text block into uv2, which the
    /// shader reads as the gradient coordinate. Being per-vertex and text-local, it
    /// survives Canvas batching and renders identically in Scene and Game view.
    /// </summary>
    private void WriteGradientUv(TMP_TextInfo textInfo)
    {
        if (textInfo == null || textInfo.meshInfo == null || textInfo.characterCount == 0)
            return;

        float minX = float.MaxValue;
        float minY = float.MaxValue;
        float maxX = float.MinValue;
        float maxY = float.MinValue;

        TMP_MeshInfo[] meshInfos = textInfo.meshInfo;
        for (int m = 0; m < meshInfos.Length; m++)
        {
            Vector3[] vertices = meshInfos[m].vertices;
            if (vertices == null)
                continue;

            int count = Mathf.Min(meshInfos[m].vertexCount, vertices.Length);
            for (int i = 0; i < count; i++)
            {
                Vector3 v = vertices[i];
                if (v.x < minX) minX = v.x;
                if (v.x > maxX) maxX = v.x;
                if (v.y < minY) minY = v.y;
                if (v.y > maxY) maxY = v.y;
            }
        }

        float width = Mathf.Max(maxX - minX, 1e-5f);
        float height = Mathf.Max(maxY - minY, 1e-5f);

        for (int m = 0; m < meshInfos.Length; m++)
        {
            Vector3[] vertices = meshInfos[m].vertices;
            Vector2[] uvs2 = meshInfos[m].uvs2;
            if (vertices == null || uvs2 == null)
                continue;

            int count = Mathf.Min(meshInfos[m].vertexCount, Mathf.Min(vertices.Length, uvs2.Length));
            for (int i = 0; i < count; i++)
            {
                Vector3 v = vertices[i];
                uvs2[i] = new Vector2((v.x - minX) / width, (v.y - minY) / height);
            }
        }

        // The whole-block pass above still covers underline/strikethrough quads,
        // which have no character entry; glyphs are then remapped per line.
        if (_perLineGradient && textInfo.lineCount > 1)
            WritePerLineGradientUv(textInfo);

        // Warp last: gradient coordinates are sampled on the flat layout, so the
        // fill stays aligned to the text block and only the geometry bends.
        if (_curve)
            WarpAlongCurve(textInfo, minX, width);
    }

    /// <summary>
    /// Bends every glyph along a parabolic arc spanning the text width: the quad is lifted to the
    /// arc at its baseline midpoint and (optionally) rotated to the arc's tangent there, so letters
    /// fan out like a curved title. Each line is bent individually against the whole block width.
    /// </summary>
    private void WarpAlongCurve(TMP_TextInfo textInfo, float minX, float width)
    {
        float height = width * _curveHeightPercent / 100f;
        if (Mathf.Approximately(height, 0f))
            return;

        TMP_CharacterInfo[] characters = textInfo.characterInfo;
        TMP_MeshInfo[] meshInfos = textInfo.meshInfo;
        int characterCount = Mathf.Min(textInfo.characterCount, characters.Length);
        int lineCount = textInfo.lineCount;

        for (int c = 0; c < characterCount; c++)
        {
            if (!TryGetGlyphVertices(characters[c], meshInfos, lineCount, out Vector3[] vertices, out _))
                continue;

            int first = characters[c].vertexIndex;

            // Pivot: horizontal centre of the glyph on its baseline.
            float midX = (vertices[first].x + vertices[first + 2].x) * 0.5f;
            var pivot = new Vector3(midX, characters[c].baseLine, 0f);

            // Parabola y = h * 4t(1 - t) over t in 0..1; tangent dy/dx = 4h(1 - 2t) / width.
            float t = Mathf.Clamp01((midX - minX) / width);
            float yOffset = height * 4f * t * (1f - t);
            float angle = _curveRotateGlyphs
                ? Mathf.Atan2(height * 4f * (1f - 2f * t), width) * Mathf.Rad2Deg
                : 0f;

            Matrix4x4 warp = Matrix4x4.TRS(new Vector3(0f, yOffset, 0f), Quaternion.Euler(0f, 0f, angle), Vector3.one);
            for (int i = first; i < first + 4; i++)
                vertices[i] = warp.MultiplyPoint3x4(vertices[i] - pivot) + pivot;
        }
    }

    private void WritePerLineGradientUv(TMP_TextInfo textInfo)
    {
        int lineCount = textInfo.lineCount;
        if (_lineBounds.Length < lineCount)
            _lineBounds = new Vector4[Mathf.NextPowerOfTwo(lineCount)];

        for (int l = 0; l < lineCount; l++)
            _lineBounds[l] = new Vector4(float.MaxValue, float.MaxValue, float.MinValue, float.MinValue);

        TMP_CharacterInfo[] characters = textInfo.characterInfo;
        TMP_MeshInfo[] meshInfos = textInfo.meshInfo;
        int characterCount = Mathf.Min(textInfo.characterCount, characters.Length);

        for (int c = 0; c < characterCount; c++)
        {
            if (!TryGetGlyphVertices(characters[c], meshInfos, lineCount, out Vector3[] vertices, out _))
                continue;

            int line = characters[c].lineNumber;
            int first = characters[c].vertexIndex;
            Vector4 b = _lineBounds[line];
            for (int i = first; i < first + 4; i++)
            {
                Vector3 v = vertices[i];
                if (v.x < b.x) b.x = v.x;
                if (v.y < b.y) b.y = v.y;
                if (v.x > b.z) b.z = v.x;
                if (v.y > b.w) b.w = v.y;
            }
            _lineBounds[line] = b;
        }

        for (int c = 0; c < characterCount; c++)
        {
            if (!TryGetGlyphVertices(characters[c], meshInfos, lineCount, out Vector3[] vertices, out Vector2[] uvs2))
                continue;

            Vector4 b = _lineBounds[characters[c].lineNumber];
            float width = Mathf.Max(b.z - b.x, 1e-5f);
            float height = Mathf.Max(b.w - b.y, 1e-5f);
            int first = characters[c].vertexIndex;
            for (int i = first; i < first + 4; i++)
            {
                Vector3 v = vertices[i];
                uvs2[i] = new Vector2((v.x - b.x) / width, (v.y - b.y) / height);
            }
        }
    }

    private static bool TryGetGlyphVertices(
        TMP_CharacterInfo character,
        TMP_MeshInfo[] meshInfos,
        int lineCount,
        out Vector3[] vertices,
        out Vector2[] uvs2)
    {
        vertices = null;
        uvs2 = null;

        if (!character.isVisible || character.lineNumber < 0 || character.lineNumber >= lineCount)
            return false;

        int material = character.materialReferenceIndex;
        if (material < 0 || material >= meshInfos.Length)
            return false;

        vertices = meshInfos[material].vertices;
        uvs2 = meshInfos[material].uvs2;
        int first = character.vertexIndex;
        return vertices != null
            && uvs2 != null
            && first >= 0
            && first + 3 < vertices.Length
            && first + 3 < uvs2.Length;
    }

    private void OnDestroy()
    {
        DestroyInstance();
    }

    private void LateUpdate()
    {
        if (_text == null)
            return;

        EnsureMaterial();
        Apply(force: false);
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (!isActiveAndEnabled)
            return;

        UnityEditor.EditorApplication.delayCall += () =>
        {
            if (this == null || !isActiveAndEnabled)
                return;

            _text = GetComponent<TMP_Text>();
            CaptureStyleFromFont();
            EnsureOutlineMode();
            EnsureMaterial();
            Apply(force: true);
        };
    }
#endif

    private void EnsureMaterial()
    {
        if (_text == null)
            return;

        Shader shader = Shader.Find(ShaderName);
        if (shader == null)
        {
            Debug.LogError($"TmpTripleGradient could not find shader '{ShaderName}'.", this);
            return;
        }

        Material current = _text.fontSharedMaterial;
        if (_instance != null)
        {
            if (current != _instance)
                _text.fontSharedMaterial = _instance;
            _text.enableVertexGradient = false;
            return;
        }

        Material source = ResolveSourceMaterial(current);
        if (source == null)
            return;

        _sourceMaterial = source;
        _instance = new Material(source)
        {
            name = source.name + " (Triple Gradient)",
            shader = shader,
            hideFlags = HideFlags.HideAndDontSave,
        };
        _text.fontSharedMaterial = _instance;
        _text.enableVertexGradient = false;
        _applied = false;
    }

    private Material ResolveSourceMaterial(Material current)
    {
        if (current != null && current.shader != null && current.shader.name != ShaderName)
            return current;

        if (_sourceMaterial != null && _sourceMaterial.shader != null && _sourceMaterial.shader.name != ShaderName)
            return _sourceMaterial;

        if (_text.font != null && _text.font.material != null)
            return _text.font.material;

        return current;
    }

    private void CaptureStyleFromFont()
    {
        if (_styleCaptured || _text == null)
            return;

        Material source = _text.fontSharedMaterial;
        if (source == null || source == _instance)
            return;

        if (source.HasProperty("_FaceDilate"))
            _faceDilate = source.GetFloat("_FaceDilate");
        if (source.HasProperty("_OutlineColor"))
            _outlineColor = source.GetColor("_OutlineColor");
        if (source.HasProperty("_OutlineWidth"))
            _outlineThickness = source.GetFloat("_OutlineWidth");
        if (source.HasProperty("_OutlineSoftness"))
            _outlineSoftness = source.GetFloat("_OutlineSoftness");

        if (source.HasProperty("_UnderlayColor"))
            _shadowColor = source.GetColor("_UnderlayColor");
        if (source.HasProperty("_UnderlayOffsetX"))
            _shadowOffsetX = source.GetFloat("_UnderlayOffsetX");
        if (source.HasProperty("_UnderlayOffsetY"))
            _shadowOffsetY = source.GetFloat("_UnderlayOffsetY");
        if (source.HasProperty("_UnderlayDilate"))
            _shadowDilate = source.GetFloat("_UnderlayDilate");
        if (source.HasProperty("_UnderlaySoftness"))
            _shadowSoftness = source.GetFloat("_UnderlaySoftness");

        _shadow = ShadowMode.Off;
        foreach (string keyword in source.shaderKeywords)
        {
            if (keyword == "UNDERLAY_INNER")
                _shadow = ShadowMode.Inner;
            else if (keyword == "UNDERLAY_ON")
                _shadow = ShadowMode.Outer;
        }

        _styleCaptured = true;
#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
#endif
    }

    private void EnsureOutlineMode()
    {
        if (_outlineModeSet)
            return;

        if (_gradientOutline)
            _outlineMode = OutlineMode.Gradient;
        else if (_outlineThickness > 0.001f)
            _outlineMode = OutlineMode.Solid;
        else
            _outlineMode = OutlineMode.Off;

        _outlineModeSet = true;
        _gradientOutline = _outlineMode == OutlineMode.Gradient;
#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
#endif
    }

    private void Apply(bool force)
    {
        if (_instance == null || _text == null)
            return;

        bool uvModeChanged = _applied
            && (_appliedPerLine != _perLineGradient
                || _appliedCurve != _curve
                || !Mathf.Approximately(_appliedCurveHeight, _curveHeightPercent)
                || _appliedCurveRotate != _curveRotateGlyphs);
        bool dirty = force
            || uvModeChanged
            || _appliedPerLine != _perLineGradient
            || _appliedAxis != _axis
            || _appliedA != _colorA
            || _appliedB != _colorB
            || _appliedC != _colorC
            || !Mathf.Approximately(_appliedStopA, _stopAPercent)
            || !Mathf.Approximately(_appliedStopB, _stopBPercent)
            || !Mathf.Approximately(_appliedStopC, _stopCPercent)
            || _appliedFixedPercentage != _enableFixedPercentage
            || _appliedGammaBlend != _gammaSpaceBlend
            || !Mathf.Approximately(_appliedStopAEnd, _stopAEndPercent)
            || !Mathf.Approximately(_appliedStopBEnd, _stopBEndPercent)
            || !Mathf.Approximately(_appliedStopCEnd, _stopCEndPercent)
            || !Mathf.Approximately(_appliedOutlineStopAEnd, _outlineStopAEndPercent)
            || !Mathf.Approximately(_appliedOutlineStopBEnd, _outlineStopBEndPercent)
            || _appliedOutlineColor != _outlineColor
            || !Mathf.Approximately(_appliedOutlineThickness, _outlineThickness)
            || !Mathf.Approximately(_appliedFaceDilate, _faceDilate)
            || _appliedOutlineMode != _outlineMode
            || !Mathf.Approximately(_appliedOutlineSoftness, _outlineSoftness)
            || _appliedGradientOutline != (_outlineMode == OutlineMode.Gradient)
            || _appliedOutlineA != _outlineGradientA
            || _appliedOutlineB != _outlineGradientB
            || !Mathf.Approximately(_appliedOutlineStopA, _outlineStopAPercent)
            || !Mathf.Approximately(_appliedOutlineStopB, _outlineStopBPercent)
            || _appliedShadow != _shadow
            || _appliedShadowColor != _shadowColor
            || !Mathf.Approximately(_appliedShadowOffsetX, _shadowOffsetX)
            || !Mathf.Approximately(_appliedShadowOffsetY, _shadowOffsetY)
            || !Mathf.Approximately(_appliedShadowDilate, _shadowDilate)
            || !Mathf.Approximately(_appliedShadowSoftness, _shadowSoftness)
            || _appliedGlow != _glow
            || _appliedGlowColor != _glowColor
            || !Mathf.Approximately(_appliedGlowDilate, _glowDilate)
            || !Mathf.Approximately(_appliedGlowSoftness, _glowSoftness);

        if (!dirty && _applied)
            return;

        _instance.SetColor("_GradColorA", _colorA);
        _instance.SetColor("_GradColorB", _colorB);
        _instance.SetColor("_GradColorC", _colorC);
        _instance.SetFloat("_GradAxis", _axis == Axis.Vertical ? 1f : 0f);
        _instance.SetFloat("_GradFixedOn", _enableFixedPercentage ? 1f : 0f);
        _instance.SetFloat("_GradGammaBlend", _gammaSpaceBlend ? 1f : 0f);
        _instance.SetFloat("_FaceDilate", _faceDilate);
        _instance.SetFloat("_OutlineGradOn", _outlineMode == OutlineMode.Gradient ? 1f : 0f);
        _instance.SetColor("_OutlineGradA", _outlineGradientA);
        _instance.SetColor("_OutlineGradB", _outlineGradientB);

        if (_enableFixedPercentage)
        {
            // Bands must be monotonic: A.start <= A.end <= B.start <= B.end <= C.start <= C.end.
            // Clamp each value to the previous so a bad entry degrades gracefully.
            float a0 = _stopAPercent / 100f;
            float a1 = Mathf.Max(a0, _stopAEndPercent / 100f);
            float b0 = Mathf.Max(a1, _stopBPercent / 100f);
            float b1 = Mathf.Max(b0, _stopBEndPercent / 100f);
            float c0 = Mathf.Max(b1, _stopCPercent / 100f);
            float c1 = Mathf.Max(c0, _stopCEndPercent / 100f);
            _instance.SetFloat("_GradStopA", a0);
            _instance.SetFloat("_GradStopAEnd", a1);
            _instance.SetFloat("_GradStopB", b0);
            _instance.SetFloat("_GradStopBEnd", b1);
            _instance.SetFloat("_GradStopC", c0);
            _instance.SetFloat("_GradStopCEnd", c1);

            float oa0 = _outlineStopAPercent / 100f;
            float oa1 = Mathf.Max(oa0, _outlineStopAEndPercent / 100f);
            float ob0 = Mathf.Max(oa1, _outlineStopBPercent / 100f);
            float ob1 = Mathf.Max(ob0, _outlineStopBEndPercent / 100f);
            _instance.SetFloat("_OutlineStopA", oa0);
            _instance.SetFloat("_OutlineStopAEnd", oa1);
            _instance.SetFloat("_OutlineStopB", ob0);
            _instance.SetFloat("_OutlineStopBEnd", ob1);
        }
        else
        {
            // Single-stop mode: the shader sorts stops itself, so send them raw.
            _instance.SetFloat("_GradStopA", _stopAPercent / 100f);
            _instance.SetFloat("_GradStopB", _stopBPercent / 100f);
            _instance.SetFloat("_GradStopC", _stopCPercent / 100f);
            _instance.SetFloat("_OutlineStopA", _outlineStopAPercent / 100f);
            _instance.SetFloat("_OutlineStopB", _outlineStopBPercent / 100f);
        }
        bool paddingChanged = !_applied
            || !Mathf.Approximately(_appliedFaceDilate, _faceDilate)
            || _appliedOutlineMode != _outlineMode
            || !Mathf.Approximately(_appliedOutlineThickness, _outlineThickness)
            || !Mathf.Approximately(_appliedOutlineSoftness, _outlineSoftness)
            || _appliedShadow != _shadow
            || !Mathf.Approximately(_appliedShadowOffsetX, _shadowOffsetX)
            || !Mathf.Approximately(_appliedShadowOffsetY, _shadowOffsetY)
            || !Mathf.Approximately(_appliedShadowDilate, _shadowDilate)
            || !Mathf.Approximately(_appliedShadowSoftness, _shadowSoftness)
            || _appliedGlow != _glow
            || !Mathf.Approximately(_appliedGlowDilate, _glowDilate)
            || !Mathf.Approximately(_appliedGlowSoftness, _glowSoftness);
        ApplyEffects(paddingChanged);

        _applied = true;
        _appliedAxis = _axis;
        _appliedPerLine = _perLineGradient;
        _appliedCurve = _curve;
        _appliedCurveHeight = _curveHeightPercent;
        _appliedCurveRotate = _curveRotateGlyphs;
        _appliedA = _colorA;
        _appliedB = _colorB;
        _appliedC = _colorC;
        _appliedStopA = _stopAPercent;
        _appliedStopB = _stopBPercent;
        _appliedStopC = _stopCPercent;
        _appliedFixedPercentage = _enableFixedPercentage;
        _appliedGammaBlend = _gammaSpaceBlend;
        _appliedStopAEnd = _stopAEndPercent;
        _appliedStopBEnd = _stopBEndPercent;
        _appliedStopCEnd = _stopCEndPercent;
        _appliedOutlineStopAEnd = _outlineStopAEndPercent;
        _appliedOutlineStopBEnd = _outlineStopBEndPercent;
        _appliedFaceDilate = _faceDilate;
        _appliedOutlineMode = _outlineMode;
        _appliedOutlineColor = _outlineColor;
        _appliedOutlineThickness = _outlineThickness;
        _appliedOutlineSoftness = _outlineSoftness;
        _appliedGradientOutline = _outlineMode == OutlineMode.Gradient;
        _appliedOutlineA = _outlineGradientA;
        _appliedOutlineB = _outlineGradientB;
        _appliedOutlineStopA = _outlineStopAPercent;
        _appliedOutlineStopB = _outlineStopBPercent;
        _appliedShadow = _shadow;
        _appliedShadowColor = _shadowColor;
        _appliedShadowOffsetX = _shadowOffsetX;
        _appliedShadowOffsetY = _shadowOffsetY;
        _appliedShadowDilate = _shadowDilate;
        _appliedShadowSoftness = _shadowSoftness;
        _appliedGlow = _glow;
        _appliedGlowColor = _glowColor;
        _appliedGlowDilate = _glowDilate;
        _appliedGlowSoftness = _glowSoftness;

        if (uvModeChanged)
            _text.ForceMeshUpdate();
    }

    private void ApplyEffects(bool expandMesh)
    {
        float outlineWidth = _outlineMode == OutlineMode.Off ? 0f : _outlineThickness;
        _instance.SetColor("_OutlineColor", _outlineColor);
        _instance.SetFloat("_OutlineWidth", outlineWidth);
        _instance.SetFloat("_OutlineSoftness", _outlineSoftness);
        if (outlineWidth > 0.001f)
            _instance.EnableKeyword("OUTLINE_ON");
        else
            _instance.DisableKeyword("OUTLINE_ON");

        _instance.SetColor("_UnderlayColor", _shadowColor);
        _instance.SetFloat("_UnderlayOffsetX", _shadowOffsetX);
        _instance.SetFloat("_UnderlayOffsetY", _shadowOffsetY);
        _instance.SetFloat("_UnderlayDilate", _shadowDilate);
        _instance.SetFloat("_UnderlaySoftness", _shadowSoftness);
        _instance.DisableKeyword("UNDERLAY_ON");
        _instance.DisableKeyword("UNDERLAY_INNER");
        if (_shadow == ShadowMode.Outer)
            _instance.EnableKeyword("UNDERLAY_ON");
        else if (_shadow == ShadowMode.Inner)
            _instance.EnableKeyword("UNDERLAY_INNER");

        _instance.SetColor("_GlowColor", _glowColor);
        _instance.SetFloat("_GlowOffset", _glowDilate);
        _instance.SetFloat("_GlowOuter", _glowSoftness);
        if (_glow)
        {
            _instance.EnableKeyword("GLOW_ON");
        }
        else
        {
            _instance.DisableKeyword("GLOW_ON");
        }

        if (!expandMesh)
            return;

        // The shadow and glow are drawn inside each letter quad. Rebuild so the quad
        // grows enough to hold them, or they are clipped.
        _text.UpdateMeshPadding();
        _text.ForceMeshUpdate();
    }

    private void RestoreSourceMaterial()
    {
        if (_text != null)
        {
            Material restore = _sourceMaterial;
            if (restore == null && _text.font != null)
                restore = _text.font.material;
            if (restore != null && restore != _instance)
                _text.fontSharedMaterial = restore;
        }

        _sourceMaterial = null;
        _applied = false;
        DestroyInstance();
    }

    private void DestroyInstance()
    {
        if (_instance == null)
            return;

        if (Application.isPlaying)
            Destroy(_instance);
        else
            DestroyImmediate(_instance);

        _instance = null;
    }
}
