using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;

public class PlayerRole : MonoBehaviour
{
    [SerializeField] private GameObject playerRole;

    private void Awake()
    {
        foreach (Player player in PhotonNetwork.PlayerList)
        {
            if (player.CustomProperties.TryGetValue("Keys", out var key))
            {
                var obj = Instantiate(playerRole, transform);
                var text = obj.GetComponentInChildren<TMP_Text>();
                text.text = $"{key} / {player.NickName}";
            }
        }
    }
}