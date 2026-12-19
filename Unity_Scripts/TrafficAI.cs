using UnityEngine;

public class TrafficAI : MonoBehaviour
{
    public float cruiseSpeed = 18f;
    public float laneX = 0f;
    public float respawnZ = 180f;
    public float despawnZ = -30f;

    private Transform player;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;
    }

    void Update()
    {
        transform.Translate(Vector3.forward * cruiseSpeed * Time.deltaTime, Space.Self);

        if (player != null && transform.position.z < player.position.z + despawnZ)
        {
            Vector3 newPos = new Vector3(laneX, transform.position.y, player.position.z + respawnZ + Random.Range(0f, 60f));
            transform.position = newPos;
        }
    }
}
