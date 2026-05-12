using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Start1 : MonoBehaviour
{
    public string nextLevelName;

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
        // Load the next level when the button is clicked
        SceneManager.LoadScene(nextLevelName);
    }
}
