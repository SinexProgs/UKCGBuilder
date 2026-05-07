#define SQR(x) ((x) * (x))

float _Hovered;
uniform fixed4 _HoverColor;
float _Selected;
uniform fixed4 _SelectColor;
float _NegSelected;
uniform fixed4 _NegSelectColor;
float _Ghosting;
uniform fixed4 _GhostingColor;
float _Error;
uniform fixed4 _ErrorColor;

uniform float2 _StairBuilderState;
uniform float4 _StairBuilderRect;
uniform sampler2D _StairBuilderPreviewTex;
uniform fixed4 _StairBuilderArrowColor;

static const float kSineSpeed = 3.5;
static const float kMinHighlight = 0.25;
static const float kMaxHighlight = 1.0;

static const fixed3 kGrayscale = fixed3(0.299, 0.587, 0.114);

fixed Grayscale(fixed3 col)
{
    return dot(col, kGrayscale);
}

float GetHighlightSine()
{
    //float2 pos = round(mul(unity_ObjectToWorld, float4(0, 0, 0, 1)).xz);
    //float timeShift = ((pos.x % 2) != (pos.y % 2)) * 0.5 * 3.14;
    return lerp(kMinHighlight, kMaxHighlight, sin(_Time.w * kSineSpeed) * 0.5 + 0.5);
}

fixed4 GetEmission(float sine)
{
    float4 hovEmis = SQR(_HoverColor) * sine * _Hovered;
    float4 selEmis = lerp(SQR(_SelectColor), SQR(_NegSelectColor), _NegSelected) * sine * (_Selected || _NegSelected);
    return hovEmis + selEmis;
}
fixed4 GetEmission()
{
    return GetEmission(GetHighlightSine());
}

fixed4 GetEmissionNoSine()
{
    float4 hovEmis = SQR(_HoverColor) * _Hovered;
    float4 selEmis = lerp(SQR(_SelectColor), SQR(_NegSelectColor), _NegSelected) * (_Selected || _NegSelected);
    return hovEmis + selEmis;
}

fixed4 GetEmissionClamped(float sine)
{
    float4 hovEmis = SQR(_HoverColor) * sine *_Hovered;
    float4 selEmis = lerp(SQR(_SelectColor), SQR(_NegSelectColor), _NegSelected) * sine * (_Selected || _NegSelected);
    return saturate(hovEmis + selEmis);
}
fixed4 GetEmissionClamped()
{
    return GetEmissionClamped(GetHighlightSine());
}

fixed4 GetEmissionClampedNoSine()
{
    float4 hovEmis = SQR(_HoverColor) *_Hovered;
    float4 selEmis = lerp(SQR(_SelectColor), SQR(_NegSelectColor), _NegSelected) * (_Selected || _NegSelected);
    return saturate(hovEmis + selEmis);
}


fixed4 GetGhostEmission(float sine)
{
    float4 ghostEmis = SQR(_GhostingColor) * sine;
    ghostEmis.a = 1.;
    return ghostEmis;
}


fixed4 FinalColor(fixed4 col)
{
    float sine = GetHighlightSine();
    fixed4 regCol = col + GetEmission(sine);
    fixed grayscale = lerp(kMinHighlight, kMaxHighlight, Grayscale(col.rgb * col.a));
    fixed4 ghostCol = fixed4(grayscale, grayscale, grayscale, 1.) * GetGhostEmission(sine);
    return lerp(regCol, ghostCol, _Ghosting);
}
fixed4 FinalColorClamped(fixed4 col)
{
    float sine = GetHighlightSine();
    fixed4 regCol = col + GetEmissionClamped(sine);
    fixed grayscale = lerp(kMinHighlight, kMaxHighlight, Grayscale(col.rgb * col.a));
    fixed4 ghostCol = fixed4(grayscale, grayscale, grayscale, 1.) * GetGhostEmission(sine);
    return lerp(regCol, ghostCol, _Ghosting);
}

fixed4 FinalColorNoGhost(fixed4 col)
{
    float sine = GetHighlightSine();
    return col + GetEmission(sine);
}
fixed4 FinalColorNoGhostClamped(fixed4 col)
{
    float sine = GetHighlightSine();
    return col + GetEmissionClamped(sine);
}

float invlerp(float value, float from, float to)
{
    return (value - from) / (to - from);
}

#define COLORWHITE fixed4(1., 1., 1., 1.)

fixed4 BrightColor(fixed4 col)
{
    return col + 0.25;
}

float4 FinalColorParticle(fixed4 col, fixed4 colorMult)
{
    float sine = GetHighlightSine() * 2.;
    float colPhase = col.r / colorMult.r;
    float4 hovEmis = BrightColor(SQR(_HoverColor)) * _Hovered;
    float selMult = (_Selected || _NegSelected);
    float4 selEmis = lerp(BrightColor(SQR(_SelectColor)), BrightColor(SQR(_NegSelectColor)), _NegSelected) * selMult;
    float4 combSel = hovEmis + selEmis;
    combSel = lerp(combSel, COLORWHITE, colPhase);
    combSel.a = col.a * sine;
    float4 regCol = lerp(col, combSel, selMult || _Hovered);
    //float4 regCol = col + (combSel * (selMult || _Hovered));
    float4 ghostCol = lerp(BrightColor(SQR(_GhostingColor)), COLORWHITE, colPhase);
    ghostCol.a = col.a * sine;
    return lerp(regCol, ghostCol, _Ghosting);
}

float2 RotateCenteredUV(float2 uv, float rotation)
{
    float s = sin(rotation);
    float c = cos(rotation);
    float2x2 rotationMatrix = float2x2(c, -s, s, c);
    return mul(uv, rotationMatrix);
}

fixed4 GetStairBuilderArrow(float2 position)
{
    const float texelsPerUnit = 32.0;
    const float outlineWidthMin = 0.075;
    const float outlineWidthMax = 0.15;
    const float outlineAlpha = 1.0;
    const float fillAlpha = 0.25;
    
    float sine = GetHighlightSine();
    
    position = floor(position * texelsPerUnit) / texelsPerUnit;
    position = RotateCenteredUV(position, _StairBuilderState.y) * _StairBuilderRect.zw + _StairBuilderRect.xy;
    
    float2 outlineWidth = lerp(outlineWidthMin, outlineWidthMax, 1.0 - sine) * _StairBuilderRect.zw;
    
    float3 arrowMCDF = tex2D(_StairBuilderPreviewTex, position).xyz;
    float2 arrowOutlineXY = step(outlineWidth, arrowMCDF.xy);
    float arrowOutline = min(arrowOutlineXY.x, arrowOutlineXY.y);
    
    float arrowAlpha = lerp(fillAlpha, outlineAlpha, arrowOutline);
    float arrow = arrowAlpha * arrowMCDF.z * sine * _StairBuilderState.x;
    return arrow * SQR(_StairBuilderArrowColor);
}