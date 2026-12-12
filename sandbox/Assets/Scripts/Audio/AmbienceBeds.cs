using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// sloplike-audio-mix D4: one stereo ambience bed per area (Lantern Hold, Ashen Fen, Ossuary,
/// Kiln, Glass Barrens, Crucible). Baked WAVs under <c>AddressableAssets/Ambience/</c> (written by
/// <c>AudioBake</c>, loudness-normalized by <c>scripts/audio_loudness.py</c>) win; the same
/// deterministic synthesis is the fallback. Loops are seamless: continuous layers are rendered
/// past the loop end and folded back with an equal-power crossfade, LFOs run whole cycles per loop
/// and one-shot events wrap around the seam.
/// </summary>
public static class AmbienceBeds
{
    public const string Hold = "HoldBed";
    public const string Fen = "FenBed";
    public const string Ossuary = "OssuaryBed";
    public const string Kiln = "KilnBed";
    public const string Barrens = "BarrensBed";
    public const string Crucible = "CrucibleBed";
    public static readonly string[] Names = { Hold, Fen, Ossuary, Kiln, Barrens, Crucible };

    public const string AddressFolder = "Ambience/";
    public const float LoopSeconds = 20f;
    public const int SampleRate = 22050;
    const float FoldSeconds = 1.5f;

    /// <summary>Tests and the bake step turn this off to get the synthesized bed.</summary>
    public static bool PreferBaked = true;
    public static int synthesized;

    static readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();

    /// <summary>Bed of an Act zone; Town splits into the Lantern Hold camp and the open Fen.</summary>
    public static string BedFor(int zone, bool inHold)
    {
        switch (zone)
        {
            case ActProgress.Ossuary: return Ossuary;
            case ActProgress.Kiln: return Kiln;
            case ActProgress.Barrens: return Barrens;
            case ActProgress.Crucible: return Crucible;
            default: return inHold ? Hold : Fen;
        }
    }

    public static string BedAt(Vector3 p) => BedFor(ZoneMap.IndexAt(p), SkillVariantCatalog.IsInLanternHold(p));

    public static AudioClip Clip(string name)
    {
        if (cache.TryGetValue(name, out var hit) && hit != null) return hit;
        AudioClip clip = null;
        if (PreferBaked)
        {
            try { Res.TryGet(AddressFolder + name, out clip); }
            catch { clip = null; }
        }
        if (clip == null) clip = Synth(name);
        cache[name] = clip;
        return clip;
    }

    public static void ClearCache() => cache.Clear();

    public static AudioClip Synth(string name)
    {
        var data = Render(name);
        var clip = AudioClip.Create(name, data.Length / 2, 2, SampleRate, false);
        clip.SetData(data, 0);
        synthesized++;
        return clip;
    }

    /// <summary>Interleaved stereo samples of one bed, peak 0.5, DC-free.</summary>
    public static float[] Render(string name)
    {
        int n = Mathf.RoundToInt(LoopSeconds * SampleRate);
        var bed = new Bed(n, Seed(name));
        switch (name)
        {
            case Hold: RenderHold(bed); break;
            case Fen: RenderFen(bed); break;
            case Ossuary: RenderOssuary(bed); break;
            case Kiln: RenderKiln(bed); break;
            case Barrens: RenderBarrens(bed); break;
            case Crucible: RenderCrucible(bed); break;
            default: throw new ArgumentException("unknown bed " + name);
        }
        return bed.Finish(0.5f);
    }

    static int Seed(string name)
    {
        int h = 17;
        foreach (char c in name) h = h * 31 + c;
        return h;
    }

    // ---- recipes --------------------------------------------------------------------------

    /// <summary>Hearth camp: crackling fire, soft breeze over the palisade, a far wood creak.</summary>
    static void RenderHold(Bed b)
    {
        b.Continuous((rng, ch, len, o) =>
        {
            var lp = new OnePole(520f); var brown = 0f;
            for (int i = 0; i < len; i++)
            {
                brown = brown * 0.985f + Noise(rng) * 0.12f;
                float t = i / (float)SampleRate;
                float flicker = 0.7f + 0.2f * Lfo(t, 7, ch * 0.3f) + 0.1f * Lfo(t, 19, ch);
                o[i] += lp.Low(brown) * 1.6f * flicker;
            }
        });
        b.Continuous((rng, ch, len, o) =>
        {
            var bp = Biquad.BandPass(420f, 0.7f);
            for (int i = 0; i < len; i++)
                o[i] += bp.Run(Noise(rng)) * (0.10f + 0.05f * Lfo(i / (float)SampleRate, 2, ch * 1.3f));
        });
        for (int e = 0; e < 170; e++) b.Crackle(b.RandomTime(), 0.25f + 0.45f * b.Rand(), b.Rand() * 2f - 1f);
        for (int e = 0; e < 3; e++) b.Creak(b.RandomTime(), 0.12f, b.Rand() * 1.4f - 0.7f);
    }

