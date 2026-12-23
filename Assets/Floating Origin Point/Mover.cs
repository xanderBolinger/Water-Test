using UnityEngine;

public class Mover : MonoBehaviour
{
    [SerializeField] float speedMs = 100f;

    [SerializeField] float destinationDistance = 5688;
    [SerializeField] float manualMovementSpeed = 5f;

    float distanceTraveled;

    [SerializeField] bool pause;

    [SerializeField] bool flipDirection;

    Transform _transform;

    private void Awake()
    {
        _transform = transform;
    }

    private void FixedUpdate()
    {

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D)) {
            pause = true;

            Vector3 movementDirection = Vector3.zero;
            Vector3 newManualMovePos;
            var movement = manualMovementSpeed * Time.fixedDeltaTime;
            if (Input.GetKey(KeyCode.W)) {
                movementDirection = _transform.forward;
            }
            if (Input.GetKey(KeyCode.S))
            {
                movementDirection = -_transform.forward;
            }
            if (Input.GetKey(KeyCode.D))
            {
                movementDirection = _transform.right;
            }
            if (Input.GetKey(KeyCode.A))
            {
                movementDirection = -_transform.right;
            }

            newManualMovePos = movementDirection * movement + _transform.position;
            _transform.position = newManualMovePos;

            return;
        }

        if (flipDirection) {
            flipDirection = false;
            distanceTraveled = 0f;
            _transform.forward = _transform.forward * -1;
            return;
        }

        if (distanceTraveled >= destinationDistance || pause)
            return;

        var pos = _transform.position;
        var forward = _transform.forward;
        var distanceMovedThisFrame = speedMs * Time.fixedDeltaTime;
        Debug.Log("Distane Remaining:"+(destinationDistance-distanceTraveled)+", EtA: "+SecondsToDestination());
        var newPos = forward * distanceMovedThisFrame + pos;
        distanceTraveled += distanceMovedThisFrame;
        _transform.position = newPos;
    }

    private int SecondsToDestination() {
        var distanceRemaining = destinationDistance - distanceTraveled;
        return Mathf.RoundToInt(distanceRemaining / speedMs);
    }

}