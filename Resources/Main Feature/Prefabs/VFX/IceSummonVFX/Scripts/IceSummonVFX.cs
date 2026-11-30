// Ice Summon VFX
// Drag the IceSummon prefab into a scene and press Play.
// The effect travels along the object's local +Z (blue arrow).
// Everything (crystal meshes, materials, particle systems, light) is built at runtime
// from the shaders/textures in Resources/IceSummonVFX, so no other setup is needed.
// Supports Built-in Render Pipeline and URP. Enable Bloom for the best look.

using System;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
[AddComponentMenu("VFX/Ice Summon VFX")]
public class IceSummonVFX : MonoBehaviour
{
    [Header("Playback")]
    public bool playOnStart = true;
    public bool loop = true;
    [Min(0f)] public float loopDelay = 1.0f;
    [Tooltip("Destroy this GameObject when the effect has finished (ignored when Loop is on).")]
    public bool destroyWhenFinished = false;

    [Header("Shape")]
    [Min(2f)] public float effectLength = 12f;
    [Range(4, 30)] public int spikeRows = 14;
    [Min(0.1f)] public float minSpikeHeight = 0.6f;
    [Min(0.5f)] public float maxSpikeHeight = 6.0f;
    [Tooltip("How far the spikes lean forward (degrees).")]
    [Range(0f, 70f)] public float forwardTilt = 30f;
    [Min(0.1f)] public float spread = 1.3f;
    public bool groundChunks = true;
    public int randomSeed = 1234;
    public bool randomizeEachPlay = false;

    [Header("Timing (seconds)")]
    [Min(0f)] public float chargeTime = 0.8f;
    [Min(0.05f)] public float travelTime = 0.45f;
    [Min(0.02f)] public float spikeGrowTime = 0.2f;
    [Min(0f)] public float holdTime = 2.4f;
    [Tooltip("Delay between the first (nearest) and last (farthest) spike dissolving.")]
    [Min(0f)] public float dissolveSpread = 1.1f;
    [Min(0.05f)] public float dissolveTime = 0.7f;
    [Min(0.05f)] public float groundFadeTime = 1.0f;

    [Header("Colors")]
    public Color iceDeepColor = new Color(0.03f, 0.18f, 0.85f, 1f);
    public Color iceColor = new Color(0.45f, 0.80f, 1.0f, 1f);
    [ColorUsage(false, true)] public Color rimColor = new Color(1.0f, 2.0f, 4.0f, 1f);
    [ColorUsage(false, true)] public Color crackColor = new Color(0.6f, 1.4f, 3.2f, 1f);
    public Color glowColor = new Color(0.45f, 0.75f, 1.0f, 1f);
    public Color mistColor = new Color(0.55f, 0.72f, 1.0f, 0.16f);

    [Header("Extras")]
    public Vector3 chargeOffset = new Vector3(0f, 0.6f, 0.3f);
    public bool useLight = true;
    [Min(0f)] public float lightIntensity = 6f;
    public bool cameraShake = false;
    [Min(0f)] public float shakeStrength = 0.12f;

    /// <summary>Raised when one play-through has finished.</summary>
    public event Action Finished;

    public bool IsPlaying { get { return playing; } }

    // ------------------------------------------------------------------ internals
    const string ResPath = "IceSummonVFX/";

    class Spike
    {
        public Transform tr;
        public MeshRenderer mr;
        public Mesh mesh;
        public float t;          // 0 near .. 1 far
        public float height;
        public float spawnAt;
        public float dissolveAt;
        public bool chunk;
        public bool spawned, dissolveFxDone;
    }

    readonly List<Spike> spikes = new List<Spike>();
    readonly List<UnityEngine.Object> owned = new List<UnityEngine.Object>();

    Transform spikeRoot, fxRoot;
    Material crystalMat, groundMat, glowMat, sparkMat, snowMat, shardMat, mistMat, spriteMat;
    Texture2D texNoise, texGround, texGlow, texSpark, texDot, texSmoke;
    MeshRenderer groundRenderer;
    Transform glowSprite;
    Light fxLight;
    ParticleSystem psGlow, psSpark, psShard, psSnow, psMist;
    MaterialPropertyBlock mpb;

    bool built, playing, burstDone, endDone;
    float time, finishAt, restartTimer = -1f, shakeTimer;
    Vector3 camShakeOffset;
    Transform shakenCam;
    float groundStartZ, groundEndZ;

    static readonly int ID_Dissolve = Shader.PropertyToID("_Dissolve");
    static readonly int ID_Flash = Shader.PropertyToID("_Flash");
    static readonly int ID_Reveal = Shader.PropertyToID("_Reveal");
    static readonly int ID_Fade = Shader.PropertyToID("_Fade");
    static readonly int ID_CrackGlow = Shader.PropertyToID("_CrackGlow");
    static readonly int ID_Tint = Shader.PropertyToID("_TintColor");

