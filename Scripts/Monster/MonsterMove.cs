using Photon.Pun;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class MonsterMove : MonoBehaviour
{
    [SerializeField] private Tilemap waypoint;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float arriveDistance = 0.05f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    private Vector2 startPoint;
    private Vector2 endPoint;
    private Vector2 targetPoint;

    private Vector3 prevPos;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        BoundsInt bounds = waypoint.cellBounds;
        List<Vector3> worldPoints = new List<Vector3>();

        foreach (var cellPos in bounds.allPositionsWithin)
        {
            if (!waypoint.HasTile(cellPos)) continue;
            worldPoints.Add(waypoint.GetCellCenterWorld(cellPos));
        }

        if (worldPoints.Count != 2)
        {
            Destroy(gameObject);
            return;
        }

        startPoint = worldPoints[0];
        endPoint = worldPoints[1];
        targetPoint = endPoint;

        if (PhotonNetwork.IsMasterClient)
            rb.position = startPoint;
        else
            rb.bodyType = RigidbodyType2D.Kinematic;

        prevPos = transform.position;
    }

    private void Update()
    {
        Vector2 moveDir = transform.position - prevPos;
        if (Mathf.Abs(moveDir.x) > 0.0001f)
            spriteRenderer.flipX = moveDir.x > 0f;

        prevPos = transform.position;
    }

    private void FixedUpdate()
    {
        if (!PhotonNetwork.IsMasterClient) return;

        Vector2 current = rb.position;
        Vector2 next = Vector2.MoveTowards(current, targetPoint, speed * Time.fixedDeltaTime);
        rb.MovePosition(next);

        if ((targetPoint - next).sqrMagnitude <= arriveDistance * arriveDistance)
            targetPoint = (targetPoint == endPoint) ? startPoint : endPoint;
    }
}