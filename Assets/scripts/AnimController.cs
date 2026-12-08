using UnityEngine;
using UnityEngine.InputSystem;

public class AnimController : MonoBehaviour
{
    Animator animator;
 
    void Start()
    {
        animator = GetComponent<Animator>();    
    }


    void Update()
    {
        if (Keyboard.current.wKey.isPressed)
        {

            animator.SetBool("adelante", true);
        }
        else if (Keyboard.current.sKey.isPressed)
        {
            animator.SetBool("atras", true);    
        }
        else if (Keyboard.current.aKey.isPressed)
        {

            animator.SetBool("dereita", true);
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            animator.SetBool("dereita", true);        
        }
        else
        {
            animator.SetBool("adelante", false);
            animator.SetBool("atras", false);
            animator.SetBool("dereita", false);
            //animator.SetBool("izquierda", false);
        }
       
       
    }
}