    float TBurst { get { return chargeTime; } }
    float TEnd { get { return chargeTime + travelTime; } }
    float TDissolve { get { return TEnd + holdTime; } }
    float TGroundFade { get { return TDissolve + dissolveSpread * 0.6f; } }

    // ------------------------------------------------------------------ lifecycle
    void Start()
    {
        Build();
        if (playOnStart) Play();
        else ResetVisuals(true);
    }

    void OnDestroy()
    {
        RestoreCamera();
        for (int i = 0; i < owned.Count; i++)
            if (owned[i] != null) Destroy(owned[i]);
        owned.Clear();
    }

    void OnDisable() { RestoreCamera(); }

    [ContextMenu("Play")]
    public void Play()
    {
        if (!built) Build();
        if (randomizeEachPlay)
        {
            randomSeed = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
            RebuildSpikes();
        }
        ResetVisuals(true);
        time = 0f;
        restartTimer = -1f;
        playing = true;
    }

    [ContextMenu("Stop")]
    public void Stop()
    {
        playing = false;
        restartTimer = -1f;
        ResetVisuals(true);
    }

    void Update()
    {
        if (!built) return;

        if (!playing)
        {
            if (restartTimer >= 0f)
            {
                restartTimer -= Time.deltaTime;
                if (restartTimer < 0f)
                {
                    if (randomizeEachPlay)
                    {
                        randomSeed = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
                        RebuildSpikes();
                    }
                    ResetVisuals(false);
                    time = 0f;
                    playing = true;
                }
            }
            return;
        }

        time += Time.deltaTime;
        Tick(time, Time.deltaTime);

        if (time >= finishAt)
        {
            playing = false;
            SetEmission(psSnow, 0f);
            SetEmission(psMist, 0f);
            if (Finished != null) Finished();
            if (loop) restartTimer = loopDelay;
            else if (destroyWhenFinished) Destroy(gameObject, 2.5f);
        }
    }

    void LateUpdate()
    {
        Camera cam = Camera.main;
        if (glowSprite != null && glowSprite.gameObject.activeSelf && cam != null)
            glowSprite.rotation = cam.transform.rotation;

        // Camera shake (applied as an offset that is removed again next frame)
        if (cameraShake && cam != null && shakeTimer > 0f)
        {
            RestoreCamera();
            shakeTimer -= Time.deltaTime;
            float k = Mathf.Clamp01(shakeTimer / 0.3f) * shakeStrength;
            camShakeOffset = UnityEngine.Random.insideUnitSphere * k;
            shakenCam = cam.transform;
            shakenCam.position += camShakeOffset;
        }
        else RestoreCamera();
    }

    void RestoreCamera()
    {
        if (shakenCam != null) shakenCam.position -= camShakeOffset;
        shakenCam = null;
        camShakeOffset = Vector3.zero;
    }

