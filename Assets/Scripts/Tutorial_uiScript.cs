using System;
using System.Xml.Serialization;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Tutorial_uiScript : MonoBehaviour{

    public TextMeshProUGUI text;
    public int zoneInt;
    [SerializeField]
    private FogEffector fogEffector;
    [SerializeField]
    private CollectibleManager collectibleManager;
    [SerializeField]
    private GameObject scoreUI;

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag != "Player")
        {
            return;
        }
        changeText(zoneInt);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag != "Player")
        {
            return;
        }
        changeText(-1);
    }

    public void changeText(int value)
    {
        switch (value)
        {
            case 0:
                {
                    text.text = "HOLD and RELEASE SHIFT OR SPACE to dash.";
                    break;
                }

            case 1:{
                    text.text = "Move with WASD";

                    break;
                }
                
            case 2:{
                    text.text = "Do quick dashes by simply pressing SHIFT or SPACE";
                    break;
                }

           case 3:{
                    text.text = "Use Left Mouse Click to reveal hidden platforms";
                    break;
                } 
            
            case 4:{
                    text.text = "Platforms are always standable, even without the right color";
                    break;
                }
            case 5:
                {
                    //Starts showing off the healthbar and how it workds
                    text.text = "The Health Bar constantly decreases affecting how far you can see";
                    //Reset Player Health to full health so they don;t get stuck
                    
                    if (fogEffector.TryGetComponent(out FogEffector _))
                    {
                        fogEffector.depleteRate = 3;
                        collectibleManager.health = 75;
                        
                        fogEffector.StartDepletion();
                        Debug.Log("Changed to 3 deplete");
                    }
                    break;
                }
            case 6:
                {
                    //Tutorial for showing off collectables increase view distance
                    text.text = "Collect Health Boxes to refill your Health and see far again";
                    break;
                }
            case 7:
                {
                    text.text = "Enemies ahead. Avoid them or be thrown off!";
                    break;
                }
            case 8:
                {
                    text.text = "Its coming behind you. Reach the end";
                    if (fogEffector.TryGetComponent(out FogEffector _))
                    {
                        fogEffector.depleteRate = 3;
                        collectibleManager.health = 100;
                        
                        fogEffector.StartDepletion();
                        Debug.Log("Changed to 3 deplete");
                    }
                    if (scoreUI != null)
                    {
                        scoreUI.SetActive(true);
                        scoreUI.GetComponent<ScoreUI>().time = 0;
                        scoreUI.GetComponent<ScoreUI>().maxDistance = 0;
                        scoreUI.GetComponent<ScoreUI>().distanceTraveled = 0;
                        scoreUI.GetComponent<ScoreUI>().StartStopTimer();

                    }
                    break;
                }
            case 9:
                {
                    text.text = "Use dashes and color switch to reach the end";
                    break;
                }
            case 10:
                {
                    text.text = "Collect Dash Capsules to gain another dash";
                    break;
                }
            case 11:
                {
                    text.text = "Use both Collectables to reach the end safely";
                    break;
                }
            case 12:
                {
                    text.text = "Be careful. Enemies will blow you back";
                    break;
                }
            case -1:
                {
                    text.text = "";
                    break;
                }
            default:{
                    throw new InvalidCastException("How did we even get here???? -tutUIScript");
                }
        }
    }

}
