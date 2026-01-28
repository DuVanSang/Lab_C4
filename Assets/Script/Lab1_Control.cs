using UnityEngine;

public class Lab1_Control : MonoBehaviour
{
    private AudioSource audioSource;

    void Start()
    {
        // Lấy component AudioSource gắn trên object này
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        // Nhấn Space để Play
        if (Input.GetKeyDown(KeyCode.Space))
        {
            audioSource.Play();
            Debug.Log("Playing Sound");
        }

        // Nhấn S để Stop
        if (Input.GetKeyDown(KeyCode.S))
        {
            audioSource.Stop();
            Debug.Log("Stopped Sound");
        }
    }
}