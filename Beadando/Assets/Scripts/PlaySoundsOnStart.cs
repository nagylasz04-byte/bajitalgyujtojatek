using UnityEngine;

public class PlaySoundOnStart : MonoBehaviour
{
    [SerializeField] private AudioClip startSound; // Hangfájl, amit el akarsz játszani
    [SerializeField][Range(0f, 1f)] private float volume = 1f; // Hangero szintje (0-1 között)
    [SerializeField] private bool loop = false; // Legyen-e loopolva a hang

    private AudioSource audioSource;

    void Start()
    {
        // AudioSource komponens hozzáadása, ha nincs
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // Hang beállítása
        if (startSound != null)
        {
            audioSource.clip = startSound;
            audioSource.volume = volume;
            audioSource.loop = loop;
            audioSource.Play();

            // Opcionális: kiírjuk a konzolra, hogy elindult a hang
            Debug.Log($"Hang elindítva: {startSound.name}");
        }
        else
        {
            Debug.LogWarning("Nincs hangfájl kiválasztva!");
        }
    }
}