using UnityEngine;

public class DashIndicatorBehavior : MonoBehaviour
{
    public Transform player;
    private float distanceInFront = 1.5f;

    void Awake()
    {
        
    }
    // Update is called once per frame
    void Update()
    {
        transform.position = player.transform.position + player.transform.forward * distanceInFront;
    }
}
