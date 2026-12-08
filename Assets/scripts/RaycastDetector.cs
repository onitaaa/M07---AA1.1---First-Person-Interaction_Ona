using UnityEngine;

public class RaycastDetector : MonoBehaviour
{
    public float Distance = 2;
    public LayerMask mascara;
    public bool haChocado;
    public RaycastHit choque;

    void Start()

    {
        
    }
    void Update()
    {
        Debug.DrawRay(transform.position, transform.forward * Distance, Color.pink);
        
        haChocado = Physics.Raycast(transform.position, transform.forward,out choque, Distance);
    
    }
} 
