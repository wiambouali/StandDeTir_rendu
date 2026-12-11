using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class RoundRestarter : MonoBehaviour
{
    [SerializeField] private InputAction restartAction = new InputAction("Restart", InputActionType.Button, "<Keyboard>/r");

    private void OnEnable()
    {
        RoundTimer.RoundOver += AllowRestart;
    }

    private void OnDisable()
    {
        RoundTimer.RoundOver -= AllowRestart;
        restartAction.Disable();
    }

    private void AllowRestart()
    {
        restartAction.Enable();
    }

    private void Update()
    {
        if (restartAction.enabled && restartAction.WasPressedThisFrame())
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