    // ------------------------------------------------------------------ timeline
    void Tick(float t, float dt)
    {
        float scale = Mathf.Max(0.0001f, transform.lossyScale.x);
        Vector3 chargePos = transform.TransformPoint(chargeOffset);
        Vector3 headStart = transform.TransformPoint(new Vector3(0f, 0.4f, 0.6f));
        Vector3 headEnd = transform.TransformPoint(new Vector3(0f, 0.9f, effectLength));

        // ---- Charge
        if (t < TBurst)
        {
            float p = chargeTime > 0f ? t / chargeTime : 1f;
            ShowSprite(chargePos, Mathf.Lerp(0.25f, 1.5f, p * p) * scale * (1f + 0.12f * Mathf.Sin(t * 45f)), Mathf.Clamp01(p * 3f));
            int n = Mathf.Max(1, Mathf.RoundToInt(70f * dt));
            for (int i = 0; i < n; i++)
            {
                float life = UnityEngine.Random.Range(0.3f, 0.5f);
                Vector3 from = chargePos + UnityEngine.Random.onUnitSphere * UnityEngine.Random.Range(0.8f, 1.8f) * scale;
                EmitP(psSpark, from, (chargePos - from) / life, UnityEngine.Random.Range(0.04f, 0.1f) * scale, life, glowColor);
            }
            SetLight(chargePos, lightIntensity * 0.4f * p);
        }

        // ---- Burst: travelling head
        float s = Mathf.Clamp01((t - TBurst) / travelTime);
        if (t >= TBurst && !burstDone)
        {
            burstDone = true;
            EmitP(psGlow, chargePos, Vector3.zero, 3.5f * scale, 0.35f, glowColor);
            for (int i = 0; i < 25; i++)
                EmitP(psShard, chargePos, (transform.forward * 0.6f + UnityEngine.Random.onUnitSphere).normalized * UnityEngine.Random.Range(3f, 8f) * scale,
                      UnityEngine.Random.Range(0.04f, 0.1f) * scale, UnityEngine.Random.Range(0.25f, 0.5f), glowColor);
            SetEmission(psMist, 18f * effectLength / 12f);
            shakeTimer = 0.15f;
        }
        if (t >= TBurst && t < TEnd)
        {
            Vector3 head = Vector3.Lerp(headStart, headEnd, s);
            ShowSprite(head, (2.2f + 1.5f * s) * scale * (1f + 0.15f * Mathf.Sin(t * 60f)), 1f);
            int n = Mathf.Max(1, Mathf.RoundToInt(260f * dt));
            for (int i = 0; i < n; i++)
            {
                Vector3 v = (Vector3.up * UnityEngine.Random.Range(0.5f, 2.5f) + UnityEngine.Random.insideUnitSphere * 1.5f) * scale;
                EmitP(psSpark, head + UnityEngine.Random.insideUnitSphere * 0.6f * scale, v, UnityEngine.Random.Range(0.03f, 0.09f) * scale, UnityEngine.Random.Range(0.4f, 1.0f), glowColor);
            }
            SetLight(head, lightIntensity * 1.4f);
        }

        // ---- End explosion
        if (t >= TEnd && !endDone)
        {
            endDone = true;
            EmitP(psGlow, headEnd, Vector3.zero, 11f * scale, 0.6f, glowColor);
            EmitP(psGlow, headEnd + transform.up * 2f * scale, Vector3.zero, 7f * scale, 0.45f, Color.white);
            for (int i = 0; i < 60; i++)
            {
                Vector3 dir = (UnityEngine.Random.onUnitSphere + Vector3.up * 0.8f + transform.forward * 0.4f).normalized;
                EmitP(psShard, headEnd, dir * UnityEngine.Random.Range(5f, 14f) * scale, UnityEngine.Random.Range(0.05f, 0.14f) * scale, UnityEngine.Random.Range(0.4f, 0.9f), glowColor);
            }
            for (int i = 0; i < 40; i++)
                EmitP(psSpark, headEnd + UnityEngine.Random.insideUnitSphere * 2f * scale, UnityEngine.Random.insideUnitSphere * 2f * scale + Vector3.up * scale,
                      UnityEngine.Random.Range(0.05f, 0.14f) * scale, UnityEngine.Random.Range(0.8f, 2f), glowColor);
            SetEmission(psSnow, 45f * effectLength / 12f);
            shakeTimer = 0.3f;
        }
        if (t >= TEnd && glowSprite.gameObject.activeSelf)
        {
            float k = 1f - Mathf.Clamp01((t - TEnd) / 0.15f);
            if (k <= 0f) glowSprite.gameObject.SetActive(false);
            else ShowSprite(headEnd, 3.7f * scale * (1f + (1f - k) * 1.5f), k);
        }

        // ---- Spikes
        for (int i = 0; i < spikes.Count; i++)
        {
            Spike sp = spikes[i];
            if (t < sp.spawnAt) continue;

            if (!sp.spawned)
            {
                sp.spawned = true;
                sp.mr.enabled = true;
                if (!sp.chunk)
                {
                    Vector3 mid = sp.tr.position + sp.tr.up * sp.height * 0.4f * scale;
                    EmitP(psGlow, mid, Vector3.zero, sp.height * 1.3f * scale, 0.3f, glowColor * new Color(1, 1, 1, 0.7f));
                    for (int k = 0; k < 4; k++)
                        EmitP(psShard, sp.tr.position, (sp.tr.up + UnityEngine.Random.insideUnitSphere * 0.6f).normalized * UnityEngine.Random.Range(3f, 7f) * scale,
                              UnityEngine.Random.Range(0.04f, 0.09f) * scale, UnityEngine.Random.Range(0.25f, 0.45f), glowColor);
                    EmitMist(sp.tr.position + Vector3.up * 0.2f * scale, scale);
                }
            }

            float g = Mathf.Clamp01((t - sp.spawnAt) / spikeGrowTime);
            float gy = EaseOutBack(g);
            float gxz = Mathf.Lerp(0.35f, 1f, Mathf.Clamp01(g * 1.4f));
            sp.tr.localScale = new Vector3(gxz, Mathf.Max(0.0001f, gy), gxz);

            float flash = 1f - Mathf.Clamp01((t - sp.spawnAt) / 0.35f);
            float d = Mathf.Clamp01((t - sp.dissolveAt) / dissolveTime);

            if (t >= sp.dissolveAt && !sp.dissolveFxDone)
            {
                sp.dissolveFxDone = true;
                int cnt = sp.chunk ? 3 : Mathf.Clamp(Mathf.RoundToInt(sp.height * 6f), 6, 40);
                for (int k = 0; k < cnt; k++)
                {
                    Vector3 pos = sp.tr.position + sp.tr.up * sp.height * UnityEngine.Random.value * scale + UnityEngine.Random.insideUnitSphere * 0.3f * scale;
                    EmitP(psSpark, pos, (Vector3.up * UnityEngine.Random.Range(0.3f, 1.2f) + UnityEngine.Random.insideUnitSphere * 0.5f) * scale,
                          UnityEngine.Random.Range(0.04f, 0.12f) * scale, UnityEngine.Random.Range(0.8f, 1.8f), glowColor);
                }
                if (!sp.chunk)
                {
                    EmitMist(sp.tr.position + sp.tr.up * sp.height * 0.3f * scale, scale);
                    EmitP(psGlow, sp.tr.position + sp.tr.up * sp.height * 0.5f * scale, Vector3.zero, sp.height * 0.9f * scale, 0.5f, glowColor * new Color(1, 1, 1, 0.35f));
                }
            }
            if (d >= 1f) { sp.mr.enabled = false; continue; }

            mpb.Clear();
            mpb.SetFloat(ID_Flash, flash);
            mpb.SetFloat(ID_Dissolve, d);
            sp.mr.SetPropertyBlock(mpb);
        }

        // ---- Ground
        float headZ = Mathf.Lerp(0.6f, effectLength, s);
        float reveal = t < TBurst ? 0f : (t >= TEnd ? 1.2f : Mathf.InverseLerp(groundStartZ, groundEndZ, headZ) + 0.04f);
        float fade = Mathf.Clamp01((t - TGroundFade) / groundFadeTime);
        float crackGlow = t < TEnd ? 1.5f : 1f + 3f * Mathf.Exp(-(t - TEnd) * 2.5f);
        groundRenderer.enabled = t >= TBurst && fade < 1f;
        mpb.Clear();
        mpb.SetFloat(ID_Reveal, reveal);
        mpb.SetFloat(ID_Fade, fade);
        mpb.SetFloat(ID_CrackGlow, crackGlow);
        groundRenderer.SetPropertyBlock(mpb);

        // ---- Hold / dissolve
        if (t >= TDissolve + dissolveSpread * 0.8f) SetEmission(psSnow, 0f);
        if (t >= TGroundFade) SetEmission(psMist, 0f);

        if (t >= TEnd)
        {
            Vector3 lp = transform.TransformPoint(new Vector3(0f, maxSpikeHeight * 0.45f, effectLength * 0.75f));
            float li = lightIntensity * (0.45f + 0.9f * Mathf.Exp(-(t - TEnd) * 3f));
            float lf = 1f - Mathf.Clamp01((t - TDissolve) / (dissolveSpread + dissolveTime));
            SetLight(lp, li * lf);
        }
    }

