using System.Collections;
using UnityEngine;

public class DoorController : MonoBehaviour
{
    [Header("Door Settings")]
    public float openAngle = 90f;
    public float openSpeed = 2f;
    public bool slideOpen = false;
    public Vector3 slideOffset = new Vector3(2f, 0f, 0f);

    [Header("Audio")]
    public AudioClip doorOpenSound;
    public AudioClip doorCloseSound;
    [Range(0f, 1f)] public float doorVolume = 1f;

    [Header("Interaction")]
    public float interactRange = 2.5f;
    public KeyCode interactKey = KeyCode.E;
    public string playerTag = "Player";

    private AudioSource audioSource;
    private bool isOpen = false;
    private bool isMoving = false;
    private Quaternion closedRotation;
    private Quaternion openRotation;
    private Vector3 closedPosition;
    private Vector3 openPosition;
    private Transform player;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.volume = doorVolume;

        closedRotation = transform.rotation;
        openRotation = transform.rotation * Quaternion.Euler(0f, openAngle, 0f);

        closedPosition = transform.position;
        openPosition = transform.position + slideOffset;

        GameObject playerObj = GameObject.FindGameObjectWithTag(playerTag);
        if (playerObj != null)
            player = playerObj.transform;
    }

    void Update()
    {
        if (isMoving || player == null) return;

        float dist = Vector3.Distance(player.position, transform.position);
        if (dist <= interactRange && Input.GetKeyDown(interactKey))
            ToggleDoor();
    }

    public void ToggleDoor()
    {
        if (isMoving) return;
        isOpen = !isOpen;
        PlayDoorSound(isOpen);
        if (slideOpen)
            StartCoroutine(SlideDoor(isOpen ? openPosition : closedPosition));
        else
            StartCoroutine(RotateDoor(isOpen ? openRotation : closedRotation));
    }

    public void OpenDoor()
    {
        if (isOpen || isMoving) return;
        isOpen = true;
        PlayDoorSound(true);
        if (slideOpen)
            StartCoroutine(SlideDoor(openPosition));
        else
            StartCoroutine(RotateDoor(openRotation));
    }

    public void CloseDoor()
    {
        if (!isOpen || isMoving) return;
        isOpen = false;
        PlayDoorSound(false);
        if (slideOpen)
            StartCoroutine(SlideDoor(closedPosition));
        else
            StartCoroutine(RotateDoor(closedRotation));
    }

    private void PlayDoorSound(bool opening)
    {
        AudioClip clip = opening ? doorOpenSound : doorCloseSound;
        if (clip != null)
            audioSource.PlayOneShot(clip, doorVolume);
    }

    private IEnumerator RotateDoor(Quaternion target)
    {
        isMoving = true;
        while (Quaternion.Angle(transform.rotation, target) > 0.1f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, target, Time.deltaTime * openSpeed);
            yield return null;
        }
        transform.rotation = target;
        isMoving = false;
    }

    private IEnumerator SlideDoor(Vector3 target)
    {
        isMoving = true;
        while (Vector3.Distance(transform.position, target) > 0.01f)
        {
            transform.position = Vector3.Lerp(transform.position, target, Time.deltaTime * openSpeed);
            yield return null;
        }
        transform.position = target;
        isMoving = false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactRange);
    }
}
