using UnityEngine;
using UnityEngine.InputSystem;
public class VerticalRotation : MonoBehaviour
{
    public float speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.localEulerAngles = transform.localEulerAngles + new Vector3(-Mouse.current.delta.value.y, 0, 0) * speed;
    }
}
