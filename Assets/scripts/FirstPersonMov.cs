
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class FirstPersonMovement : MonoBehaviour
{
    public float speed = 5f;
    public float rayoDistancia = 2f;
    public float rayoOrigen = 2f;
    public float fuerzaSalto = 5f;
    internal object movement;
    internal object direction;
    private Rigidbody rb;
    private float timer = 1.0f;
    public Image recarga;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 dir = new Vector3(0, 0, 0);
        if (Physics.Raycast(transform.position - new Vector3(0, rayoOrigen, 0), -transform.up, rayoDistancia))
        {
            timer = 1.0f;
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                rb.AddForce(transform.up * fuerzaSalto, ForceMode.Impulse);
            }
            Debug.DrawRay(transform.position - new Vector3(0, rayoOrigen, 0), -transform.up * rayoDistancia, Color.blue);


            if (Keyboard.current.sKey.isPressed)
            {
                dir.z = -1;
            }
            if (Keyboard.current.wKey.isPressed)
            {
                dir.z = 1;
            }
            if (Keyboard.current.dKey.isPressed)
            {
                dir.x = 1;
            }
            if (Keyboard.current.aKey.isPressed)
            {
                dir.x = -1;
            }
        }
        else
        {
            Debug.DrawRay(transform.position - new Vector3(0, rayoOrigen, 0), -transform.up * rayoDistancia, Color.red);
            if (Keyboard.current.spaceKey.isPressed && timer >= 0)
            {
                rb.AddForce(transform.up * fuerzaSalto);
                timer -= Time.deltaTime;
            }
        }

        recarga.fillAmount = timer;


        dir = transform.TransformDirection(dir);
        transform.position = transform.position + dir * speed * Time.deltaTime;
    }
}


