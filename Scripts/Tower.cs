using UnityEngine;

public class Tower : MonoBehaviour
{
    [SerializeField] private GameObject lazers;
    [SerializeField] private float speed = 10f;

    private void Update()
    {
        lazers.transform.Rotate(0, 0, speed * Time.deltaTime);
    }
}