    /// <summary>Ashen Fen: marsh wind, lapping water, frogs and sparse insects.</summary>
    static void RenderFen(Bed b)
    {
        b.Continuous((rng, ch, len, o) =>
        {
            var bp = Biquad.BandPass(600f, 0.6f);
            for (int i = 0; i < len; i++)
            {
                float t = i / (float)SampleRate;
                if ((i & 63) == 0) bp.SetBandPass(520f + 260f * Lfo(t, 2, ch * 0.7f), 0.6f);
                o[i] += bp.Run(Noise(rng)) * (0.32f + 0.1f * Lfo(t, 3, ch));
            }
        });
        b.Continuous((rng, ch, len, o) =>
        {
            var lp = new OnePole(380f); float brown = 0f;
            for (int i = 0; i < len; i++)
            {
                brown = brown * 0.99f + Noise(rng) * 0.1f;
                float lap = 0.5f + 0.5f * Lfo(i / (float)SampleRate, 8, ch * 1.7f);
                o[i] += lp.Low(brown) * 1.4f * lap * lap;
            }
        });
        for (int e = 0; e < 26; e++) b.Croak(b.RandomTime(), 170f + 90f * b.Rand(), 0.16f, b.Rand() * 1.6f - 0.8f);
        for (int e = 0; e < 70; e++) b.Tone(b.RandomTime(), 4100f + 400f * b.Rand(), 0.012f, 0.035f, b.Rand() * 2f - 1f, 3);
    }

    /// <summary>Ossuary: cave drone with slow beating, cold air, echoing drips, a bone rattle.</summary>
    static void RenderOssuary(Bed b)
    {
        b.Sine(55f, 0.10f, 0f); b.Sine(55.1f, 0.10f, 1f); b.Sine(82.5f, 0.05f, 0.5f); b.Sine(110.05f, 0.03f, 0.2f);
        b.Continuous((rng, ch, len, o) =>
        {
            var lp = new OnePole(300f);
            for (int i = 0; i < len; i++) o[i] += lp.Low(Noise(rng)) * 0.22f;
        });
        for (int e = 0; e < 30; e++)
        {
            float t = b.RandomTime(), f = 1200f + 1200f * b.Rand(), pan = b.Rand() * 2f - 1f;
            b.Drip(t, f, 0.26f, pan);
            b.Drip(t + 0.19f, f, 0.26f * 0.38f, -pan);
            b.Drip(t + 0.38f, f, 0.26f * 0.14f, pan);
        }
        for (int e = 0; e < 6; e++)
        {
            float t = b.RandomTime(), pan = b.Rand() * 1.6f - 0.8f;
            for (int k = 0; k < 8; k++) b.Crackle(t + k * 0.035f * (0.6f + b.Rand()), 0.1f, pan);
        }
    }

    /// <summary>Kiln: furnace roar breathing, sub rumble, fire hiss, distant metal clanks.</summary>
    static void RenderKiln(Bed b)
    {
        b.Continuous((rng, ch, len, o) =>
        {
            var lp = new OnePole(240f); float brown = 0f;
            for (int i = 0; i < len; i++)
            {
                brown = brown * 0.992f + Noise(rng) * 0.1f;
                float breathe = 0.75f + 0.25f * Lfo(i / (float)SampleRate, 3, ch * 0.4f);
                o[i] += lp.Low(brown) * 2.2f * breathe;
            }
        });
        b.Sine(40f, 0.12f, 0f); b.Sine(40.6f, 0.12f, 1f);
        b.Continuous((rng, ch, len, o) =>
        {
            var lp = new OnePole(3000f);
            for (int i = 0; i < len; i++) { float x = Noise(rng); o[i] += (x - lp.Low(x)) * 0.05f; }
        });
        for (int e = 0; e < 8; e++)
        {
            float t = b.RandomTime(), pan = b.Rand() * 1.6f - 0.8f;
            b.Clank(t, 300f + 60f * b.Rand(), 0.14f, pan);
            b.Clank(t + 0.23f, 300f, 0.04f, -pan);
        }
    }

