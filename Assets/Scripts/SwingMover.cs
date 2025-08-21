using System;
using UnityEngine;

public class SwingMover : MonoBehaviour
{
    [SerializeField] private HingeJoint _hinge;
    [SerializeField] private float _velocity = 500f;
    [SerializeField] private float _force = 500f;
    [SerializeField] private KeyCode _swingKey = KeyCode.A;

    private JointMotor _motor;
    
    private void Start()
    {
        _motor = _hinge.motor;
        _motor.targetVelocity = _velocity;
        _motor.force = _force;
        _hinge.motor = _motor;
    }

    private void Update()
    {
        _hinge.useMotor = Input.GetKey(_swingKey);
    }
}