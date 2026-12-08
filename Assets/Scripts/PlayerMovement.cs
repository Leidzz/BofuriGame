using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    void Update()
    {
        Vector3 direction = Vector3.zero;

        if (Keyboard.current.wKey.isPressed) direction.z += 1;
        if (Keyboard.current.sKey.isPressed) direction.z -= 1;
        if (Keyboard.current.aKey.isPressed) direction.x -= 1;
        if (Keyboard.current.dKey.isPressed) direction.x += 1;

        transform.Translate(direction.normalized * speed * Time.deltaTime);
    }
}