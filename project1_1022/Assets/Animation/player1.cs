using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public Animator playerAnimator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float horizontal = 0f;

        if (Input.GetKey(KeyCode.A)) horizontal = -1f;
        else if (Input.GetKey(KeyCode.D)) horizontal = 1f;
        else horizontal = 0f;
       
        playerAnimator.SetFloat("dogrun",horizontal);
    }
}
