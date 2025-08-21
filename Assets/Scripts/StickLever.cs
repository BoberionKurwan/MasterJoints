using UnityEngine;
using UnityEngine.Serialization;

public class StickLever : MonoBehaviour
{
    public KeyCode RaiseKey = KeyCode.Space;
    public KeyCode LowerKey = KeyCode.LeftControl;
    
    public float RaiseSpeed = 200f;
    public float LowerSpeed = 100f;
    public float MaxAngle = 60f;
    
    private SpringJoint _springJoint;
    private Rigidbody _stickRigidbody;
    private float _currentSpringValue;
    private bool _isRaised = false;

    void Start()
    {
        _springJoint = GetComponent<SpringJoint>();
        _stickRigidbody = GetComponent<Rigidbody>();
        _currentSpringValue = _springJoint.spring;
    }

    void Update()
    {
        HandleStickMovement();
        LimitMaxAngle();
    }

    void HandleStickMovement()
    {
        if (Input.GetKey(RaiseKey) && !_isRaised)
        {
            _springJoint.spring += RaiseSpeed * Time.deltaTime;
            
            float currentAngle = Vector3.Angle(Vector3.up, transform.up);
            if (currentAngle >= MaxAngle)
            {
                _isRaised = true;
                _springJoint.spring = _currentSpringValue * 2f;
            }
        }
        
        if (Input.GetKey(LowerKey))
        {
            _springJoint.spring = Mathf.Max(50f, _springJoint.spring - LowerSpeed * Time.deltaTime);
            _isRaised = false;
            
            float currentAngle = Vector3.Angle(Vector3.up, transform.up);
            if (currentAngle < 10f)
            {
                _springJoint.spring = _currentSpringValue;
            }
        }
    }

    void LimitMaxAngle()
    {
        float currentAngle = Vector3.Angle(Vector3.up, transform.up);
        
        if (currentAngle > MaxAngle && !_isRaised)
        {
            Vector3 rotationAxis = Vector3.Cross(transform.up, Vector3.up);
            _stickRigidbody.AddTorque(rotationAxis * -100f, ForceMode.Acceleration);
        }
    }

    public float GetCurrentAngle()
    {
        return Vector3.Angle(Vector3.up, transform.up);
    }

    public void SetStickPosition(float normalizedPosition)
    {
        float targetSpring = Mathf.Lerp(50f, 1500f, normalizedPosition);
        _springJoint.spring = targetSpring;
        _isRaised = normalizedPosition > 0.8f;
    }
}