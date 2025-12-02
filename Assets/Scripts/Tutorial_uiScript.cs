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
            case 1:{
                    text.text = "Move with WASD";

                    break;
                }
                
            case 2:{
                    text.text = "Use SPACE to dash";
                    break;
                }

           case 3:{
                    text.text = "Use Left Mouse Click to change colors";
                    break;
                } 
            
            case 4:{
                    text.text = "Platforms can be stood on even without the right color";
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
                        fogEffector.StartDepletion();
                        Debug.Log("Changed to 3 deplete");
                    }
                    break;
                }
            case 6:
                {
                    //Tutorial for showing off collectables increase view distance
                    text.text = "Collect orbs to refill your Health and see far again";
                    break;
                }
            case 7:
                {
                    text.text = "Enemies ahead. Avoid them or be thrown!";
                    break;
                }
            case 8:
                {
                    text.text = "Its coming. Reach the end";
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
