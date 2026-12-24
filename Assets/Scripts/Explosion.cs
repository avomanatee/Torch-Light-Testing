using UnityEngine;

public class Explosion : MonoBehaviour
{
    [SerializeField]
    private Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb.AddExplosionForce(20, new Vector3(0.0f, 0.5f, -0.5f), 2);
    }

    // Update is called once per frame
    void Update()
    {
    }
}
