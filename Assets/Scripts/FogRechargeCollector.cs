using UnityEngine;

public class FogRechargeCollector : MonoBehaviour, Collectible
{
  public float rechargeAmount = 20;
    public float moveDir = 0;
    public float minSpeed = 2;
    public float maxSpeed = 5;
    private float speed = 5;
    public void AfterCollect()
    {
    }

    public void OnChange()
    {
    }

    public void OnCollect()
    {
        CollectibleManager.Instance.health += rechargeAmount;
        if (CollectibleManager.Instance.health > CollectibleManager.Instance.maxHP)
    {
      CollectibleManager.Instance.health = CollectibleManager.Instance.maxHP;
    }

    
    }

    public void OnEffect()
    {
    }

    public void OnSpawn()
    {
        moveDir = Random.Range(0, 1) == 0 ? 1 : -1;
        speed = Random.Range(minSpeed, maxSpeed);
    }

    void Update()
    {
        transform.position += speed * Time.deltaTime * moveDir * Vector3.right;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<DeathWall>() != null || other.GetComponent<CollectibleController>() != null)
        {
            CollectibleManager.Instance.instantObj.Remove(gameObject);
            Destroy(gameObject);
        }

        moveDir *= -1;
    }
}
