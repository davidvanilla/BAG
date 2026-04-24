using UnityEngine;

public class PlayerIKProxy : MonoBehaviour
{
    private Player player;


    private void Start()
    {
        player = GetComponentInParent<Player>();
    }

    void OnAnimatorIK(int layerIndex)
    {
        if (player != null)
            player.HandleAnimatorIK(layerIndex);
    }
}