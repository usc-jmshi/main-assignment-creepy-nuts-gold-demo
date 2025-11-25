using UnityEngine;

public class EnemyCollectible : MonoBehaviour, Collectible
{
    public float pushDistance = 300;
    public float detectableDistance = 10;

    public float moveDir = 0;
    public float minSpeed = 2;
    public float maxSpeed = 5;

    private float speed = 0;
    public void AfterCollect()
    {
    }

    public void OnChange()
    {
    }

    public void OnCollect()
    {
        Debug.Log("Touched");
        Debug.Log(CollectibleManager.Instance.player.GetComponent<Rigidbody>());
        CollectibleManager.Instance.player.GetComponent<Rigidbody>().AddForce((1.5f * Vector3.up - Vector3.forward) * pushDistance);
        //CollectibleManager.Instance.player.transform.position -= Vector3.forward * 10;
    }

    public void OnEffect()
    {
    }

    public void OnSpawn()
    {
        moveDir = Random.Range(0, 2) == 0 ? 1 : -1;
        speed = Random.Range(minSpeed, maxSpeed);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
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
