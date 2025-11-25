using System;
using UnityEngine;

public class LightManager: MonoBehaviour {
  public static LightManager Instance { get; private set; }

  public LightType LightType { get; private set; }

  public event Action LightTypeSet;

  [SerializeField]
  private Light _playerLight;
  private Boolean canSwitch;
  private float timetoSwitch;
  private float switchDelay;
  private bool canMove;

public void ToggleLight()
    {
      canMove = PlayerController.Instance.canMove;
      if (canSwitch && canMove){
        SetLightType(LightType == LightType.Red ? LightType.Blue : LightType.Red);
        DeathAnalytics.Instance?.RecordColorSwitch();
        canSwitch = false;
        timetoSwitch = 0;
      }
    }

  private void SetLightType(LightType lightType) {
    switch (lightType) {
      case LightType.Red: {
          _playerLight.color = Color.red;

          break;
        }

      case LightType.Blue: {
          _playerLight.color = Color.blue;

          break;
        }

      default: {
          throw new InvalidOperationException("Invalid light type");
        }
    }

    LightType = lightType;

    LightTypeSet?.Invoke();
  }

  private void Awake() {
    Instance = this;

    SetLightType(LightType);
    canSwitch = true;
    switchDelay = 1;
  }

    private void Update()
    {
      CheckCanSwitch();   

    }

    private void CheckCanSwitch()
    {
        if (canSwitch)
        {
            return;
        }

        if (timetoSwitch < switchDelay)
        {
            timetoSwitch += Time.deltaTime;
        }
        else
        {
            canSwitch = true;
        }
    }
}
