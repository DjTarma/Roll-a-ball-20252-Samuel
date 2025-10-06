using UnityEngine;
using System.Collections.Generic;

public class PickUpManager : MonoBehaviour
{
    public List<GameObject> pickups = new List<GameObject>();

    void Start()
    {
        // Preenche a lista se os pickups já estiverem na cena
        pickups.Clear();
        foreach (GameObject obj in GameObject.FindGameObjectsWithTag("PickUp"))
        {
            pickups.Add(obj);
        }
    }

    public void RespawnPickups()
    {
        foreach (GameObject pickup in pickups)
        {
            if (pickup != null)
                pickup.SetActive(true);
        }
    }
}
