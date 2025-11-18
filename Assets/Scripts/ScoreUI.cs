using System;
using UnityEngine;
using UnityEngine.UIElements;

public class ScoreUI : MonoBehaviour
{
    [Header("Score Sources")]
    public GameObject player;
    public GameObject startPlatform;

    [Header("Runtime Data")]
    public float distance;
    public float maxDistance = 0f;
    public float time;
    public bool startTimer;

    // UI Toolkit Elements
    private Label distanceValueLabel;
    private Label timeValueLabel;

    private void OnEnable()
    {
        // Get the UIDocument root
        var uiDoc = GetComponent<UIDocument>();
        var root = uiDoc.rootVisualElement;

        // Grab UI elements by name from UXML
        distanceValueLabel = root.Q<Label>("distance-value");
        timeValueLabel = root.Q<Label>("time-value");

        // Initialize UI
        if (distanceValueLabel != null)
            distanceValueLabel.text = "0";

        if (timeValueLabel != null)
            timeValueLabel.text = "0.00";
    }

    private void Update()
    {
        if (player == null || startPlatform == null)
            return;

        CalculateDistance();
        UpdateHUD();
    }

    private void CalculateDistance()
    {
        distance = player.transform.position.z - startPlatform.transform.position.z;
        distance -= 2f; // your small correction
    }

    private void UpdateHUD()
    {
        if (startTimer)
        {
            time += Time.deltaTime;
        }

        // Distance update
        if (distanceValueLabel != null)
        {
            if (distance <= 0)
            {
                distanceValueLabel.text = "0";
            }
            else
            {
                if (distance > maxDistance)
                {
                    maxDistance = distance;
                }

                distanceValueLabel.text = maxDistance.ToString("0");
            }
        }

        // Time update
        if (timeValueLabel != null)
        {
            timeValueLabel.text = time.ToString("0.00");
        }
    }

    public void StartStopTimer()
    {
        startTimer = true;
    }
}