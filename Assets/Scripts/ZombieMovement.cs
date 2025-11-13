using UnityEngine;

public class ZombieMovement : MonoBehaviour
{
    [SerializeField]
    private float speed = 1.0f;

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime);
    }
}
