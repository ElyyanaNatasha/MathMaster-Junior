using UnityEngine;

public class UIButtonSound : MonoBehaviour
{
    public AudioSource sfxSource;
    public AudioClip clickSound;

    public void PlayClickSound()
    {
        if (sfxSource != null && clickSound != null)
        {
            sfxSource.PlayOneShot(clickSound);
        }
    }
}
