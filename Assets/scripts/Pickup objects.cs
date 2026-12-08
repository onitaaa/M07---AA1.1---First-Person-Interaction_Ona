using UnityEngine;
using UnityEngine.InputSystem;

public class Pickupobjects : MonoBehaviour
{

    private GameObject PickedObject = null;
    RaycastHit choque;
    public float Distance = 2;
    public float hitDistance;
    bool cogido = false;


    void Update()
    {
        if (PickedObject != null)
        {
     
        }

        if (Physics.Raycast(transform.position, transform.forward, out choque, Distance))
        {
            PickedObject = choque.collider.gameObject;
            hitDistance = choque.distance;

            if (Keyboard.current.eKey.wasPressedThisFrame) cogido = !cogido;
            
        }
        else
        {
            PickedObject = null;
        }

        if (cogido && PickedObject != null)
        {
            PickedObject.GetComponent<Rigidbody>().useGravity = false;
            PickedObject.GetComponent<Rigidbody>().isKinematic = true;
            PickedObject.transform.position = transform.position + transform.forward * 2;
        }
        else if (PickedObject != null)
        {
            PickedObject.GetComponent<Rigidbody>().useGravity = true;
            PickedObject.GetComponent<Rigidbody>().isKinematic = false;
        }
    }
}
    