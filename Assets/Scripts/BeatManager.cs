using System;
using UnityEngine;

public class BeatManager : MonoBehaviour
{
    public AudioSource musicSource;
    public float bpm = 120f;
    public int beatsPerBar = 4;
    public event Action<int, int> OnBeat;

    double songStartDspTime;
    double secPerBeat => 60.0 / bpm;
    long beatCount = -1;

    void Start()
    {
        if (musicSource == null) Debug.LogError("MusicSource not assigned");
        songStartDspTime = AudioSettings.dspTime + 0.2;
        musicSource.PlayScheduled(songStartDspTime);
    }

    void Update()
    {
        double dspTime = AudioSettings.dspTime;
        double songTime = dspTime - songStartDspTime;
        if (songTime < 0) return;

        long newBeat = (long)(songTime / secPerBeat);
        if (newBeat > beatCount)
        {
            beatCount = newBeat;
            int beatInBar = (int)(beatCount % beatsPerBar) + 1;
            OnBeat?.Invoke((int)beatCount, beatInBar);
        }
    }

    public float TimeToNearestBeat()
    {
        double dspTime = AudioSettings.dspTime;
        double songTime = dspTime - songStartDspTime;
        double beats = songTime / secPerBeat;
        double nearestBeatTime = Math.Round(beats) * secPerBeat;
        return (float)(songTime - nearestBeatTime);
    }

    public bool IsInTimingWindow(float windowSeconds)
    {
        return Mathf.Abs(TimeToNearestBeat()) <= windowSeconds;
    }

    public double GetSongStartDspTime() => songStartDspTime;
    public double GetSecPerBeat() => secPerBeat;
}