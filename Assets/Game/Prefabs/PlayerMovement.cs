using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    
    [Header("Настройки движения")]
    public float moveSpeed = 6f;
    public float rotationSpeed = 15f;
    public float jumpHeight = 1.5f;
    public float gravity = -19.62f;

    private CharacterController _controller;
    private Vector3 _velocity;
    private bool _isGrounded;

    public PlayerMovement(CharacterController controller)
    {
        _controller = controller;
    }

    void Start()
    {
        _controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        _isGrounded = _controller.isGrounded;
        if (_isGrounded && _velocity.y < 0)
        {
            _velocity.y = -2f;
        }

       
        float moveX = Input.GetAxisRaw("Horizontal");
        Vector3 move = new Vector3(moveX, 0f, 0f);

        
        _controller.Move(move * (moveSpeed * Time.deltaTime));

        
        if (move != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        
        if (Input.GetButtonDown("Jump") && _isGrounded)
        {
            _velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        
        _velocity.y += gravity * Time.deltaTime;
        _controller.Move(_velocity * Time.deltaTime);

    }
}
