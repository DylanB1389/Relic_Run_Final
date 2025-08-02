using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpHeight = 1.5f;
    public float gravity = -9.81f;

    [Header("Mouse Look")]
    public Transform playerCamera;
    public float mouseSensitivity = 300f;

    [Header("Collectibles")]
    public TextMeshProUGUI countText;
    public GameObject winTextObject;

    [Header("Speed Boost")]
    public float boostedSpeed = 15f;
    public float boostDuration = 6f;

    private float originalSpeed;
    private bool isBoosted = false;

    private CharacterController controller;
    private Vector3 velocity;
    private int count = 0;
    private float xRotation = 0f;
    private float movementX;
    private float movementY;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        count = 0;
        SetCountText();
        if (winTextObject != null) winTextObject.SetActive(false);

        originalSpeed = moveSpeed;
    }

    void Update()
    {
        // --- Mouse Look ---
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);

        // --- Movement ---
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        controller.Move(move * moveSpeed * Time.deltaTime);

        // --- Gravity ---
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            count++;
            SetCountText();
            AudioManager.Instance.PlaySound("PickUp");
        }

        if (other.gameObject.CompareTag("SpeedBoost"))
        {
            other.gameObject.SetActive(false);
            StartCoroutine(SpeedBoostCoroutine());
        }
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("Enemy"))
        {
            StartCoroutine(HandlePlayerDeath());
        }
    }

    IEnumerator HandlePlayerDeath()
    {
        if (winTextObject != null)
        {
            winTextObject.SetActive(true);
            winTextObject.GetComponent<TextMeshProUGUI>().text = "You Lose!";
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
    }

    void SetCountText()
    {
        if (countText != null)
            countText.text = "Count: " + count.ToString();

        if (count >= 15)
        {
            if (winTextObject != null)
                winTextObject.SetActive(true);
            
            // Removed the line: SceneManager.LoadScene(0);

            // 🛡️ Find and disable ALL regular enemies — NOT the dragon
            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
            foreach (GameObject enemy in enemies)
            {
                enemy.SetActive(false);
                Debug.Log("Regular enemy disabled.");
            }

            // 🐉 OPTIONAL: Activate dragon if hidden
            GameObject boss = GameObject.FindGameObjectWithTag("FinalBoss");
            if (boss != null && !boss.activeSelf)
            {
                boss.SetActive(true);
                Debug.Log("Final boss activated!");
            }
        }
    }

    IEnumerator SpeedBoostCoroutine()
    {
        Debug.Log("🔥 Speed Boost Activated!");
        AudioManager.Instance.PlaySound("Speed Boost");
        moveSpeed = boostedSpeed;
        isBoosted = true;
        yield return new WaitForSeconds(boostDuration);
        moveSpeed = originalSpeed;
        isBoosted = false;
        Debug.Log("💤 Speed Boost Ended."); 
    }

    // 👇 This is called by JumpPad when player touches it
    public void LaunchUpward(float jumpPower)
    {
        velocity.y = jumpPower;
        Debug.Log("🚀 Player launched upward by Jump Pad!");
    }
}
