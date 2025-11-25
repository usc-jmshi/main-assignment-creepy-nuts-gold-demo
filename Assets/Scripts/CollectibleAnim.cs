using UnityEngine;

public class CollectibleAnim : MonoBehaviour
{
    public float transitionTime = 2;
    public float rotSpeed = 1;
    public float moveSpeed = 0.1f;
    private bool reverse = true;
    private float timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(new Vector3(0, rotSpeed, 0));


        if (reverse)
        {
            transform.position += Vector3.up * moveSpeed * Time.deltaTime;
            timer += Time.deltaTime;

            if (timer > transitionTime)
            {
                timer = 0;
                reverse = !reverse;
            }
        }
        else
        {
            transform.position += Vector3.up * -moveSpeed * Time.deltaTime;
            timer += Time.deltaTime;

            if (timer > transitionTime)
            {
                timer = 0;
                reverse = !reverse;
            }
        }
    }
}
