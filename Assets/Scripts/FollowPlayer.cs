using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public Transform player;          
    public Vector3 offset = new Vector3(0f, 9f, -10f);
    public float followSpeed = 5f;    
    public Vector3 rotationEuler = new Vector3(40f, 0f, 0f);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (player == null)
        {
            player = GameObject.Find("Player").transform;
        }

        transform.rotation = Quaternion.Euler(rotationEuler);
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null)
        {
            return;
        }

        Vector3 targetPos = player.position + offset;

        transform.position = Vector3.Lerp(transform.position, targetPos, followSpeed * Time.deltaTime);
    }
}

