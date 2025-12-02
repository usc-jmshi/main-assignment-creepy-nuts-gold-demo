using System;
using UnityEngine;

public class RespawnCollectable : MonoBehaviour
{
    public static RespawnCollectable Instance { get; private set; }
    public GameObject healthCol;
    public GameObject dashCol;
    public GameObject enemy;
    private GameObject collectInsta;
    //1 for health collectable, 2 for dash, 3 for enemy
    public int colToSpawn;
    void Awake()
    {
        if (colToSpawn == 0)
        {
            //force health to spawn instead if no integer put in
            colToSpawn = 1;
        }
        SpawnCollectable();
    }

    public void SpawnCollectable()
    {
        if (collectInsta == null)
        {
            switch (colToSpawn)
            {
                case 1:
                    {
                        collectInsta = Instantiate(healthCol, transform.position, Quaternion.identity);
                        break;
                    }
                case 2:
                    {
                        collectInsta = Instantiate(dashCol, transform.position, Quaternion.identity);
                        break;
                    }
                case 3:
                    {
                        collectInsta = Instantiate(enemy, transform.position, Quaternion.identity);
                        break;
                    }
                default:
                    {
                        throw new InvalidCastException("Collectable Int not set to 1-3. Collectablke not spawned.");
                    }
            }
        }
    }


}
