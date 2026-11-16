using UnityEditor;
using UnityEngine;

/// <summary>
/// Designer-facing inspector for <see cref="TmpTripleGradient"/>. Modes stay
/// hidden until they are turned on, and labels follow Figma (stops, bands, axis).
/// </summary>
[CustomEditor(typeof(TmpTripleGradient))]
public class TmpTripleGradientEditor : Editor
{
    private static readonly GUIContent ScopeContent = new GUIContent(
        "Applies To",
        "Whole text: one gradient across every line.\nEach line: every line gets its own full gradient.");

    private static readonly GUIContent BlendContent = new GUIContent(
        "Blend",
        "Stops: each colour is a Figma stop; neighbours blend.\nBands: each colour holds a solid range; only the gaps blend.");

    private static readonly GUIContent MatchFigmaContent = new GUIContent(
        "Match Figma Blend",
        "Use this when a dark middle colour looks like a thin line. Matches Figma / Photoshop blending.");

    private static readonly GUIContent DilateContent = new GUIContent(
        "Letter Weight",
        "Fatten or thin the letters. Same as TMP Face Dilate.");

    private static readonly GUIContent GlowModeContent = new GUIContent(
        "Mode",
        "Outer: a soft colour halo behind the text and its shadow, like a Figma drop shadow with no offset.");

    private static readonly GUIContent GlowBlurContent = new GUIContent(
        "Blur",
        "How far the glow fades out. 1 reaches the edge of the font atlas padding; wider glows need a font asset with more padding.");

    private static readonly string[] ScopeLabels = { "Whole text", "Each line" };
    private static readonly string[] BlendLabels = { "Stops", "Bands" };
    private static readonly string[] GlowModeLabels = { "Off", "Outer" };

    private SerializedProperty _axis;
    private SerializedProperty _perLineGradient;
    private SerializedProperty _enableFixedPercentage;
    private SerializedProperty _gammaSpaceBlend;
    private SerializedProperty _faceDilate;
    private SerializedProperty _outlineMode;
    private SerializedProperty _outlineThickness;
    private SerializedProperty _outlineSoftness;
    private SerializedProperty _outlineColor;
    private SerializedProperty _shadow;
    private SerializedProperty _shadowColor;
    private SerializedProperty _shadowOffsetX;
    private SerializedProperty _shadowOffsetY;
    private SerializedProperty _shadowDilate;
    private SerializedProperty _shadowSoftness;
    private SerializedProperty _glow;
    private SerializedProperty _glowColor;
    private SerializedProperty _glowDilate;
    private SerializedProperty _glowSoftness;
    private SerializedProperty _curve;
    private SerializedProperty _curveHeightPercent;
    private SerializedProperty _curveRotateGlyphs;
    private bool _showAdvanced;

    private void OnEnable()
    {
        _axis = serializedObject.FindProperty("_axis");
        _perLineGradient = serializedObject.FindProperty("_perLineGradient");
        _enableFixedPercentage = serializedObject.FindProperty("_enableFixedPercentage");
        _gammaSpaceBlend = serializedObject.FindProperty("_gammaSpaceBlend");
        _faceDilate = serializedObject.FindProperty("_faceDilate");
        _outlineMode = serializedObject.FindProperty("_outlineMode");
        _outlineThickness = serializedObject.FindProperty("_outlineThickness");
        _outlineSoftness = serializedObject.FindProperty("_outlineSoftness");
        _outlineColor = serializedObject.FindProperty("_outlineColor");
        _shadow = serializedObject.FindProperty("_shadow");
        _shadowColor = serializedObject.FindProperty("_shadowColor");
        _shadowOffsetX = serializedObject.FindProperty("_shadowOffsetX");
        _shadowOffsetY = serializedObject.FindProperty("_shadowOffsetY");
        _shadowDilate = serializedObject.FindProperty("_shadowDilate");
        _shadowSoftness = serializedObject.FindProperty("_shadowSoftness");
        _glow = serializedObject.FindProperty("_glow");
        _glowColor = serializedObject.FindProperty("_glowColor");
        _glowDilate = serializedObject.FindProperty("_glowDilate");
        _glowSoftness = serializedObject.FindProperty("_glowSoftness");
        _curve = serializedObject.FindProperty("_curve");
        _curveHeightPercent = serializedObject.FindProperty("_curveHeightPercent");
        _curveRotateGlyphs = serializedObject.FindProperty("_curveRotateGlyphs");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        DrawFill();
        EditorGUILayout.Space(8f);
        DrawOutline();
        EditorGUILayout.Space(8f);
        DrawShadow();
        EditorGUILayout.Space(8f);
        DrawGlow();
        EditorGUILayout.Space(8f);
        DrawCurve();
        EditorGUILayout.Space(8f);
        DrawAdvanced();

        serializedObject.ApplyModifiedProperties();
    }