    // ------------------------------------------------------------------ helpers
    static float EaseOutBack(float x)
    {
        const float c1 = 1.70158f, c3 = c1 + 1f;
        float a = x - 1f;
        return 1f + c3 * a * a * a + c1 * a * a;
    }

    void ShowSprite(Vector3 pos, float size, float alpha)
    {
        if (!glowSprite.gameObject.activeSelf) glowSprite.gameObject.SetActive(true);
        glowSprite.position = pos;
        glowSprite.localScale = Vector3.one * size / Mathf.Max(0.0001f, transform.lossyScale.x);
        Color c = glowColor; c.a = alpha;
        spriteMat.SetColor(ID_Tint, c);
    }

    void SetLight(Vector3 pos, float intensity)
    {
        if (fxLight == null) return;
        fxLight.transform.position = pos;
        fxLight.intensity = intensity;
        fxLight.enabled = useLight && intensity > 0.001f;
    }

    static void EmitP(ParticleSystem ps, Vector3 pos, Vector3 vel, float size, float life, Color col)
    {
        var ep = new ParticleSystem.EmitParams();
        ep.position = pos;
        ep.velocity = vel;
        ep.startSize = size;
        ep.startLifetime = life;
        ep.startColor = col;
        ep.rotation = UnityEngine.Random.Range(0f, 360f);
        ps.Emit(ep, 1);
    }

    void EmitMist(Vector3 pos, float scale)
    {
        for (int i = 0; i < 2; i++)
        {
            EmitP(psMist, pos + UnityEngine.Random.insideUnitSphere * 0.5f * scale,
                  (Vector3.up * 0.4f + UnityEngine.Random.insideUnitSphere * 0.3f) * scale,
                  UnityEngine.Random.Range(1.5f, 3.0f) * scale, UnityEngine.Random.Range(1.0f, 1.8f), mistColor);
        }
    }

    static void SetEmission(ParticleSystem ps, float rate)
    {
        var em = ps.emission;
        em.rateOverTime = rate;
    }

    void ResetVisuals(bool clearParticles)
    {
        burstDone = endDone = false;
        shakeTimer = 0f;
        for (int i = 0; i < spikes.Count; i++)
        {
            Spike sp = spikes[i];
            sp.spawned = sp.dissolveFxDone = false;
            // Recomputed here so timing changes in the Inspector apply on the next play
            sp.spawnAt = TBurst + travelTime * Mathf.Clamp01(sp.t) + (sp.chunk ? 0.05f : 0f);
            sp.dissolveAt = TDissolve + dissolveSpread * Mathf.Clamp01(sp.t) + (sp.chunk ? 0.15f : 0f);
            sp.mr.enabled = false;
            sp.tr.localScale = new Vector3(1f, 0.0001f, 1f);
        }
        groundRenderer.enabled = false;
        glowSprite.gameObject.SetActive(false);
        if (fxLight != null) fxLight.enabled = false;
        SetEmission(psSnow, 0f);
        SetEmission(psMist, 0f);
        if (clearParticles)
        {
            psGlow.Clear(); psSpark.Clear(); psShard.Clear(); psSnow.Clear(); psMist.Clear();
        }
        finishAt = Mathf.Max(TGroundFade + groundFadeTime, TDissolve + dissolveSpread + dissolveTime) + 0.3f;
    }

