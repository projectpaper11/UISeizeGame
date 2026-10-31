using System;
using System.Diagnostics;

internal sealed class Spectrum
{
    public const int Bands = 48;
    const int Size = 4096;
    readonly object gate = new object();
    readonly double[] ring = new double[Size], real = new double[Size], imag = new double[Size];
    readonly double[] window = new double[Size], peaks = new double[Bands];
    readonly int[] band = new int[Size / 2];
    readonly Stopwatch age = new Stopwatch();
    int cursor;

    public Spectrum()
    {
        for (int i = 0; i < Size; i++)
            window[i] = 0.5 - 0.5 * Math.Cos(2 * Math.PI * i / (Size - 1));
        for (int i = 1; i < band.Length; i++)
            band[i] = (int)Math.Floor(Bands * Math.Log(i * 48000.0 / Size / 35) / Math.Log(16000.0 / 35));
    }

    public unsafe void Push(IntPtr data, uint frames)
    {
        short* samples = (short*)data;
        lock (gate)
        {
            for (int i = 0; i < frames; i++)
            {
                ring[cursor] = samples == null ? 0 : (samples[2*i] + samples[2*i+1]) / 65536.0;
                cursor = (cursor + 1) % Size;
            }
            age.Restart();
        }
    }

    public void Update(double[] heights, double elapsed)
    {
        Array.Clear(peaks, 0, Bands);
        bool fresh;
        lock (gate)
        {
            fresh = age.IsRunning && age.ElapsedMilliseconds < 150;
            if (fresh)
                for (int i = 0; i < Size; i++) real[i] = ring[(cursor + i) % Size] * window[i];
        }
        if (fresh)
        {
            Array.Clear(imag, 0, Size);
            Transform();
            for (int i = 1; i < band.Length; i++)
            {
                int b = band[i];
                if (b < 0 || b >= Bands) continue;
                peaks[b] = Math.Max(peaks[b], real[i]*real[i] + imag[i]*imag[i]);
            }
        }
        for (int i = 0; i < Bands; i++)
        {
            double db = 10 * Math.Log10(Math.Max(1e-12, peaks[i] * 16 / (Size * Size)));
            double target = Math.Max(0, Math.Min(1, (db + 60) / 60));
            heights[i] += (target - heights[i]) * (1 - Math.Exp(-elapsed / (target > heights[i] ? 0.032 : 0.14)));
        }
    }

    void Transform()
    {
        for (int i = 1, j = 0; i < Size; i++)
        {
            int bit = Size >> 1;
            while ((j & bit) != 0) { j ^= bit; bit >>= 1; }
            j ^= bit;
            if (i < j) { double swap = real[i]; real[i] = real[j]; real[j] = swap; }
        }
        for (int span = 2; span <= Size; span *= 2)
        {
            double angle = -2 * Math.PI / span;
            double stepR = Math.Cos(angle), stepI = Math.Sin(angle);
            for (int start = 0; start < Size; start += span)
            {
                double wr = 1, wi = 0;
                for (int a = start; a < start + span / 2; a++)
                {
                    int b = a + span / 2;
                    double r = wr * real[b] - wi * imag[b], v = wr * imag[b] + wi * real[b];
                    real[b] = real[a] - r; imag[b] = imag[a] - v;
                    real[a] += r; imag[a] += v;
                    double nextR = wr * stepR - wi * stepI;
                    wi = wr * stepI + wi * stepR; wr = nextR;
                }
            }
        }
    }
}
