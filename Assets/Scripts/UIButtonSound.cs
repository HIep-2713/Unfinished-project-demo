using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class UIButtonSound : MonoBehaviour
{
    public AudioClip clickSound;
    private AudioSource audioSource;

    void Start()
    {
        // Tìm AudioSource trong scene
        audioSource = FindObjectOfType<AudioSource>();

        // L?y button g?n script này
        Button btn = GetComponent<Button>();
        if (btn != null)
            btn.onClick.AddListener(PlaySound);
    }

    void PlaySound()
    {
        if (audioSource != null && clickSound != null)
            audioSource.PlayOneShot(clickSound);
    }
}
