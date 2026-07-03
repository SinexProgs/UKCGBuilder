#pragma shader_feature VERTEX_LIGHTING _
#pragma multi_compile_vertex VERTEX_LIGHTS_ULTRA VERTEX_LIGHTS_HIGH VERTEX_LIGHTS_MEDIUM VERTEX_LIGHTS_LOW
#if defined(VERTEX_LIGHTS_LOW)
#define VERTEX_LIGHTS 1
#elif defined(VERTEX_LIGHTS_MEDIUM)
#define VERTEX_LIGHTS 2
#elif defined(VERTEX_LIGHTS_HIGH)
#define VERTEX_LIGHTS 4
#elif defined(VERTEX_LIGHTS_ULTRA)
#define VERTEX_LIGHTS 8
#else
#define VERTEX_LIGHTS 0
#endif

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
    float4 hovEmis = SQR(_HoverColor) * _Hovered;
    float4 selEmis = lerp(SQR(_SelectColor), SQR(_NegSelectColor), _NegSelected) * (_Selected || _NegSelected);
    return (hovEmis + selEmis) * sine;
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
    float4 hovEmis = SQR(_HoverColor) *_Hovered;
    float4 selEmis = lerp(SQR(_SelectColor), SQR(_NegSelectColor), _NegSelected) * (_Selected || _NegSelected);
    return saturate(hovEmis + selEmis) * sine;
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
fixed4 GetGhostedColor(fixed4 col, float sine)
{
    fixed grayscale = lerp(kMinHighlight, kMaxHighlight, Grayscale(col.rgb * col.a));
    fixed4 ghostCol = fixed4(grayscale, grayscale, grayscale, 1.) * GetGhostEmission(sine);
    return ghostCol;
}

fixed4 FinalColor(fixed4 col)
{
    float sine = GetHighlightSine();
    fixed4 regCol = col + GetEmission(sine);
    fixed4 ghostCol = GetGhostedColor(col, sine);
    return lerp(regCol, ghostCol, _Ghosting);
}
fixed4 FinalColorClamped(fixed4 col)
{
    float sine = GetHighlightSine();
    fixed4 regCol = col + GetEmissionClamped(sine);
    fixed4 ghostCol = GetGhostedColor(col, sine);
    return lerp(regCol, ghostCol, _Ghosting);
}
fixed4 FinalColorClampedTransparent(fixed4 col)
{
    float sine = GetHighlightSine();
    fixed3 regCol = col.rgb + GetEmissionClamped(sine);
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

// hacky shit for jumppad particles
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

#include "UnityCG.cginc"
float3 ShadeVertexLightsUKCG(float4 vertex, float3 normal)
{
    #ifndef VERTEX_LIGHTING
    return 1.0;
    #endif 
    
    float3 viewpos = UnityObjectToViewPos(vertex.xyz);
    float3 viewN = normalize(mul((float3x3)UNITY_MATRIX_IT_MV, normal));

    float3 lightColor = UNITY_LIGHTMODEL_AMBIENT.xyz;
    [unroll] for (int i = 0; i < VERTEX_LIGHTS; i++) 
    {
        float3 toLight = unity_LightPosition[i].xyz - viewpos.xyz * unity_LightPosition[i].w;
        float lengthSq = dot(toLight, toLight);

        // don't produce NaNs if some vertex position overlaps with the light
        lengthSq = max(lengthSq, 0.000001);

        toLight *= rsqrt(lengthSq);

        float atten = 1.0 / (1.0 + lengthSq * unity_LightAtten[i].z);
        /*if (spotLight)
        {
            float rho = max (0, dot(toLight, unity_SpotDirection[i].xyz));
            float spotAtt = (rho - unity_LightAtten[i].x) * unity_LightAtten[i].y;
            atten *= saturate(spotAtt);
        }*/

        float diff = max(0, dot (viewN, toLight));
        lightColor += unity_LightColor[i].rgb * (diff * atten);
    }
    return lightColor;
}