using UnityEngine;

public class Lab3_GlobalControl : MonoBehaviour
{
    void Update()
    {
        

        // Phím M (Mute): Chỉ tắt tiếng (Volume), nhạc vẫn chạy ngầm
        if (Input.GetKeyDown(KeyCode.M))
        {
            // Kiểm tra: Nếu volume đang > 0 thì gán về 0 (Tắt), ngược lại gán về 1 (Bật)
            AudioListener.volume = (AudioListener.volume > 0) ? 0 : 1;
            Debug.Log("Mute State: " + (AudioListener.volume == 0));
        }

        // Phím P (Pause): Dừng hẳn thời gian của âm thanh
        if (Input.GetKeyDown(KeyCode.P))
        {
            // Đảo ngược trạng thái pause
            AudioListener.pause = !AudioListener.pause;
            Debug.Log("Pause State: " + AudioListener.pause);
        }
    }
}