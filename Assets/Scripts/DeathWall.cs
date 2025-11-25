using System;
using UnityEditor.Rendering;
using UnityEngine;

public class DeathWall : MonoBehaviour
{
    public bool Moving;

    [SerializeField] public float _speed;
    [SerializeField] private float maxSpeed;            // highest allowed speed
    [SerializeField] public float speedIncreaseRate = 0.02f;
    [SerializeField] public float startSpeed = 2.5f;
    [SerializeField] private float maxFarDistance = 100f;      // maximum distance player is allowed to be from wall
    [SerializeField] private GameObject player;
    private float wallDistance;

    private void Awake()
    {
        _speed = startSpeed;
        //Getting max speed from player script to avoid mismatching variables
        if (player.TryGetComponent(out PlayerController _))
        {
            maxSpeed = player.GetComponent<PlayerController>().maxMoveSpeed;
        }
    }

    private void Update()
    {
        wallDistance = player.transform.position.z - gameObject.transform.position.z; 

        if (wallDistance > maxFarDistance)
        {
            moveWall(maxSpeed);
        }
        else
        {
            SpeedUp();
        }
    }

    public void Reset()
    {
        Moving = false;

        // Reset speed to starting value (important!!!)
        _speed = startSpeed;

        transform.position = 25 * Vector3.back;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!Moving) return;

        if (collision.gameObject.TryGetComponent(out PlayerController playerController))
        {
            GameManager.Instance.Die(DeathCause.DeathWall);
        }
    }

    private void SpeedUp()
    {
        // Gradually increase speed over time
        if (_speed < maxSpeed)
        {
            _speed += speedIncreaseRate * Time.deltaTime;
        }
        moveWall(_speed);
    }

    private void moveWall(float x)
    {
        if (Moving)
        {
            // Move the wall forward
            transform.position += x * Time.deltaTime * Vector3.forward;
            Debug.Log(x);
        }
    }

}