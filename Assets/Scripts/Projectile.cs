using Unity.VisualScripting;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    Transform target;
    float speed = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (target == null) return;
        transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
    }

    public void SetTarget(Transform aTarget)
    {
        target = aTarget;
    }
}
