using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
public class GhostScript : MonoBehaviour
{   
    public Rigidbody2D myRigidbody;
    public float flapStrength;
    public LogicScript logic;
    public bool birdIsAlive = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {   
        if (Input.GetKeyDown(KeyCode.Space)==true && birdIsAlive==true)
        {
            myRigidbody.linearVelocity = Vector2.up * flapStrength;
        }   
        if(Input.GetKey(KeyCode.Q)==true){
           Application.Quit();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        logic.gameOver();
        birdIsAlive = false;
    }
}
