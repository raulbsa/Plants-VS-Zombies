using UnityEngine;

public class Peashooter : MonoBehaviour
{
    [Header("Referencias")]
    public GameObject projectilePrefab;
    public Transform shootPoint;

    public float fireRate = 2.0f;
    
    private float nextFire = 0.0f;
    // Update is called once per frame
    void Update()
    {
        if (Time.time > nextFire)
        {
            Shoot();
            nextFire = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        Instantiate(projectilePrefab, shootPoint.position, Quaternion.identity);
    }
}