    /// <summary>Glass Barrens: sweeping desert wind with a resonant whistle, sand hiss, glass chimes.</summary>
    static void RenderBarrens(Bed b)
    {
        b.Continuous((rng, ch, len, o) =>
        {
            var bp = Biquad.BandPass(800f, 0.8f);
            var whistle = Biquad.BandPass(760f, 18f);
            for (int i = 0; i < len; i++)
            {
                float t = i / (float)SampleRate;
                float gust = 0.6f + 0.4f * Lfo(t, 2, ch * 0.9f);
                if ((i & 63) == 0) bp.SetBandPass(900f + 500f * Lfo(t, 1, ch * 0.5f), 0.8f);
                float x = Noise(rng);
                o[i] += bp.Run(x) * 0.36f * gust + whistle.Run(x) * 0.5f * gust * gust;
            }
        });
        b.Continuous((rng, ch, len, o) =>
        {
            var lp = new OnePole(4000f);
            for (int i = 0; i < len; i++) { float x = Noise(rng); o[i] += (x - lp.Low(x)) * 0.05f; }
        });
        for (int e = 0; e < 18; e++) b.Chime(b.RandomTime(), 1200f + 1400f * b.Rand(), 0.08f, b.Rand() * 2f - 1f);
    }

    /// <summary>Crucible: mains hum, server-fan air, a sub throb on the half-second, buzz bursts, data chirps.</summary>
    static void RenderCrucible(Bed b)
    {
        b.Sine(50f, 0.06f, 0f); b.Sine(100f, 0.05f, 0.4f); b.Sine(150f, 0.035f, 0.7f); b.Sine(200f, 0.02f, 0.1f);
        b.Continuous((rng, ch, len, o) =>
        {
            var bp = Biquad.BandPass(700f, 0.5f);
            for (int i = 0; i < len; i++) o[i] += bp.Run(Noise(rng)) * 0.14f;
        });
        b.Continuous((rng, ch, len, o) =>
        {
            for (int i = 0; i < len; i++)
            {
                float t = i / (float)SampleRate;
                float throb = Mathf.Pow(0.5f + 0.5f * Lfo(t, 40, 0f), 3f);
                o[i] += Mathf.Sin(2f * Mathf.PI * 36f * t) * 0.3f * throb;
            }
        });
        for (int e = 0; e < 10; e++) b.Buzz(b.RandomTime(), 120f, 0.05f, b.Rand() * 1.6f - 0.8f);
        for (int e = 0; e < 30; e++) b.Tone(b.RandomTime(), 2000f + 3000f * b.Rand(), 0.04f, 0.035f, b.Rand() * 2f - 1f, 1);
    }

    // ---- DSP ------------------------------------------------------------------------------

    static float Noise(System.Random rng) => (float)(rng.NextDouble() * 2.0 - 1.0);

    /// <summary>Sine LFO with a whole number of cycles per loop (seamless).</summary>
    static float Lfo(float t, int cyclesPerLoop, float phase) =>
        Mathf.Sin(2f * Mathf.PI * cyclesPerLoop * t / LoopSeconds + phase);

    struct OnePole
    {
        float a, y;
        public OnePole(float cutoff) { a = 1f - Mathf.Exp(-2f * Mathf.PI * cutoff / SampleRate); y = 0f; }
        public float Low(float x) { y += a * (x - y); return y; }
    }

    /// <summary>RBJ band-pass (constant 0 dB peak gain).</summary>
    struct Biquad
    {
        float b0, b2, a1, a2, x1, x2, y1, y2;

        public static Biquad BandPass(float f, float q)
        {
            var bq = new Biquad();
            bq.SetBandPass(f, q);
            return bq;
        }

        public void SetBandPass(float f, float q)
        {
            float w = 2f * Mathf.PI * Mathf.Clamp(f, 20f, SampleRate * 0.45f) / SampleRate;
            float alpha = Mathf.Sin(w) / (2f * q);
            float a0 = 1f + alpha;
            b0 = alpha / a0; b2 = -alpha / a0;
            a1 = -2f * Mathf.Cos(w) / a0; a2 = (1f - alpha) / a0;
        }

