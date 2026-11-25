
using UnityEngine;

public class FishMovement : MonoBehaviour
{
    public Vector3 aquariumCenter = new Vector3(2.823434f, 11.50663f, -7.777239f);
    public Vector3 swimAreaSize = new Vector3(4.5f, 6f, 4.5f);

    public float swimSpeed = 0.5f;
    public float turnSpeed = 2f;
    public float targetDistance = 0.3f;

    private Vector3 targetPosition;

    void Start()
    {
        ChooseNewTarget();
    }

    void Update()
    {
        Vector3 direction = targetPosition - transform.position;

        if (direction.magnitude < targetDistance)
        {
            ChooseNewTarget();
            return;
        }

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            turnSpeed * Time.deltaTime
        );

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            swimSpeed * Time.deltaTime
        );
    }

    void ChooseNewTarget()
    {
        Vector3 halfSize = swimAreaSize / 2f;

        targetPosition = aquariumCenter + new Vector3(
            Random.Range(-halfSize.x, halfSize.x),
            Random.Range(-halfSize.y, halfSize.y),
            Random.Range(-halfSize.z, halfSize.z)
        );
    }
}
