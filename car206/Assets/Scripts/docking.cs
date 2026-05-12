using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class docking : MonoBehaviour
{
    public Text confirmationText;
    public AudioClip touchSound; // Assign the audio clip in the Inspector                 برای رفتن به مرحله بعد از این کد استفاده میشود
    public string nextLevelName; // Assign the next level scene name in the Inspector

    private AudioSource audioSource;

    private void Start()
    {
        // Get the AudioSource component on the cube
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            // If AudioSource component is not present, add one
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // Assign the audio clip to the AudioSource
        audioSource.clip = touchSound;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            confirmationText.text = "win"; // Line 31
            VanishCube();
            PlayTouchSound();
            Invoke("LoadNextLevel", 1f);
        }
    }

    void VanishCube()
    {
        // Disable the cube renderer to make it vanish
        Renderer cubeRenderer = GetComponent<Renderer>();
        if (cubeRenderer != null)
        {
            cubeRenderer.enabled = false;
        }
    }

    void PlayTouchSound()
    {
        // Play the assigned audio clip
        if (audioSource != null && touchSound != null)
        {
            audioSource.Play();
        }
    }

    void LoadNextLevel()
    {
        // Load the next level scene
        SceneManager.LoadScene(nextLevelName);
    }
}
