using UnityEngine;
using UnityEngine.UI;

public class Exit : MonoBehaviour
{
    private void Start()
    {
        // Attach the button click event listener
        Button button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(OnButtonClick);
        }
    }

    void OnButtonClick()
    {
        // Exit the application when the button is clicked
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
