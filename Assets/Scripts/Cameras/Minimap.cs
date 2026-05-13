using UnityEngine;

public class Minimap : MonoBehaviour
{
    private GameObject player;


    private void Awake()
    {
        player = GameObject.FindWithTag("Player");
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void LateUpdate()
    {
        Vector3 newPosition = player.transform.position;
        newPosition.y = transform.position.y;

        transform.position = newPosition;
    }
}
