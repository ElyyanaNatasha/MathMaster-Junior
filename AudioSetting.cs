using UnityEngine;
using UnityEngine.UI;

public class AudioSetting : MonoBehaviour
{
    public AudioSource bgmSource;        // Drag your BGM AudioSource here
    public Button muteButton;            // Drag your mute button here
    public Sprite muteIcon;              // Optional: speaker-off icon
    public Sprite unmuteIcon;            // Optional: speaker-on icon
    public AudioClip clickSound;         // Optional: click sound when pressing the button
    public AudioSource sfxSource;        // For playing the click sound

    private bool isMuted = false;
    private Image buttonImage;

    void Start()
    {
        buttonImage = muteButton.GetComponent<Image>();

        // Load mute state
        isMuted = PlayerPrefs.GetInt("BGM_Muted", 0) == 1;
        ApplyMuteState();

        muteButton.onClick.AddListener(ToggleMute);
    }

    public void ToggleMute()
    {
        isMuted = !isMuted;
        ApplyMuteState();

        PlayerPrefs.SetInt("BGM_Muted", isMuted ? 1 : 0);

        // Play click sound
        if (clickSound != null && sfxSource != null)
            sfxSource.PlayOneShot(clickSound);
    }

    private void ApplyMuteState()
    {
        if (bgmSource != null)
            bgmSource.mute = isMuted;

        if (buttonImage != null)
            buttonImage.sprite = isMuted ? muteIcon : unmuteIcon;
    }

    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
}