    private bool BandsEnabled => _enableFixedPercentage.boolValue;

    private bool IsVertical => _axis.enumValueIndex == (int)TmpTripleGradient.Axis.Vertical;

    private void DrawFill()
    {
        EditorGUILayout.LabelField("Fill", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(_axis, new GUIContent("Direction"));
        EditorGUILayout.LabelField(
            IsVertical ? "0% = bottom, 100% = top  ·  Figma's top colour goes on Color C"
                       : "0% = left, 100% = right",
            EditorStyles.miniLabel);

        DrawBoolPopup(_perLineGradient, ScopeContent, ScopeLabels);
        DrawBoolPopup(_enableFixedPercentage, BlendContent, BlendLabels);
        EditorGUILayout.PropertyField(_gammaSpaceBlend, MatchFigmaContent);
        EditorGUILayout.Space(4f);

        bool bands = BandsEnabled;
        if (bands)
            DrawBandHeader();

        DrawStop("_colorA", "_stopAPercent", "_stopAEndPercent", FillColorLabel(0), bands);
        DrawStop("_colorB", "_stopBPercent", "_stopBEndPercent", FillColorLabel(1), bands);
        DrawStop("_colorC", "_stopCPercent", "_stopCEndPercent", FillColorLabel(2), bands);
    }

    private string FillColorLabel(int index)
    {
        if (index == 1)
            return "Color B  (middle)";

        if (IsVertical)
            return index == 0 ? "Color A  (bottom)" : "Color C  (top)";

        return index == 0 ? "Color A  (left)" : "Color C  (right)";
    }

    private void DrawBandHeader()
    {
        Rect row = EditorGUILayout.GetControlRect(false, EditorGUIUtility.singleLineHeight);
        float fieldWidth = 56f;
        Rect endRect = new Rect(row.xMax - fieldWidth, row.y, fieldWidth, row.height);
        Rect startRect = new Rect(endRect.x - fieldWidth - 4f, row.y, fieldWidth, row.height);
        EditorGUI.LabelField(startRect, "Start %", EditorStyles.miniLabel);
        EditorGUI.LabelField(endRect, "End %", EditorStyles.miniLabel);
    }

    private void DrawOutline()
    {
        EditorGUILayout.LabelField("Outline", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(_outlineMode, new GUIContent("Mode"));

        var outlineMode = (TmpTripleGradient.OutlineMode)_outlineMode.enumValueIndex;
        if (outlineMode == TmpTripleGradient.OutlineMode.Off)
            return;

        EditorGUILayout.PropertyField(_outlineThickness, new GUIContent("Thickness"));
        EditorGUILayout.PropertyField(_outlineSoftness, new GUIContent("Softness"));

        if (outlineMode == TmpTripleGradient.OutlineMode.Solid)
        {
            EditorGUILayout.PropertyField(_outlineColor, new GUIContent("Color"));
            return;
        }

        EditorGUILayout.Space(2f);
        bool bands = BandsEnabled;
        if (bands)
            DrawBandHeader();

        DrawStop("_outlineGradientA", "_outlineStopAPercent", "_outlineStopAEndPercent", "Color A", bands);
        DrawStop("_outlineGradientB", "_outlineStopBPercent", "_outlineStopBEndPercent", "Color B", bands);
    }

    private void DrawShadow()
    {
        EditorGUILayout.LabelField("Shadow", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(_shadow, new GUIContent("Mode"));

        if ((TmpTripleGradient.ShadowMode)_shadow.enumValueIndex == TmpTripleGradient.ShadowMode.Off)
            return;

        EditorGUILayout.PropertyField(_shadowColor, new GUIContent("Color"));
        EditorGUILayout.PropertyField(_shadowOffsetX, new GUIContent("Offset X"));
        EditorGUILayout.PropertyField(_shadowOffsetY, new GUIContent("Offset Y"));
        EditorGUILayout.PropertyField(_shadowDilate, new GUIContent("Spread"));
        EditorGUILayout.PropertyField(_shadowSoftness, new GUIContent("Blur"));
    }

    private void DrawGlow()
    {
        EditorGUILayout.LabelField("Glow", EditorStyles.boldLabel);
        DrawBoolPopup(_glow, GlowModeContent, GlowModeLabels);

        if (!_glow.boolValue)
            return;

        EditorGUILayout.PropertyField(_glowColor, new GUIContent("Color"));
        EditorGUILayout.PropertyField(_glowDilate, new GUIContent("Spread"));
        EditorGUILayout.PropertyField(_glowSoftness, GlowBlurContent);
    }

    private void DrawCurve()
    {
        EditorGUILayout.LabelField("Curve", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(_curve, new GUIContent("Curve Text"));

        if (!_curve.boolValue)
            return;

        EditorGUILayout.PropertyField(_curveHeightPercent, new GUIContent("Arc Height %"));
        EditorGUILayout.PropertyField(_curveRotateGlyphs, new GUIContent("Rotate Letters"));
    }

    private void DrawAdvanced()
    {
        _showAdvanced = EditorGUILayout.Foldout(_showAdvanced, "Advanced", true);
        if (!_showAdvanced)
            return;

        EditorGUI.indentLevel++;
        EditorGUILayout.PropertyField(_faceDilate, DilateContent);
        EditorGUI.indentLevel--;
    }

    private static void DrawBoolPopup(SerializedProperty property, GUIContent label, string[] options)
    {
        EditorGUI.BeginChangeCheck();
        int next = EditorGUILayout.Popup(label, property.boolValue ? 1 : 0, options);
        if (EditorGUI.EndChangeCheck())
            property.boolValue = next == 1;
    }

    private void DrawStop(string colorProperty, string startProperty, string endProperty, string colorLabel, bool bands)
    {
        SerializedProperty color = serializedObject.FindProperty(colorProperty);
        SerializedProperty start = serializedObject.FindProperty(startProperty);
        SerializedProperty end = serializedObject.FindProperty(endProperty);
        Rect row = EditorGUILayout.GetControlRect();

        if (!bands)
        {
            float percentWidth = 72f;
            Rect colorRect = new Rect(row.x, row.y, row.width - percentWidth - 4f, row.height);
            Rect percentRect = new Rect(colorRect.xMax + 4f, row.y, percentWidth, row.height);
            EditorGUI.PropertyField(colorRect, color, new GUIContent(colorLabel));
            DrawPercentField(percentRect, start);
            return;
        }

        float fieldWidth = 56f;
        Rect endRect = new Rect(row.xMax - fieldWidth, row.y, fieldWidth, row.height);
        Rect startRect = new Rect(endRect.x - fieldWidth - 4f, row.y, fieldWidth, row.height);
        Rect bandColorRect = new Rect(row.x, row.y, startRect.x - row.x - 4f, row.height);
        EditorGUI.PropertyField(bandColorRect, color, new GUIContent(colorLabel));
        DrawPercentField(startRect, start);
        DrawPercentField(endRect, end);
        if (end.floatValue < start.floatValue)
            end.floatValue = start.floatValue;
    }

    private static void DrawPercentField(Rect rect, SerializedProperty percent)
    {
        EditorGUI.BeginProperty(rect, GUIContent.none, percent);
        float value = EditorGUI.FloatField(rect, percent.floatValue);
        EditorGUI.EndProperty();
        percent.floatValue = Mathf.Clamp(value, 0f, 100f);
    }
}
