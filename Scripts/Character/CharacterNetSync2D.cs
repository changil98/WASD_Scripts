using Photon.Pun;
using UnityEngine;

public class CharacterNetSync2D : MonoBehaviour, IPunObservable
{
    [SerializeField] private float smooth = 15f;

    private Rigidbody2D rb;
    private Vector2 netPos;
    private Vector2 netVel;
    private double netTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        netPos = rb.position;
        netTime = PhotonNetwork.Time;

        if (!PhotonNetwork.IsMasterClient)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0;
        }
    }

    private void FixedUpdate()
    {
        if (PhotonNetwork.IsMasterClient) return;

        float lag = (float)(PhotonNetwork.Time - netTime);
        Vector2 predicted = netPos + netVel * lag;

        Vector2 next = Vector2.Lerp(rb.position, predicted, smooth * Time.fixedDeltaTime);
        rb.MovePosition(next);
    }

    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.IsWriting)
        {
            stream.SendNext(rb.position);
            stream.SendNext(rb.linearVelocity);
        }
        else
        {
            netPos = (Vector2)stream.ReceiveNext();
            netVel = (Vector2)stream.ReceiveNext();
            netTime = info.SentServerTime;
        }
    }
}
