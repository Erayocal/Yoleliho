// bu script audio clip i wav byte dizisine cevirir
using System;
using System.IO;
using UnityEngine;

public static class WavUtility
{
    public static void FromAudioClip(AudioClip clip, out byte[] bytes)
    {
        float[] samples = new float[clip.samples * clip.channels];
        clip.GetData(samples, 0);

        using (MemoryStream stream = new MemoryStream())
        {
            int hz = clip.frequency;
            int channels = clip.channels;
            int samplesLength = samples.Length;

            // wav header olustur
            byte[] riff = System.Text.Encoding.UTF8.GetBytes("RIFF");
            stream.Write(riff, 0, 4);
            stream.Write(BitConverter.GetBytes(36 + samplesLength * 2), 0, 4);
            byte[] wave = System.Text.Encoding.UTF8.GetBytes("WAVE");
            stream.Write(wave, 0, 4);

            byte[] fmt = System.Text.Encoding.UTF8.GetBytes("fmt ");
            stream.Write(fmt, 0, 4);
            stream.Write(BitConverter.GetBytes(16), 0, 4);
            stream.Write(BitConverter.GetBytes((short)1), 0, 2);
            stream.Write(BitConverter.GetBytes((short)channels), 0, 2);
            stream.Write(BitConverter.GetBytes(hz), 0, 4);
            stream.Write(BitConverter.GetBytes(hz * channels * 2), 0, 4);
            stream.Write(BitConverter.GetBytes((short)(channels * 2)), 0, 2);
            stream.Write(BitConverter.GetBytes((short)16), 0, 2);

            byte[] dataString = System.Text.Encoding.UTF8.GetBytes("data");
            stream.Write(dataString, 0, 4);
            stream.Write(BitConverter.GetBytes(samplesLength * 2), 0, 4);

            // float -> short
            foreach (var sample in samples)
            {
                short s = (short)Mathf.Clamp(sample * 32767f, short.MinValue, short.MaxValue);
                stream.Write(BitConverter.GetBytes(s), 0, 2);
            }

            bytes = stream.ToArray();
        }
    }
}
