# TMP Triple Gradient

**Repository name:** `tmp-triple-gradient`

**Title:** TMP Triple Gradient

**Description:** Three-stop linear gradient for Unity TextMeshPro, with Figma-style colour stops, per-line fills, outline, shadow, glow, and curved text.

TextMeshPro's built-in gradient has two ends (or four corners). This component paints three colour stops along the text block, in the same order as a Figma linear gradient, and the fill stays put when the canvas batches.

## Demo

Open this folder in Unity `6000.3.10f1` (uGUI 2.0, which includes TextMeshPro). Then open `Assets/TmpTripleGradient/Scenes/Demo.unity`.

The sample text is **Hi Its TMP**. The scene is the vertical fill below. Press Play or look at the Game view.

![Vertical gradient](Screenshots/01-vertical.png)

Saved scene settings:

| Field | Value |
|---|---|
| Direction | Vertical (0% bottom, 100% top) |
| Blend | Stops |
| Match Figma Blend | On |
| Color A | `(0.545, 0.075, 0.22)` at 0% |
| Color B | `(1, 0.48, 0.12)` at 46% |
| Color C | `(1, 0.93, 0.62)` at 100% |

## Other looks

Same text, different inspector values.

**Horizontal.** Direction Horizontal. Color A `(0.12, 0.45, 1)` at 0%, Color B `(0.97, 0.97, 1)` at 50%, Color C `(0.92, 0.18, 0.72)` at 100%. Match Figma Blend on.

![Horizontal gradient](Screenshots/02-horizontal.png)

**Outline and glow.** The vertical colours above, plus Outline mode Solid (thickness `0.18`, softness `0.05`, color `(0.18, 0.04, 0.08)`) and Glow on (color `(1, 0.55, 0.15, 0.85)`, spread `0.15`, blur `0.55`).

![Outline and glow](Screenshots/03-outline-glow.png)

**Curve.** Curve Text on, arc height `22%`, rotate letters on. Color A `(0.15, 0.55, 0.95)`, Color B `(1, 0.86, 0.35)` at 50%, Color C `(1, 0.35, 0.55)`.

![Curved text](Screenshots/04-curve.png)

## Use it on your own text

1. Copy `Assets/TmpTripleGradient/Scripts`, `Editor`, and `Shaders` into a Unity project that already has TextMeshPro.
2. Add the `TmpTripleGradient` component to a TextMeshPro or TextMeshProUGUI object.
3. The component switches that text onto `TextMeshPro/Mobile/Distance Field Triple Gradient`. Turning the component off restores the previous material.

The shader is found by name, so keep the shader file in the project. Stops are percentages of the whole text block (or of each line, when Applies To is Each line). Bands hold a solid colour between a start and an end, and only the gaps blend.

## What's in this folder

| Path | What it is |
|---|---|
| `Assets/TmpTripleGradient/Scripts/TmpTripleGradient.cs` | Runtime component |
| `Assets/TmpTripleGradient/Editor/TmpTripleGradientEditor.cs` | Inspector |
| `Assets/TmpTripleGradient/Shaders/TMP_TripleGradient.shader` | Mobile distance-field shader with the three-stop fill |
| `Assets/TmpTripleGradient/Scenes/Demo.unity` | Demo scene |
| `Assets/TmpTripleGradient/Fonts/` | Liberation Sans, used by the demo text |
| `Screenshots/` | The images above |

The demo font is Liberation Sans, under the SIL Open Font License. See `Assets/TmpTripleGradient/Fonts/LiberationSans - OFL.txt`.
