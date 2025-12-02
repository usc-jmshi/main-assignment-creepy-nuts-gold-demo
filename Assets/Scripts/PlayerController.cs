using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController: MonoBehaviour {
  public static PlayerController Instance { get; private set; }

    public int DashesLeft => _dashesLeft;
    public float DashRefillPercentage => Mathf.Clamp(_dashRefillTimer / DashRefillDuration, 0, 1);

//private const float MoveSpeed = 5f;
private const float LookSpeed = 0.02f;
    [SerializeField] public float startMoveSpeed = 5f;
    [SerializeField] public float maxMoveSpeed = 10f;
    [SerializeField] public float moveAccelerateRate = 0.5f;
    [SerializeField] public float _currentMoveSpeed;
  [SerializeField] public AudioSource _dashSFX;
  //private const float JumpSpeed = 5f;
  private const float VLookLimit = 60f;
  private const float DashDuration = 0.1f;
  private const float DashDistance = 4f;
    public const int MaxDashes = 3;
    private const float DashRefillDuration = 2f;

  [SerializeField]
  private Transform _pitchTransform;

  private Rigidbody _rb;
  private Quaternion _currPitchRot;
  private Quaternion _currYawRot;
  private Vector3 _currPitchEulerAngles;
  private Vector3 _currYawEulerAngles;
  private Coroutine _dashCoroutine;
    //private bool _grounded;
    private int _dashesLeft = MaxDashes;
    private Coroutine _dashRefillCoroutine;
    private float _dashRefillTimer = 0;
    private bool _canDash = true;
  private float _mouseSensitivity = 5f;
  public bool canMove = true;

  public GameObject dashIndicator;
  private GameObject dashInstance;

  public void SetSensitivity(float newVal)
  {
    _mouseSensitivity = newVal;
  }

  public void Move(Vector3 dir, float dT) {
    Matrix4x4 localToWorldDir = new(transform.right, Vector4.zero, transform.forward, Vector4.zero);
    Vector3 dR = localToWorldDir * dir.normalized * _currentMoveSpeed * dT;
    _rb.MovePosition(_rb.position + dR);
    
    // Track distance for analytics
    DeathAnalytics.Instance?.UpdateDistance(_rb.position.z);
  }

  public void Look(Vector2 dir) {
    //Lock camera when game is paused
    if(!canMove)
      return;

    Vector2 dLook = _mouseSensitivity * LookSpeed * dir;
    _currPitchEulerAngles.x -= dLook.y;
    _currYawEulerAngles.y += dLook.x;
    _currPitchEulerAngles.x = Mathf.Clamp(_currPitchEulerAngles.x, -VLookLimit, VLookLimit);
    _currYawEulerAngles.y %= 360f;
    _currPitchRot.eulerAngles = _currPitchEulerAngles;
    _currYawRot.eulerAngles = _currYawEulerAngles;
    _pitchTransform.localRotation = _currPitchRot;
    transform.localRotation = _currYawRot;
  }

  public void SlowDash()
    {
      if (!_canDash || _dashCoroutine != null || _dashesLeft == 0) {
        return;
      }
      dashInstance = Instantiate(dashIndicator, transform.position, Quaternion.identity);

      DashIndicatorBehavior dashInstanceScript = dashInstance.GetComponent<DashIndicatorBehavior>();
      dashInstanceScript.player = transform;
    }


  public void Dash() {
    if (!_canDash || _dashCoroutine != null || _dashesLeft == 0) {
      return;
    }

    if (dashInstance)
        {
            Destroy(dashInstance) ;
        }

    _dashesLeft--;
    DeathAnalytics.Instance?.RecordDash();

        _canDash = false;
    _dashCoroutine = StartCoroutine(DashCoroutine());
     
        if (_dashRefillCoroutine != null)
        {
            StopCoroutine(_dashRefillCoroutine);
        }
        _dashRefillCoroutine = StartCoroutine(DashRefillCoroutine());
    if (_dashSFX.isPlaying)
    {
      _dashSFX.Stop();
    }
    _dashSFX.Play();
    }

  private IEnumerator DashCoroutine() {
    _rb.linearVelocity = DashDistance / DashDuration * transform.forward;
    yield return new WaitForSeconds(DashDuration);
    _rb.linearVelocity = Vector3.zero;
    _dashCoroutine = null;
  }

  private IEnumerator DashRefillCoroutine()
    {
        while (_dashesLeft < MaxDashes)
        {
            
            while (_dashRefillTimer < DashRefillDuration)
            {
                yield return null;
                _dashRefillTimer += Time.deltaTime;
            }
            _dashRefillTimer = 0;
            GiveDash(1);
        }

        _dashRefillCoroutine = null;
    }

    public void GiveDash(int dashes)
    {
        _dashesLeft = Mathf.Min(MaxDashes, _dashesLeft + dashes);
    }

  //public void Jump() {
  //  if (_grounded) {
  //    _rb.AddForce(JumpSpeed * transform.up, ForceMode.VelocityChange);
  //    _grounded = false;
  //  }
  //}

  private void Awake() {
    Instance = this;

    _rb = GetComponent<Rigidbody>();
    _currPitchRot = _pitchTransform.localRotation;
    _currYawRot = transform.localRotation;
    _currPitchEulerAngles = _currPitchRot.eulerAngles;
    _currYawEulerAngles = _currYawRot.eulerAngles;
    _currentMoveSpeed = startMoveSpeed;
  }

    private void Update()
    {
        if (_currentMoveSpeed < maxMoveSpeed)
        {
            _currentMoveSpeed += moveAccelerateRate * Time.deltaTime;
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        if (!_canDash && _dashCoroutine == null)
        {
            _canDash = true;
        }
    }

    //// TODO: fix falling off without jumping case 
    //private void OnCollisionEnter(Collision collision) {
    //  if (!_grounded) {
    //    _grounded = Vector3.Dot(collision.GetContact(0).normal, transform.up) > 0;
    //  }
    //}
}
