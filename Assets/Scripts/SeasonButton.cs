using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Script untuk tombol pilih season di menu utama.
/// Menampilkan status lock/unlock dan load scene season saat diklik.
/// </summary>
public class SeasonButton : MonoBehaviour
{
    [Header("Season Settings")]
    [SerializeField] private int seasonNumber = 1;
    [SerializeField] private string sceneToLoad = "";

    [Header("UI References")]
    [SerializeField] private Button button;
    [SerializeField] private GameObject lockIcon;
    [SerializeField] private TextMeshProUGUI seasonLabel;

    [Header("Visual Settings")]
    [SerializeField] private Color unlockedColor = Color.white;
    [SerializeField] private Color lockedColor = new Color(0.5f, 0.5f, 0.5f, 1f);

    private Image buttonImage;

    private void Awake()
    {
        if (button == null)
            button = GetComponent<Button>();

        if (button != null)
            buttonImage = button.GetComponent<Image>();
    }

    private void Start()
    {
        UpdateLockState();
    }

    private void OnEnable()
    {
        // Refresh setiap kali tombol aktif (misalnya setelah kembali dari gameplay)
        UpdateLockState();
    }

    /// <summary>
    /// Update tampilan tombol berdasarkan status lock/unlock season.
    /// </summary>
    public void UpdateLockState()
    {
        bool isUnlocked = LevelManager.IsSeasonUnlocked(seasonNumber);

        // Update interactability tombol
        if (button != null)
            button.interactable = isUnlocked;

        // Tampilkan/sembunyikan lock icon
        if (lockIcon != null)
            lockIcon.SetActive(!isUnlocked);

        // Update warna tombol
        if (buttonImage != null)
            buttonImage.color = isUnlocked ? unlockedColor : lockedColor;

        // Update label season
        if (seasonLabel != null)
            seasonLabel.text = $"Season {seasonNumber}";

        Debug.Log($"[SeasonButton] Season {seasonNumber}: isUnlocked={isUnlocked}");
    }

    /// <summary>
    /// Dipanggil saat tombol season diklik.
    /// Assign ke OnClick() di Inspector.
    /// </summary>
    public void OnSeasonButtonClick()
    {
        if (!LevelManager.IsSeasonUnlocked(seasonNumber))
        {
            Debug.Log($"Season {seasonNumber} masih terkunci!");
            return;
        }

        if (string.IsNullOrEmpty(sceneToLoad))
        {
            Debug.LogWarning($"[SeasonButton] sceneToLoad belum diisi untuk Season {seasonNumber}!");
            return;
        }

        Debug.Log($"[SeasonButton] Buka Season {seasonNumber}: {sceneToLoad}");
        SceneManager.LoadScene(sceneToLoad);
    }

    // === EDITOR HELPERS ===
    private void Reset()
    {
        button = GetComponent<Button>();
        seasonLabel = GetComponentInChildren<TextMeshProUGUI>();

        // Cari lock icon otomatis
        Transform lockTransform = transform.Find("Lock");
        if (lockTransform == null) lockTransform = transform.Find("LockIcon");
        if (lockTransform != null) lockIcon = lockTransform.gameObject;
    }

    private void OnValidate()
    {
        if (seasonLabel != null)
            seasonLabel.text = $"Season {seasonNumber}";
    }
}