    // ------------------------------------------------------------------ building
    T Own<T>(T o) where T : UnityEngine.Object { owned.Add(o); return o; }

    Texture2D LoadTex(string name)
    {
        var t = Resources.Load<Texture2D>(ResPath + name);
        if (t == null) Debug.LogWarning("[IceSummonVFX] Missing texture Resources/" + ResPath + name, this);
        return t;
    }

    Material MakeMat(string shaderFile, string shaderName)
    {
        Shader sh = Resources.Load<Shader>(ResPath + shaderFile);
        if (sh == null) sh = Shader.Find(shaderName);
        if (sh == null || !sh.isSupported)
        {
            Debug.LogError("[IceSummonVFX] Shader '" + shaderName + "' not found/supported. " +
                           "This effect supports the Built-in Render Pipeline and URP.", this);
            sh = Shader.Find("Hidden/InternalErrorShader");
        }
        var m = Own(new Material(sh));
        m.name = shaderFile + " (IceSummonVFX)";
        return m;
    }

    void Build()
    {
        if (built) return;
        built = true;
        mpb = new MaterialPropertyBlock();

        texNoise = LoadTex("ice_noise");
        texGround = LoadTex("ice_ground");
        texGlow = LoadTex("glow");
        texSpark = LoadTex("sparkle");
        texDot = LoadTex("dot");
        texSmoke = LoadTex("smoke");

        crystalMat = MakeMat("IceCrystal", "IceSummonVFX/IceCrystal");
        crystalMat.SetTexture("_NoiseTex", texNoise);
        crystalMat.SetColor("_DeepColor", iceDeepColor);
        crystalMat.SetColor("_IceColor", iceColor);
        crystalMat.SetColor("_RimColor", rimColor);

        groundMat = MakeMat("IceGround", "IceSummonVFX/IceGround");
        groundMat.SetTexture("_MainTex", texGround);
        groundMat.SetTexture("_NoiseTex", texNoise);
        groundMat.SetColor("_CrackColor", crackColor);

        glowMat = MakeParticleMat(true, texGlow, 2.2f);
        sparkMat = MakeParticleMat(true, texDot, 3.0f);
        shardMat = MakeParticleMat(true, texDot, 3.0f);
        snowMat = MakeParticleMat(true, texSpark, 2.5f);
        mistMat = MakeParticleMat(false, texSmoke, 1.2f);
        spriteMat = MakeParticleMat(true, texGlow, 3.0f);

        spikeRoot = new GameObject("Spikes").transform;
        spikeRoot.SetParent(transform, false);
        fxRoot = new GameObject("FX").transform;
        fxRoot.SetParent(transform, false);

        BuildGround();
        BuildSprite();
        BuildLight();
        BuildParticles();
        BuildSpikes();
    }

    Material MakeParticleMat(bool additive, Texture2D tex, float intensity)
    {
        var m = additive ? MakeMat("IceParticleAdditive", "IceSummonVFX/ParticleAdditive")
                         : MakeMat("IceParticleAlpha", "IceSummonVFX/ParticleAlpha");
        m.SetTexture("_MainTex", tex);
        m.SetFloat("_Intensity", intensity);
        return m;
    }

