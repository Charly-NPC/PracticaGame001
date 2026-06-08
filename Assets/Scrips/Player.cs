using UnityEngine;
using UnityEngine.InputSystem;

public class Player : character
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    { 

    }
    void FixedUpdate()
    {
        Move();
    }
    void FicedUpdate()
    {
        
    }
    public void OnMove(InputValue inputValue)
    {
        inputMove = inputValue.Get<Vector2>();
    }
    public void Move()
    {
        base.Move();
    }
}
