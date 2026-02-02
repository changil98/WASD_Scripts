using Photon.Pun;
using UnityEngine;

public class Spike : MonoBehaviour
{
    private Animator animator;
    private PhotonView photonView;

    [SerializeField] private float interval = 3f;

    private double startTime;
    private double nextSpikeTime;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        photonView = GetComponent<PhotonView>();
    }

    private void Start()
    {
        if (PhotonNetwork.IsMasterClient)
        {
            double masterNow = PhotonNetwork.Time;

            double masterStartTime = masterNow;

            photonView.RPC(nameof(RPC_SetStartTime),
                           RpcTarget.AllBuffered,
                           masterStartTime);
        }
    }

    private void Update()
    {
        if (startTime <= 0) return;

        double now = PhotonNetwork.Time;

        if (now >= nextSpikeTime)
        {
            animator.SetTrigger("Start");
            nextSpikeTime += interval;
        }
    }

    [PunRPC]
    private void RPC_SetStartTime(double masterStartTime)
    {
        startTime = masterStartTime;

        double now = PhotonNetwork.Time;

        double passed = now - startTime;
        int cycles = Mathf.FloorToInt((float)(passed / interval));

        nextSpikeTime = startTime + (cycles + 1) * interval;
    }
}