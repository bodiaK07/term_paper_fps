using UnityEngine;

[RequireComponent(typeof(Collider), typeof(Rigidbody))]
public class JumpPad : MonoBehaviour
{
    [SerializeField] private float launchHeight = 16f;
    [SerializeField] private float cooldown = 0.5f;
    private float nextLaunchTime;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
        Rigidbody body = GetComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
    }

    private void Awake()
    {
        Rigidbody body = GetComponent<Rigidbody>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (Time.time < nextLaunchTime) return;

        PlayerMovement player = other.GetComponentInParent<PlayerMovement>();
        if (player == null) return;

        player.LaunchUp(launchHeight);
        nextLaunchTime = Time.time + cooldown;
    }
}
