using UnityEngine;

public class character : MonoBehaviour
{
    //-----
    int vidas = 1;
    [SerializeField]protected float vel;
    protected Vector2 inputMove;
    private void Start()
    {
        
    }
    private void ficedUpdate()
    {

    }
    public void Move()
    {
        Vector3 direction = new Vector3(inputMove.x, 0, inputMove.y);
        transform.Translate(direction*vel*Time.deltaTime);
    }
    private void Update()
    {

    }
    //---
    void ImprimeMensaje()
    {

    }
}
