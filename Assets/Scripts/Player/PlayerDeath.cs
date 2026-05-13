using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    public GameObject player;
   private void DestroyPlayer()
    {
        Destroy(player);
    }
}
