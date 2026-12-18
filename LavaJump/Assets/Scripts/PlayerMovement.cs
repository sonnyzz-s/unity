using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 6f, jumpSpeed = 7f, gravity = -20f;
    private CharacterController controller;
    private Vector3 respawnPoint;
    private float verticalSpeed;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        respawnPoint = transform.position;
    }

    private void Update()
    {
        var move = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical")).normalized * speed;
        if (controller.isGrounded)
            verticalSpeed = Input.GetKeyDown(KeyCode.Space) ? jumpSpeed : -1f;
        verticalSpeed += gravity * Time.deltaTime;
        move.y = verticalSpeed;
        controller.Move(move * Time.deltaTime);
    }

    public void SetRespawnPoint(Vector3 point) => respawnPoint = point;

    public void Respawn()
    {
        controller.enabled = false;
        transform.position = respawnPoint;
        verticalSpeed = 0;
        controller.enabled = true;
    }
}
