using UnityEngine;

public class player2 : MonoBehaviour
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

        if (Input.GetKey(KeyCode.LeftArrow)) horizontal = -1f;
        else if (Input.GetKey(KeyCode.RightArrow)) horizontal = 1f;
        else horizontal = 0f;
        playerAnimator.SetFloat("catrun",horizontal);
    }
}