        public float Run(float x)
        {
            float y = b0 * x + b2 * x2 - a1 * y1 - a2 * y2;
            x2 = x1; x1 = x; y2 = y1; y1 = y;
            return y;
        }
    }

    sealed class Bed
    {
        readonly int n;
        readonly int fold;
        readonly float[] l, r;
        readonly System.Random rng;

        public Bed(int frames, int seed)
        {
            n = frames;
            fold = Mathf.RoundToInt(FoldSeconds * SampleRate);
            l = new float[n];
            r = new float[n];
            rng = new System.Random(seed);
        }

        public float Rand() => (float)rng.NextDouble();
        public float RandomTime() => Rand() * LoopSeconds;

        /// <summary>A continuous layer per channel, rendered past the end and folded into the head.</summary>
        public void Continuous(Action<System.Random, int, int, float[]> render)
        {
            for (int ch = 0; ch < 2; ch++)
            {
                var tmp = new float[n + fold];
                render(new System.Random(rng.Next()), ch, tmp.Length, tmp);
                var dst = ch == 0 ? l : r;
                for (int i = 0; i < n; i++)
                {
                    float x = tmp[i];
                    if (i < fold)
                    {
                        float w = (i + 0.5f) / fold;
                        x = tmp[i] * Mathf.Sin(w * Mathf.PI * 0.5f) + tmp[n + i] * Mathf.Cos(w * Mathf.PI * 0.5f);
                    }
                    dst[i] += x;
                }
            }
        }

        /// <summary>Steady sine whose frequency is snapped to whole cycles per loop; pan −1..1.</summary>
        public void Sine(float freq, float amp, float pan)
        {
            float f = Mathf.Round(freq * LoopSeconds) / LoopSeconds;
            Pan(pan, out float gl, out float gr);
            for (int i = 0; i < n; i++)
            {
                float x = Mathf.Sin(2f * Mathf.PI * f * i / SampleRate) * amp;
                l[i] += x * gl; r[i] += x * gr;
            }
        }

        static void Pan(float pan, out float gl, out float gr)
        {
            float a = (Mathf.Clamp(pan, -1f, 1f) + 1f) * Mathf.PI * 0.25f;
            gl = Mathf.Cos(a) * 1.4142f; gr = Mathf.Sin(a) * 1.4142f;
        }

        void Add(int start, float[] ev, float pan)
        {
            Pan(pan, out float gl, out float gr);
            for (int k = 0; k < ev.Length; k++)
            {
                int i = ((start + k) % n + n) % n;
                l[i] += ev[k] * gl; r[i] += ev[k] * gr;
            }
        }

        int At(float t) => Mathf.RoundToInt(t * SampleRate);

        public void Crackle(float t, float amp, float pan)
        {
            int len = Mathf.RoundToInt((0.002f + 0.004f * Rand()) * SampleRate);
            var ev = new float[len];
            float prev = 0f;
            for (int k = 0; k < len; k++)
            {
                float x = Noise(rng);
                ev[k] = (x - prev) * amp * (1f - k / (float)len);
                prev = x;
            }
            Add(At(t), ev, pan);
        }

