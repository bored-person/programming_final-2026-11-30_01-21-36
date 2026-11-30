using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Transform player;
    [SerializeField] float speed;
    [SerializeField] Vector3 offset;
    void Start()
    {
        //yay
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        //we wanna move towards the game object every frame
        //pretty simple stuff
        transform.position = Vector3.Lerp(transform.position, player.position + offset, speed * Time.deltaTime);
    }
}
