using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    public GameObject playerPrefab; // Reference to the player prefab

    public Transform spawnPoint; // Reference to the spawn point

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        GameObject player = Instantiate(playerPrefab, spawnPoint.position, Quaternion.identity);

        //  Assign camera target
        CameraFollow cam = Camera.main.GetComponent<CameraFollow>();
        if (cam != null)
        {
            cam.target = player.transform;
            // Instantiate(playerPrefab, spawnPoint.position, Quaternion.identity);
        }
    }
    // Update is called once per frame
    void Update()
    {

    }

}