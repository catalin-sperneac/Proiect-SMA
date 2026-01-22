using UnityEngine;


public class CoinPickup : MonoBehaviour
{
    private GameManager gameManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 20.0f * Time.deltaTime, 0);
        transform.position = new Vector3(transform.position.x, 1.5f, transform.position.z);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            gameManager.temporaryScore++;
            Destroy(gameObject);
        }
    }
}
