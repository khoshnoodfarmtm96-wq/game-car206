using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Light : MonoBehaviour
{
    // Reference to the Text component
    public Text displayText;

    // Reference to the Light component
    public UnityEngine.Light myLight;

    void Start()
    {
        // Ensure the light is initially turned on
        myLight.enabled = true;
    }

    void Update()
    {
        // Check if the space key is pressed using the new Input System
        if (Keyboard.current.zKey.wasPressedThisFrame)
        {
            // Toggle the visibility of the light
            myLight.enabled = !myLight.enabled;

            // Update the text
            displayText.text = myLight.enabled ? "Light is ON" : "Light is OFF";
        }
    }
}
