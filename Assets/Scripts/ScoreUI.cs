using System;
using UnityEngine;
using UnityEngine.UIElements;

public class ScoreUI : MonoBehaviour
{
    [Header("Score Sources")]
    public GameObject player;
    public GameObject startPlatform;
    public GameObject deathWall;

    [Header("Runtime Data")]
    public float distanceTraveled;
    public float wallDistance;
    public float maxDistance = 0f;
    public float time;
    public bool startTimer;

    // UI Toolkit Elements
    private Label distanceValueLabel;
    private Label wallValueLabel;
    private Label timeValueLabel;

    private void OnEnable()
    {
        var uiDoc = GetComponent<UIDocument>();
        var root = uiDoc.rootVisualElement;

        distanceValueLabel = root.Q<Label>("distance-value");
        wallValueLabel = root.Q<Label>("wall-value");
        timeValueLabel = root.Q<Label>("time-value");

        distanceValueLabel.text = "0";
        wallValueLabel.text = "0";
        timeValueLabel.text = "0.00";
    }

    private void Update()
    {
        if (player == null || startPlatform == null || deathWall == null){
            return;
        }
        CalculateDistances();
        UpdateHUD();
    }

    private void CalculateDistances()
    {
        // --- DISTANCE TRAVELED ---
        distanceTraveled = player.transform.position.z - startPlatform.transform.position.z;
        distanceTraveled -= 2f;
        if (distanceTraveled < 0) distanceTraveled = 0;

        // Track the MAX distance traveled for scoreboard
        if (distanceTraveled > maxDistance)
            maxDistance = distanceTraveled;

        // --- WALL GAP ---
        wallDistance = player.transform.position.z - deathWall.transform.position.z;
        if (wallDistance < 0) wallDistance = 0;
    }

    private void UpdateHUD()
    {
        if (startTimer)
            time += Time.deltaTime;

        // Distance traveled
        distanceValueLabel.text = maxDistance.ToString("0");

        // Wall distance
        wallValueLabel.text = wallDistance.ToString("0");

        // Wall distance color
        if (wallDistance > 40f)
            wallValueLabel.style.color = Color.green;
        else if (wallDistance > 20f)
            wallValueLabel.style.color = Color.yellow;
        else
            wallValueLabel.style.color = Color.red;

        // Time
        timeValueLabel.text = time.ToString("0.00");
    }

    public void StartStopTimer()
    {
        startTimer = true;
    }
}