using UnityEngine;

public class Saw : MonoBehaviour
{
    private float speed = 100f;

    private void Update()
    {
        transform.Rotate(Vector3.forward * speed * Time.deltaTime);
    }
}