using UnityEngine;

public class COLID : MonoBehaviour
{   
    
    public LogicScript logic;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        logic.gameOver();
        collision.GetComponent<GhostScript>().birdIsAlive=false;
    }
}