    void BuildGround()
    {
        float w = Mathf.Max(6f, effectLength * 0.55f + spread * 2f);
        groundStartZ = -1f;
        groundEndZ = effectLength + 2.5f;
        var mesh = Own(new Mesh());
        mesh.name = "IceGroundQuad";
        const float y = 0.02f;
        mesh.vertices = new[]
        {
            new Vector3(-w * 0.5f, y, groundStartZ), new Vector3(w * 0.5f, y, groundStartZ),
            new Vector3(-w * 0.5f, y, groundEndZ),   new Vector3(w * 0.5f, y, groundEndZ)
        };
        mesh.uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) };
        mesh.triangles = new[] { 0, 2, 1, 1, 2, 3 };
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        var go = new GameObject("IceGround");
        go.transform.SetParent(transform, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        groundRenderer = go.AddComponent<MeshRenderer>();
        groundRenderer.sharedMaterial = groundMat;
        groundRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        groundRenderer.receiveShadows = false;
    }

    void BuildSprite()
    {
        var mesh = Own(new Mesh());
        mesh.name = "GlowQuad";
        mesh.vertices = new[] { new Vector3(-0.5f, -0.5f, 0), new Vector3(0.5f, -0.5f, 0), new Vector3(-0.5f, 0.5f, 0), new Vector3(0.5f, 0.5f, 0) };
        mesh.uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) };
        mesh.colors = new[] { Color.white, Color.white, Color.white, Color.white };
        mesh.triangles = new[] { 0, 2, 1, 1, 2, 3 };
        mesh.RecalculateBounds();

        var go = new GameObject("GlowCore");
        go.transform.SetParent(fxRoot, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var mr = go.AddComponent<MeshRenderer>();
        mr.sharedMaterial = spriteMat;
        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        mr.receiveShadows = false;
        glowSprite = go.transform;
        go.SetActive(false);
    }

    void BuildLight()
    {
        var go = new GameObject("IceLight");
        go.transform.SetParent(fxRoot, false);
        fxLight = go.AddComponent<Light>();
        fxLight.type = LightType.Point;
        fxLight.color = glowColor;
        fxLight.range = Mathf.Max(8f, effectLength * 1.1f);
        fxLight.shadows = LightShadows.None;
        fxLight.intensity = 0f;
        fxLight.enabled = false;
    }

    ParticleSystem MakePS(string name, Material mat, ParticleSystemRenderMode mode, float gravity, float maxSize)
    {
        var go = new GameObject(name);
        go.SetActive(false);
        go.transform.SetParent(fxRoot, false);
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.playOnAwake = false;
        main.loop = true;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.scalingMode = ParticleSystemScalingMode.Shape; // sizes are scaled manually in EmitP calls
        main.maxParticles = 3000;
        main.startSpeed = 0f;
        main.startLifetime = 1f;
        main.startSize = 1f;
        main.gravityModifier = gravity;
        var em = ps.emission;
        em.rateOverTime = 0f;
        var shape = ps.shape;
        shape.enabled = false;

        var r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = mat;
        r.renderMode = mode;
        r.maxParticleSize = maxSize;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
        go.SetActive(true);
        ps.Play();
        return ps;
    }

    static Gradient FadeGradient(float inT, float outStart)
    {
        var g = new Gradient();
        g.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(inT > 0f ? 0f : 1f, 0f), new GradientAlphaKey(1f, Mathf.Max(0.001f, inT)),
                    new GradientAlphaKey(1f, outStart), new GradientAlphaKey(0f, 1f) });
        return g;
    }

    void BuildParticles()
    {
        // Big glow flashes
        psGlow = MakePS("Glow", glowMat, ParticleSystemRenderMode.Billboard, 0f, 5f);
        var col = psGlow.colorOverLifetime; col.enabled = true; col.color = FadeGradient(0f, 0.15f);
        var sol = psGlow.sizeOverLifetime; sol.enabled = true;
        sol.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.6f), new Keyframe(0.3f, 1f), new Keyframe(1f, 1.2f)));

        // Bright motes (charge, trail, dissolve)
        psSpark = MakePS("Sparks", sparkMat, ParticleSystemRenderMode.Billboard, -0.05f, 1f);
        col = psSpark.colorOverLifetime; col.enabled = true; col.color = FadeGradient(0.05f, 0.6f);
        sol = psSpark.sizeOverLifetime; sol.enabled = true;
        sol.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.3f), new Keyframe(0.15f, 1f), new Keyframe(1f, 0.2f)));
        var nz = psSpark.noise; nz.enabled = true; nz.strength = 0.4f; nz.frequency = 0.8f; nz.scrollSpeed = 0.3f;

        // Streaking ice shards
        psShard = MakePS("Shards", shardMat, ParticleSystemRenderMode.Stretch, 1.4f, 1f);
        var rS = psShard.GetComponent<ParticleSystemRenderer>();
        rS.velocityScale = 0.06f; rS.lengthScale = 2f;
        col = psShard.colorOverLifetime; col.enabled = true; col.color = FadeGradient(0f, 0.5f);

        // Floating snow / twinkles during the hold
        psSnow = MakePS("Snow", snowMat, ParticleSystemRenderMode.Billboard, -0.02f, 1f);
        var main = psSnow.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(1.5f, 3.2f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.05f, 0.35f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.06f, 0.2f);
        main.startColor = new ParticleSystem.MinMaxGradient(glowColor, Color.white);
        var sh = psSnow.shape; sh.enabled = true; sh.shapeType = ParticleSystemShapeType.Box;
        sh.position = new Vector3(0f, maxSpikeHeight * 0.4f, effectLength * 0.6f);
        sh.scale = new Vector3(spread * 3f, maxSpikeHeight * 0.8f, effectLength * 0.9f);
        col = psSnow.colorOverLifetime; col.enabled = true; col.color = FadeGradient(0.2f, 0.7f);
        sol = psSnow.sizeOverLifetime; sol.enabled = true;
        sol.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.2f, 1f), new Keyframe(0.5f, 0.4f), new Keyframe(0.7f, 1f), new Keyframe(1f, 0f)));
        nz = psSnow.noise; nz.enabled = true; nz.strength = 0.25f; nz.frequency = 0.5f; nz.scrollSpeed = 0.2f;

        // Low frosty mist along the spikes
        psMist = MakePS("Mist", mistMat, ParticleSystemRenderMode.Billboard, -0.01f, 3f);
        main = psMist.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(1.4f, 2.4f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.05f, 0.25f);
        main.startSize = new ParticleSystem.MinMaxCurve(1.2f, 3.0f);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.startColor = mistColor;
        sh = psMist.shape; sh.enabled = true; sh.shapeType = ParticleSystemShapeType.Box;
        sh.position = new Vector3(0f, 0.3f, effectLength * 0.55f);
        sh.scale = new Vector3(spread * 1.8f, 0.4f, effectLength * 0.95f);
        col = psMist.colorOverLifetime; col.enabled = true; col.color = FadeGradient(0.3f, 0.6f);
        sol = psMist.sizeOverLifetime; sol.enabled = true;
        sol.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.6f), new Keyframe(1f, 1.3f)));
        var rot = psMist.rotationOverLifetime; rot.enabled = true; rot.z = new ParticleSystem.MinMaxCurve(-0.4f, 0.4f);
    }

    void RebuildSpikes()
    {
        for (int i = 0; i < spikes.Count; i++)
        {
            if (spikes[i].mesh != null) { owned.Remove(spikes[i].mesh); Destroy(spikes[i].mesh); }
            if (spikes[i].tr != null) Destroy(spikes[i].tr.gameObject);
        }
        spikes.Clear();
        BuildSpikes();
    }

    void BuildSpikes()
    {
        var rng = new System.Random(randomSeed);
        Func<float, float, float> R = (a, b) => a + (float)rng.NextDouble() * (b - a);
        int rows = Mathf.Max(2, spikeRows);

        for (int i = 0; i < rows; i++)
        {
            float t = i / (float)(rows - 1);
            float z = Mathf.Lerp(0.8f, effectLength * 0.92f, t);
            float hBase = Mathf.Lerp(minSpikeHeight, maxSpikeHeight * 0.7f, Mathf.Pow(t, 1.7f));
            int count = t > 0.7f ? 3 : 2;
            for (int k = 0; k < count; k++)
            {
                float lat = (k == 0 ? R(-0.15f, 0.15f) : R(-1f, 1f)) * spread * (0.25f + 0.6f * t);
                float h = hBase * (k == 0 ? R(0.9f, 1.1f) : R(0.45f, 0.8f));
                float rad = h * R(0.12f, 0.18f) + 0.06f;
                float tilt = forwardTilt + R(-8f, 10f);
                float roll = -Mathf.Sign(lat) * R(4f, 18f) * Mathf.Clamp01(Mathf.Abs(lat) * 2f);
                AddSpike(rng, new Vector3(lat, 0f, z + R(-0.25f, 0.25f)), Quaternion.Euler(tilt, R(-15f, 15f), roll), h, rad, t, false);
            }
        }

        // Final big cluster
        float L = effectLength;
        AddSpike(rng, new Vector3(0.1f, 0f, L), Quaternion.Euler(forwardTilt + 2f, R(-5f, 5f), R(-3f, 3f)), maxSpikeHeight * 1.25f, maxSpikeHeight * 0.17f, 1f, false);
        AddSpike(rng, new Vector3(0.6f, 0f, L - 0.3f), Quaternion.Euler(Mathf.Min(85f, forwardTilt + 32f), 18f, -8f), maxSpikeHeight * 1.0f, maxSpikeHeight * 0.13f, 1f, false);
        AddSpike(rng, new Vector3(-0.7f, 0f, L - 0.6f), Quaternion.Euler(forwardTilt + 8f, -12f, 14f), maxSpikeHeight * 0.85f, maxSpikeHeight * 0.13f, 0.97f, false);
        AddSpike(rng, new Vector3(-0.2f, 0f, L - 1.2f), Quaternion.Euler(forwardTilt - 4f, 6f, 6f), maxSpikeHeight * 0.75f, maxSpikeHeight * 0.12f, 0.93f, false);

        // Flat ice chunks around the base
        if (groundChunks)
        {
            int chunkCount = Mathf.RoundToInt(rows * 2.5f);
            for (int i = 0; i < chunkCount; i++)
            {
                float t = R(0f, 1f);
                float z = Mathf.Lerp(0.6f, L + 0.8f, t);
                float side = rng.NextDouble() < 0.5 ? -1f : 1f;
                float lat = side * R(0.3f, 1.0f) * spread * (0.5f + 1.1f * t);
                float h = R(0.3f, 0.8f) * (0.5f + 1.3f * t);
                AddSpike(rng, new Vector3(lat, -0.05f, z), Quaternion.Euler(R(55f, 80f), R(0f, 360f), 0f), h, h * R(0.3f, 0.5f), t, true);
            }
        }
    }

    void AddSpike(System.Random rng, Vector3 localPos, Quaternion localRot, float height, float radius, float t, bool chunk)
    {
        var mesh = Own(BuildCrystalMesh(rng, height, radius));
        var go = new GameObject(chunk ? "IceChunk" : "IceSpike");
        go.transform.SetParent(spikeRoot, false);
        go.transform.localPosition = localPos;
        go.transform.localRotation = localRot;
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var mr = go.AddComponent<MeshRenderer>();
        mr.sharedMaterial = crystalMat;
        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        mr.receiveShadows = false;
        mr.enabled = false;

        var sp = new Spike
        {
            tr = go.transform, mr = mr, mesh = mesh, t = t, height = height, chunk = chunk,
            spawnAt = TBurst + travelTime * Mathf.Clamp01(t) + (chunk ? 0.05f : 0f),
            dissolveAt = TDissolve + dissolveSpread * Mathf.Clamp01(t) + (chunk ? 0.15f : 0f)
        };
        spikes.Add(sp);
    }

    // ------------------------------------------------------------------ crystal mesh
    static Mesh BuildCrystalMesh(System.Random rng, float height, float radius)
    {
        Func<float, float, float> R = (a, b) => a + (float)rng.NextDouble() * (b - a);
        int sides = rng.Next(5, 8);
        float minY = -0.12f * height;

        float[] ringY = { minY, height * R(0.12f, 0.3f), height * R(0.55f, 0.75f) };
        float[] ringR = { radius * 0.85f, radius * R(1.0f, 1.15f), radius * R(0.4f, 0.6f) };
        var rings = new Vector3[3][];
        float step = Mathf.PI * 2f / sides;
        for (int r = 0; r < 3; r++)
        {
            rings[r] = new Vector3[sides];
            float twist = R(-0.15f, 0.15f) * step;
            for (int j = 0; j < sides; j++)
            {
                float a = (j + R(-0.25f, 0.25f)) * step + twist;
                float rr = ringR[r] * R(0.85f, 1.15f);
                rings[r][j] = new Vector3(Mathf.Cos(a) * rr, ringY[r] + R(-0.04f, 0.04f) * height, Mathf.Sin(a) * rr);
            }
        }
        Vector3 tip = new Vector3(R(-0.15f, 0.15f) * radius, height, R(-0.15f, 0.15f) * radius);

        var verts = new List<Vector3>();
        var uvs = new List<Vector2>();
        var bary = new List<Vector3>();
        var tris = new List<int>();
        float span = height - minY;
        Func<Vector3, float, Vector2> UV = (p, u) => new Vector2(u, (p.y - minY) / span);

        for (int r = 0; r < 2; r++)
        {
            for (int j = 0; j < sides; j++)
            {
                int jn = (j + 1) % sides;
                float u0 = j / (float)sides, u1 = (j + 1) / (float)sides;
                Vector3 a = rings[r][j], b = rings[r][jn], c = rings[r + 1][jn], d = rings[r + 1][j];
                // Clockwise seen from outside; hide the a-c diagonal
                AddTri(verts, uvs, bary, tris, a, d, c, UV(a, u0), UV(d, u0), UV(c, u1), 1);
                AddTri(verts, uvs, bary, tris, a, c, b, UV(a, u0), UV(c, u1), UV(b, u1), 2);
            }
        }
        for (int j = 0; j < sides; j++)
        {
            int jn = (j + 1) % sides;
            Vector3 a = rings[2][j], b = rings[2][jn];
            float u0 = j / (float)sides, u1 = (j + 1) / (float)sides;
            AddTri(verts, uvs, bary, tris, a, tip, b, UV(a, u0), UV(tip, (u0 + u1) * 0.5f), UV(b, u1), -1);
        }

        var colors = new List<Color>(verts.Count);
        var rnd = new Color((float)rng.NextDouble(), 0f, 0f, 1f);
        for (int i = 0; i < verts.Count; i++) colors.Add(rnd);

        var mesh = new Mesh();
        mesh.name = "IceCrystal";
        mesh.SetVertices(verts);
        mesh.SetUVs(0, uvs);
        mesh.SetUVs(1, bary);
        mesh.SetColors(colors);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    static void AddTri(List<Vector3> v, List<Vector2> uv, List<Vector3> bary, List<int> tris,
                       Vector3 a, Vector3 b, Vector3 c, Vector2 ua, Vector2 ub, Vector2 uc, int hide)
    {
        int i = v.Count;
        v.Add(a); v.Add(b); v.Add(c);
        uv.Add(ua); uv.Add(ub); uv.Add(uc);
        Vector3 ba = new Vector3(1, 0, 0), bb = new Vector3(0, 1, 0), bc = new Vector3(0, 0, 1);
        if (hide >= 0) { ba[hide] += 1f; bb[hide] += 1f; bc[hide] += 1f; }
        bary.Add(ba); bary.Add(bb); bary.Add(bc);
        tris.Add(i); tris.Add(i + 1); tris.Add(i + 2);
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.4f, 0.8f, 1f, 0.8f);
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawLine(Vector3.zero, new Vector3(0f, 0f, effectLength));
        Gizmos.DrawWireCube(new Vector3(0f, maxSpikeHeight * 0.5f, effectLength * 0.55f),
                            new Vector3(spread * 3f, maxSpikeHeight, effectLength * 1.1f));
    }
#endif
}
