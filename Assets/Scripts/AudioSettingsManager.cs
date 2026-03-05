using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AudioSettingsManager : MonoBehaviour
{
    [Header("Audio Sources")]
    public AudioSource musicSource;        // BGM
    public AudioSource[] sfxSources;       // Semua SFX

    [Header("UI Sliders")]
    public Slider musicSlider;
    public Slider sfxSlider;

    [Header("UI Icons - Music")]
    [Tooltip("Ikon untuk tombol audio musik")]
    public Image audioIcon;
    [Tooltip("Teks label tombol toggle musik")]
    public TextMeshProUGUI toggleLabel;

    [Header("UI Icons - SFX")]
    [Tooltip("Ikon untuk audio SFX")]
    public Image sfxIcon;

    [Header("Sprites Volume - Music")]
    [Tooltip("Ikon saat volume penuh (3 gelombang)")]
    public Sprite volumeHighSprite;
    [Tooltip("Ikon saat volume sedang (2 gelombang)")]
    public Sprite volumeMidSprite;
    [Tooltip("Ikon saat volume kecil (1 gelombang)")]
    public Sprite volumeLowSprite;
    [Tooltip("Ikon saat volume 0 / mute")]
    public Sprite volumeMuteSprite;

    [Header("Sprites Volume - SFX")]
    [Tooltip("Ikon SFX saat volume penuh (3 gelombang)")]
    public Sprite sfxHighSprite;
    [Tooltip("Ikon SFX saat volume sedang (2 gelombang)")]
    public Sprite sfxMidSprite;
    [Tooltip("Ikon SFX saat volume kecil (1 gelombang)")]
    public Sprite sfxLowSprite;
    [Tooltip("Ikon SFX saat volume 0 / mute")]
    public Sprite sfxMuteSprite;

    bool audioOn;

    void Start()
    {
        // Load data
        audioOn = PlayerPrefs.GetInt("AudioOn", 1) == 1;

        float musicVol = PlayerPrefs.GetFloat("MusicVolume", 1f);
        float sfxVol = PlayerPrefs.GetFloat("SfxVolume", 1f);

        if (musicSlider != null) musicSlider.value = musicVol;
        if (sfxSlider != null) sfxSlider.value = sfxVol;

        ApplyAudioMuteState();
        ApplyMusic(musicVol);
        ApplySFX(sfxVol);
        UpdateIcon();
        UpdateSfxIcon();
    }

    // ================= GLOBAL AUDIO TOGGLE =================
    public void ToggleAudio()
    {
        audioOn = !audioOn;
        PlayerPrefs.SetInt("AudioOn", audioOn ? 1 : 0);
        ApplyAudioMuteState();
        UpdateIcon();
    }

    private void ApplyAudioMuteState()
    {
        if (musicSource != null)
            musicSource.mute = !audioOn;
    }



    // ================= SLIDERS =================
    public void OnMusicSlider(float value)
    {
        PlayerPrefs.SetFloat("MusicVolume", value);
        ApplyMusic(value);
        UpdateIcon(value); // kirim nilai langsung
    }

    void ApplyMusic(float volume)
    {
        if (musicSource == null) return;
        musicSource.volume = volume;
    }

    public void OnSfxSlider(float value)
    {
        PlayerPrefs.SetFloat("SfxVolume", value);
        ApplySFX(value);
        UpdateSfxIcon(value); // kirim nilai langsung
    }

    void ApplySFX(float volume)
    {
        if (sfxSources == null) return;
        foreach (AudioSource sfx in sfxSources)
            if (sfx != null) sfx.volume = volume;
    }

    // ================= ICONS =================
    void UpdateIcon(float vol = -1f)
    {
        if (audioIcon != null)
        {
            // Kalau tidak ada value masuk, baca dari slider
            float v = vol >= 0f ? vol : (musicSlider != null ? musicSlider.value : 1f);
            audioIcon.sprite = GetVolumeSprite(v, audioOn, volumeHighSprite, volumeMidSprite, volumeLowSprite, volumeMuteSprite);
        }
        if (toggleLabel != null)
            toggleLabel.text = audioOn ? "Mute" : "Unmute";
    }

    void UpdateSfxIcon(float vol = -1f)
    {
        Debug.Log($"[SFX] UpdateSfxIcon dipanggil vol={vol}");
        if (sfxIcon != null)
        {
            float v = vol >= 0f ? vol : (sfxSlider != null ? sfxSlider.value : 1f);
            Sprite chosen = GetVolumeSprite(v, true, sfxHighSprite, sfxMidSprite, sfxLowSprite, sfxMuteSprite);
            Debug.Log($"[SFX] v={v}, chosen={chosen?.name}");
            sfxIcon.sprite = chosen;
        }
        else
        {
            Debug.LogWarning("[SFX] sfxIcon belum di-assign!");
        }
    }

    Sprite GetVolumeSprite(float vol, bool isOn, Sprite high, Sprite mid, Sprite low, Sprite mute)
    {
        if (!isOn || vol <= 0f) return mute;
        if (vol <= 0.33f) return low;
        if (vol <= 0.66f) return mid;
        return high;
    }

    // ================= DEBUG/RESET =================
    /// <summary>
    /// Reset semua audio settings ke default (Audio ON, volume 100%).
    /// </summary>
    [ContextMenu("Reset Audio Settings")]
    public void ResetAudioSettings()
    {
        PlayerPrefs.SetInt("AudioOn", 1);
        PlayerPrefs.SetFloat("MusicVolume", 1f);
        PlayerPrefs.SetFloat("SfxVolume", 1f);
        PlayerPrefs.Save();

        audioOn = true;

        if (musicSlider != null) musicSlider.value = 1f;
        if (sfxSlider != null) sfxSlider.value = 1f;

        ApplyAudioMuteState();
        ApplyMusic(1f);
        ApplySFX(1f);
        UpdateIcon();
        UpdateSfxIcon();

        Debug.Log("Audio settings reset!");
    }

    /// <summary>
    /// Force play musik sekarang.
    /// </summary>
    [ContextMenu("Force Play Music")]
    public void ForcePlayMusic()
    {
        if (musicSource != null)
        {
            musicSource.mute = false;
            musicSource.volume = 1f;
            if (!musicSource.isPlaying)
            {
                musicSource.Play();
            }
            Debug.Log("Music forced to play!");
        }
        else
        {
            Debug.LogError("Music Source belum di-assign!");
        }
    }
}

