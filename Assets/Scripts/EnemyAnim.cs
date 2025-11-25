using UnityEngine;

public class EnemyAnim : MonoBehaviour
{
    public GameObject obj;
    public float maxVal = 1;
    public float minVal = 0.4f;
    public float flashTime = 2;
    public float rotSpeed = 1;
    private bool reverse = true;
    private float val;
    private float timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        val = maxVal;
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(new Vector3(0, rotSpeed,0));


        if (reverse)
        {
            obj.GetComponent<MeshRenderer>().material.color = Color.white * Mathf.Lerp(maxVal, minVal, timer / flashTime);
            timer += Time.deltaTime;

            if(timer > flashTime)
            {
                timer = 0;
                reverse = !reverse;
            }
        }
        else
        {
            obj.GetComponent<MeshRenderer>().material.color = Color.white * Mathf.Lerp(minVal, maxVal, timer / flashTime);
            timer += Time.deltaTime;

            if (timer > flashTime)
            {
                timer = 0;
                reverse = !reverse;
            }
        }
    }
}
