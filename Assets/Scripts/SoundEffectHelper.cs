using UnityEngine;

public static class SoundEffectHelper
{
    /// <summary>
    /// Memutar audio clip secara 2D (tidak terpengaruh posisi spatial 3D)
    /// dan otomatis menghancurkan objek audio temporary setelah audio selesai diputar.
    /// Sangat cocok untuk suara ledakan musuh atau pengambilan power-up saat objek aslinya di-Destroy.
    /// </summary>
    public static void Play2D(AudioClip clip, float volume = 1f, float pitch = 1f)
    {
        if (clip == null) return;

        GameObject soundObj = new GameObject("SFX_" + clip.name);
        AudioSource audioSource = soundObj.AddComponent<AudioSource>();
        audioSource.clip = clip;
        audioSource.volume = Mathf.Clamp01(volume);
        audioSource.pitch = pitch;
        audioSource.spatialBlend = 0f; // Pure 2D audio
        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.Play();

        float duration = clip.length / Mathf.Max(0.1f, pitch) + 0.15f;
        Object.Destroy(soundObj, duration);
    }
}
