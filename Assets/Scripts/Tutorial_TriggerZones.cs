using Unity.VisualScripting;
using UnityEngine;

public class Tutorial_TriggerZones : MonoBehaviour
{
    private float currentZPos;
    public GameObject spawnPoint;
    private int lastZone = 8;
    [SerializeField]
    private DeathWall _deathWall;



    private void OnTriggerEnter(Collider other)
    {
        if (other.tag != "Player")
        {
            return;
        }
        currentZPos = other.transform.position.z;
        spawnPoint.transform.position = new Vector3(spawnPoint.transform.position.x, spawnPoint.transform.position.y, currentZPos);

    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag != "Player")
        {
            return;
        }
        if (gameObject.GetComponent<Tutorial_uiScript>().zoneInt != lastZone)
        {
            return;
        }
        if (_deathWall != null){
            _deathWall._speed = 1f;
            _deathWall.Moving = true;
        }
    }
    
    
    
}
