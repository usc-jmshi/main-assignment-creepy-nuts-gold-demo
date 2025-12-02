using Random = UnityEngine.Random;
using System;
using System.Collections.Generic;
using UnityEngine;

public class PlatformManager: MonoBehaviour {
  public static PlatformManager Instance { get; private set; }

  private const int Lead = 20;
  private const int NumLanes = 5;
  private const float LaneGap = 0f;

  [SerializeField]
  private Platform _platformPrefab;

  private readonly List<Platform> _platforms = new();
  private readonly List<Platform> _altPlatforms = new();

  public void CreatePlatforms(int currIndex) {
    for (int i = _platforms.Count - currIndex - 1; i < Lead; i++) {
      CreatePlatform();
    }
  }

  private void CreatePlatform() {
    Platform platform = Instantiate(_platformPrefab);
    platform.SetLightType((LightType) Random.Range(0, Enum.GetValues(typeof(LightType)).Length));
    platform.Index = _platforms.Count;
    platform.transform.SetParent(transform);
    platform.transform.localPosition = new(GetNextXPos(platform), GetNextYPos(), GetNextZPos(platform));
    platform.name = $"Platform{platform.Index}";
    _platforms.Add(platform);

        //Temporary code for collectible management
        if (Random.value <= CollectibleManager.Instance.spawnChance)
        {
            if(Random.value <= 0.8f)
            {
                if(Random.value <= 0.6f)
                {
                    CollectibleManager.Instance.CreateCollectible(0, platform.transform.position + Vector3.up * 0.5f);
                }
                else
                {
                    CollectibleManager.Instance.CreateCollectible(2, platform.transform.position + Vector3.up * 0.5f);
                } 
            }
            else
            {
                CollectibleManager.Instance.CreateCollectible(1, platform.transform.position + Vector3.up * 0.5f);
            }    
        }

    Platform altPlatform = Instantiate(_platformPrefab);
    altPlatform.SetLightType((LightType)Random.Range(0, Enum.GetValues(typeof(LightType)).Length));
    altPlatform.Index = _altPlatforms.Count;
    altPlatform.transform.SetParent(transform);
    altPlatform.transform.localPosition = new(
      -platform.transform.localPosition.x,
      platform.transform.localPosition.y,
      platform.transform.localPosition.z + 4 * (Random.value - 0.5f) * platform.transform.lossyScale.z
    );
    altPlatform.name = $"AltPlatform{altPlatform.Index}";
    _altPlatforms.Add(altPlatform);
  }

  private float GetNextXPos(Platform platform) {
    int laneIndex;
    if (_platforms.Count == 0)
    {
      laneIndex = NumLanes / 2;
    }
    else
    {
      laneIndex = Random.Range(
        Mathf.Max(_platforms[_platforms.Count - 1].Lane - 2, 0),
        Mathf.Min(_platforms[_platforms.Count - 1].Lane + 3, NumLanes)
      );
    }
    platform.Lane = laneIndex;
    return (laneIndex - (NumLanes / 2 - (NumLanes % 2 == 0 ? 0.5f : 0))) * (platform.transform.lossyScale.x + LaneGap);
  }

  private float GetNextYPos() {
    return 0f;
  }

  private float GetNextZPos(Platform platform) {
    if (_platforms.Count == 0) {
      return 0f;
    }

    return _platforms[_platforms.Count - 1].transform.localPosition.z + 0.5f * (_platforms[_platforms.Count - 1].transform.lossyScale.z + platform.transform.lossyScale.z)
      + Random.value * platform.transform.lossyScale.z;
  }

  public void Reset()
  {
    foreach (Platform platform in _platforms)
    {
      Destroy(platform.gameObject);
    }
    foreach(Platform altPlatform in _altPlatforms)
    {
      Destroy(altPlatform.gameObject);
    }

    _platforms.Clear();
    _altPlatforms.Clear();
    CreatePlatforms(-1);
  }

  private void Start() {
    CreatePlatforms(-1);
  }

  private void Awake() {
    Instance = this;
  }
}
