using UnityEngine;

public class PlayerProjectile : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    const string WallTag = "Wall";
    Vector3 moveDirection;
    float speed = 0.5f;
    void Awake()
    {
        //three second lifetime
        Destroy(this.gameObject, 3f);
    }
    public void SetDirection(Vector3 Direction)
    {
        moveDirection = Direction;
        //fallback to make sure it fires towards somewhere if it is zero somehow
        if (moveDirection == Vector3.zero)
        {
            moveDirection.z = 1f;
        }
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        transform.position += moveDirection.normalized * speed;
    }
}
