using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class IntroController : MonoBehaviour
{
    [Header("References")]
    public VideoPlayer videoPlayer; // Kéo VideoManager vào đây
    public Button skipButton;       // Kéo nút Skip vào đây
    public RawImage screenDisplay;  // Kéo UI RawImage vào đây (để xử lý màn hình đen)

    [Header("Settings")]
    public string nextSceneName = "GameScene"; // Tên scene muốn chuyển tới

    void Start()
    {
        // 1. Ẩn màn hình video ban đầu (để tránh màu đen xì trước khi video load xong)
        screenDisplay.color = Color.black; 

        // 2. Đăng ký các sự kiện (Event Subscription)
        // Lab 7: Sự kiện khi video load xong
        videoPlayer.prepareCompleted += OnVideoPrepared;
        
        // Lab 7: Sự kiện khi video chạy hết
        videoPlayer.loopPointReached += OnVideoEnd;

        // Sự kiện nút bấm Skip
        skipButton.onClick.AddListener(OnSkipClicked);

        // 3. Bắt đầu nạp video vào bộ nhớ (Buffering)
        // Khi nạp xong, nó sẽ tự gọi hàm OnVideoPrepared bên dưới
        videoPlayer.Prepare(); 
    }

    // Hàm này chạy khi Video đã sẵn sàng (Lab 7 Yêu cầu)
    void OnVideoPrepared(VideoPlayer vp)
    {
        Debug.Log("Video đã load xong! Bắt đầu phát.");
        
        // Hiện hình ảnh lên (trả về màu trắng để hiển thị đúng màu video)
        screenDisplay.color = Color.white; 
        
        // Bắt đầu chạy
        vp.Play();
    }

    // Hàm này chạy khi Video hết (Lab 7 Yêu cầu + Mini Project)
    void OnVideoEnd(VideoPlayer vp)
    {
        Debug.Log("Video kết thúc.");
        LoadNextLevel();
    }

    // Hàm này chạy khi nhấn nút Skip (Mini Project)
    void OnSkipClicked()
    {
        Debug.Log("Người chơi đã Skip.");
        LoadNextLevel();
    }

    void LoadNextLevel()
    {
        // Hủy đăng ký sự kiện để tránh lỗi memory leak (thói quen tốt của dev)
        videoPlayer.loopPointReached -= OnVideoEnd;
        
        // Chuyển Scene
        SceneManager.LoadScene(nextSceneName);
    }
}