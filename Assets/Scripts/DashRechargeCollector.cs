using UnityEngine;

public class DashRechargeCollector : MonoBehaviour, Collectible
{
    public void AfterCollect()
    {
    }

    public void OnChange()
    {
    }

    public void OnCollect()
    {
        PlayerController.Instance.GiveDash(1);
    }

    public void OnEffect()
    {
    }

    public void OnSpawn()
    {
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void Update()
    {
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<DeathWall>() != null || other.GetComponent<CollectibleController>() != null)
        {
            CollectibleManager.Instance.instantObj.Remove(gameObject);
            Destroy(gameObject);
        }
    }
}
