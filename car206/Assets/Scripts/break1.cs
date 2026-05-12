using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class break1 : MonoBehaviour
{

    // Reference to the Light component     این کد برای روشن شدن چراغ ترمز استفاده شده است .
    public UnityEngine.Light myLight;

    void Start()
    {
        // Ensure the light is initially turned off
        myLight.enabled = false;
    }

    void Update()
    {
        // Check if the space key is pressed using the new Input System
        if (Keyboard.current.spaceKey.isPressed)
        {
            // Turn on the light
            myLight.enabled = true;

        }
        else
        {
            // Turn off the light
            myLight.enabled = false;

        }
    }
}