        public void Creak(float t, float amp, float pan)
        {
            int len = Mathf.RoundToInt(0.7f * SampleRate);
            var ev = new float[len];
            float f0 = 150f + 60f * Rand(), ph = 0f;
            for (int k = 0; k < len; k++)
            {
                float u = k / (float)len;
                ph += 2f * Mathf.PI * (f0 * (1f + 0.25f * u)) / SampleRate;
                float pulse = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(ph)), 8f);
                ev[k] = pulse * amp * Mathf.Sin(Mathf.PI * u);
            }
            Add(At(t), ev, pan);
        }

        public void Croak(float t, float f, float amp, float pan)
        {
            int len = Mathf.RoundToInt(0.22f * SampleRate);
            var ev = new float[len];
            for (int k = 0; k < len; k++)
            {
                float s = k / (float)SampleRate;
                float gate = Mathf.Pow(0.5f + 0.5f * Mathf.Sin(2f * Mathf.PI * 24f * s), 2f);
                float env = Mathf.Sin(Mathf.PI * k / len);
                ev[k] = (Mathf.Sin(2f * Mathf.PI * f * s) + 0.4f * Mathf.Sin(4f * Mathf.PI * f * s)) * gate * env * amp;
            }
            Add(At(t), ev, pan);
        }

        /// <summary>Short sine bursts: <paramref name="pulses"/> repeats 25 ms apart.</summary>
        public void Tone(float t, float f, float dur, float amp, float pan, int pulses)
        {
            int len = Mathf.RoundToInt(dur * SampleRate);
            for (int p = 0; p < pulses; p++)
            {
                var ev = new float[len];
                for (int k = 0; k < len; k++)
                {
                    float s = k / (float)SampleRate;
                    ev[k] = Mathf.Sin(2f * Mathf.PI * f * (1f + 0.15f * s / dur) * s) * Mathf.Sin(Mathf.PI * k / len) * amp;
                }
                Add(At(t + p * 0.025f), ev, pan);
            }
        }

        public void Drip(float t, float f, float amp, float pan)
        {
            int len = Mathf.RoundToInt(0.09f * SampleRate);
            var ev = new float[len];
            float ph = 0f;
            for (int k = 0; k < len; k++)
            {
                float s = k / (float)SampleRate;
                ph += 2f * Mathf.PI * f * (1f + 0.8f * Mathf.Exp(-s * 60f)) / SampleRate;
                ev[k] = Mathf.Sin(ph) * Mathf.Exp(-s * 45f) * amp;
            }
            Add(At(t), ev, pan);
        }

        public void Clank(float t, float f, float amp, float pan)
        {
            int len = Mathf.RoundToInt(0.8f * SampleRate);
            var ev = new float[len];
            float[] ratios = { 1f, 2.73f, 5.07f, 7.96f };
            for (int k = 0; k < len; k++)
            {
                float s = k / (float)SampleRate, x = 0f;
                for (int p = 0; p < ratios.Length; p++)
                    x += Mathf.Sin(2f * Mathf.PI * f * ratios[p] * s) * Mathf.Exp(-s * (4f + 3f * p)) / (p + 1);
                ev[k] = x * amp;
            }
            Add(At(t), ev, pan);
        }

        public void Chime(float t, float f, float amp, float pan)
        {
            int len = Mathf.RoundToInt(1.4f * SampleRate);
            var ev = new float[len];
            for (int k = 0; k < len; k++)
            {
                float s = k / (float)SampleRate;
                float x = Mathf.Sin(2f * Mathf.PI * f * s) + 0.5f * Mathf.Sin(2f * Mathf.PI * f * 2.76f * s) * Mathf.Exp(-s * 3f)
                          + 0.25f * Mathf.Sin(2f * Mathf.PI * f * 5.4f * s) * Mathf.Exp(-s * 6f);
                ev[k] = x * Mathf.Exp(-s * 2.2f) * Mathf.Min(1f, s * 400f) * amp;
            }
            Add(At(t), ev, pan);
        }

        public void Buzz(float t, float f, float amp, float pan)
        {
            int len = Mathf.RoundToInt(0.3f * SampleRate);
            var ev = new float[len];
            float prev = 0f;
            for (int k = 0; k < len; k++)
            {
                float s = k / (float)SampleRate;
                float sq = Mathf.Sin(2f * Mathf.PI * f * s) >= 0f ? 1f : -1f;
                ev[k] = (sq - prev) * 0.5f * amp * Mathf.Sin(Mathf.PI * k / len);
                prev = sq * 0.6f + prev * 0.4f;
            }
            Add(At(t), ev, pan);
        }

        public float[] Finish(float peakTarget)
        {
            double sl = 0, sr = 0;
            for (int i = 0; i < n; i++) { sl += l[i]; sr += r[i]; }
            float ml = (float)(sl / n), mr = (float)(sr / n), peak = 1e-6f;
            for (int i = 0; i < n; i++)
            {
                l[i] -= ml; r[i] -= mr;
                peak = Mathf.Max(peak, Mathf.Abs(l[i]), Mathf.Abs(r[i]));
            }
            float g = peakTarget / peak;
            var outBuf = new float[n * 2];
            for (int i = 0; i < n; i++) { outBuf[2 * i] = l[i] * g; outBuf[2 * i + 1] = r[i] * g; }
            return outBuf;
        }
    }
}
