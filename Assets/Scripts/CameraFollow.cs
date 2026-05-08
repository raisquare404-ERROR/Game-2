using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // The target the camera will follow

    public float minX, maxX;//, minY, maxY; // The boundaries for the camera movement

    public float defaultY;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Auto assign the player 
        if(target==null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.transform;
            }
            else
            {
                return; // wait until player exists
            }
        }



        defaultY = transform.position.y;

        //transform.position = new Vector3(target.position.x, target.position.y, -10f);
    
    }


    // Update is called once per frame
    void LateUpdate()
    {
        if (!target) return;


       
        transform.position = new Vector3(target.position.x, defaultY, -10f);
    }
}
