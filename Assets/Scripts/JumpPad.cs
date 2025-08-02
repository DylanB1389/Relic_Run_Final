using UnityEngine;

public class JumpPad : MonoBehaviour
{
    public float jumpPower = 15f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController playerController = other.GetComponent<PlayerController>();

            if (playerController != null)
            {
                playerController.LaunchUpward(jumpPower);
                Debug.Log("Jump Pad activated!");
                AudioManager.Instance.PlaySound("Boing");
            }
        }
    }
}
