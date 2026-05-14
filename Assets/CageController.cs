using System.Collections;
using UnityEngine;

// Level 3 cage door controller — bars slide upward to open
public class CageController : MonoBehaviour
{
    [Header("Cage Door")]
    public GameObject cageDoor;
    public float slideUpAmount = 3f;
    public float openSpeed = 1.5f;

    [Header("Audio")]
    public AudioClip cageOpenSound;
    public AudioClip cageCreakSound;
    [Range(0f, 1f)] public float cageVolume = 1f;
    public float creakDelay = 0.3f;

    [Header("Trigger")]
    public bool openOnTrigger = false;
    public bool openOnStart = false;

    private AudioSource audioSource;
    private bool isOpen = false;
    private bool isMoving = false;
    private Vector3 closedPosition;
    private Vector3 openPosition;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.volume = cageVolume;

        if (cageDoor == null)
            cageDoor = gameObject;

        closedPosition = cageDoor.transform.position;
        openPosition = closedPosition + Vector3.up * slideUpAmount;

        if (openOnStart)
            OpenCage();
    }

    void OnTriggerEnter(Collider other)
    {
        if (openOnTrigger && other.CompareTag("Player"))
            OpenCage();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (openOnTrigger && other.CompareTag("Player"))
            OpenCage();
    }

    public void OpenCage()
    {
        if (isOpen || isMoving) return;
        isOpen = true;
        StartCoroutine(OpenCageRoutine());
    }

    public void CloseCage()
    {
        if (!isOpen || isMoving) return;
        isOpen = false;
        StartCoroutine(CloseCageRoutine());
    }

    private IEnumerator OpenCageRoutine()
    {
        isMoving = true;

        // Play creak first, then main open sound
        if (cageCreakSound != null)
            audioSource.PlayOneShot(cageCreakSound, cageVolume);

        yield return new WaitForSeconds(creakDelay);

        if (cageOpenSound != null)
            audioSource.PlayOneShot(cageOpenSound, cageVolume);

        // Slide the cage door upward
        while (Vector3.Distance(cageDoor.transform.position, openPosition) > 0.01f)
        {
            cageDoor.transform.position = Vector3.Lerp(
                cageDoor.transform.position, openPosition, Time.deltaTime * openSpeed);
            yield return null;
        }
        cageDoor.transform.position = openPosition;
        isMoving = false;
    }

    private IEnumerator CloseCageRoutine()
    {
        isMoving = true;

        if (cageCreakSound != null)
            audioSource.PlayOneShot(cageCreakSound, cageVolume);

        while (Vector3.Distance(cageDoor.transform.position, closedPosition) > 0.01f)
        {
            cageDoor.transform.position = Vector3.Lerp(
                cageDoor.transform.position, closedPosition, Time.deltaTime * openSpeed);
            yield return null;
        }
        cageDoor.transform.position = closedPosition;
        isMoving = false;
    }

    // Call this from a puzzle, button, or event
    public void TriggerOpen() => OpenCage();
    public void TriggerClose() => CloseCage();

    void OnDrawGizmosSelected()
    {
        if (cageDoor == null) return;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(cageDoor.transform.position,
            cageDoor.transform.position + Vector3.up * slideUpAmount);
    }
}
