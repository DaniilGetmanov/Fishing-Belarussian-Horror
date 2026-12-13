using System.Collections;
using System.Collections.Generic;
using Game.Scripts.Gameplay.Views;
using UnityEngine;
using Zenject;

//67
public class CharacterMover : ITickable
{
    private IInputService _input;
    private CharacterView _characterView;
    
    private float _maxspeed;
    private float _jumpspeed;
    private float _sensitivity;
    private float _maxVerticalAngle;
    
    private Vector3 _velocity;
    private float _gravity = 9.81f;
    private float _currentVerticalAngle;

    public CharacterMover(IInputService input, CharacterView characterView)
    {
        _input = input;
        _characterView = characterView;
        
        _maxspeed = _characterView.MaxSpeed;
        _jumpspeed =_characterView.JumpSpeed;
        _sensitivity = _characterView.Sensitivity;
        _maxVerticalAngle = _characterView.MaxVerticalAngle;
        
        _input.JumpPressed += Jump;
        //_input.LookPerformed += Rotate;
    }

    public void Jump()
    {
        if (_characterView.CharacterController.isGrounded == false)
            return;
        
        _velocity.y = _jumpspeed;
    }

    private void Move()
    {
        _velocity = _characterView.transform.TransformDirection(_velocity);
        _characterView.CharacterController.Move(_velocity * Time.deltaTime);
    }

    /*private void Rotate(Vector2 mouseInput)
    {
        float rotationY = mouseInput.x*_sensitivity * Time.deltaTime;
        _characterView.transform.rotation *= Quaternion.Euler(0,rotationY, 0 );
        
        float rotationX = mouseInput.y*_sensitivity * Time.deltaTime;
        _currentVerticalAngle -= rotationX;
        
        _currentVerticalAngle = Mathf.Clamp(_currentVerticalAngle, -_maxVerticalAngle, _maxVerticalAngle);
        _characterView.Head.localEulerAngles = new Vector3(_currentVerticalAngle, 0, 0);
    }*/

    private void ChangeVelocity()
    {
        if (_characterView.CharacterController.isGrounded ==false)
           _velocity.y -= _gravity * Time.deltaTime;

        Vector2 direction = _input.Direction;
        
        
        _velocity.x = direction.x * _maxspeed;
        _velocity.z = _maxspeed;
    }

    public void Tick()
    {
        ChangeVelocity();
        Move();
    }
}
