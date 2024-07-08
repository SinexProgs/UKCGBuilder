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

static const fixed3 GRAYSCALE = fixed3(0.299, 0.587, 0.114);

fixed Grayscale(fixed3 col) {
    return dot(col, GRAYSCALE);
}

float GetHighlightSine() {
    return lerp(0.25, 1., sin(_Time.w * 5.) / 2.0 + 0.5);
}

fixed4 SqrCol(fixed4 color)
{
    color.rgb *= color.rgb;
    return color;
}

fixed4 GetEmission(float sine)
{
    float4 hovEmis = SqrCol(_HoverColor) * sine * _Hovered;
    float4 selEmis = lerp(SqrCol(_SelectColor), SqrCol(_NegSelectColor), _NegSelected) * sine * (_Selected || _NegSelected);
    return hovEmis + selEmis;
}
fixed4 GetEmission()
{
    return GetEmission(GetHighlightSine());
}

fixed4 GetEmissionNoSine()
{
    float4 hovEmis = SqrCol(_HoverColor) * _Hovered;
    float4 selEmis = lerp(SqrCol(_SelectColor), SqrCol(_NegSelectColor), _NegSelected) * (_Selected || _NegSelected);
    return hovEmis + selEmis;
}

fixed4 GetEmissionClamped(float sine)
{
    float4 hovEmis = SqrCol(_HoverColor) * sine *_Hovered;
    float4 selEmis = lerp(SqrCol(_SelectColor), SqrCol(_NegSelectColor), _NegSelected) * sine * (_Selected || _NegSelected);
    return saturate(hovEmis + selEmis);
}
fixed4 GetEmissionClamped()
{
    return GetEmissionClamped(GetHighlightSine());
}

fixed4 GetEmissionClampedNoSine()
{
    float4 hovEmis = SqrCol(_HoverColor) *_Hovered;
    float4 selEmis = lerp(SqrCol(_SelectColor), SqrCol(_NegSelectColor), _NegSelected) * (_Selected || _NegSelected);
    return saturate(hovEmis + selEmis);
}


fixed4 GetGhostEmission(float sine)
{
    float4 ghostEmis = SqrCol(_GhostingColor) * sine;
    ghostEmis.a = 1.;
    return ghostEmis;
}


fixed4 FinalColor(fixed4 col)
{
    float sine = GetHighlightSine();
    fixed4 regCol = col + GetEmission(sine);
    fixed grayscale = lerp(0.25, 1., Grayscale(col.rgb * col.a));
    fixed4 ghostCol = fixed4(grayscale, grayscale, grayscale, 1.) * GetGhostEmission(sine);
    return lerp(regCol, ghostCol, _Ghosting);
}
fixed4 FinalColorClamped(fixed4 col)
{
    float sine = GetHighlightSine();
    fixed4 regCol = col + GetEmissionClamped(sine);
    fixed grayscale = lerp(0.25, 1., Grayscale(col.rgb * col.a));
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
    float4 hovEmis = BrightColor(SqrCol(_HoverColor)) * _Hovered;
    float selMult = (_Selected || _NegSelected);
    float4 selEmis = lerp(BrightColor(SqrCol(_SelectColor)), BrightColor(SqrCol(_NegSelectColor)), _NegSelected) * selMult;
    float4 combSel = hovEmis + selEmis;
    combSel = lerp(combSel, COLORWHITE, colPhase);
    combSel.a = col.a * sine;
    float4 regCol = lerp(col, combSel, selMult || _Hovered);
    //float4 regCol = col + (combSel * (selMult || _Hovered));
    float4 ghostCol = lerp(BrightColor(SqrCol(_GhostingColor)), COLORWHITE, colPhase);
    ghostCol.a = col.a * sine;
    return lerp(regCol, ghostCol, _Ghosting);
}