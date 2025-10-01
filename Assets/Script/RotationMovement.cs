using UnityEngine;


public class RotationMovement : MonoBehaviour
{
    [SerializeField] private float rotationSpd = 100f;
    [SerializeField] private Transform rotateAround;
    private bool clockwise = true;

    void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.Space))
        {
            clockwise = !clockwise;
        }

        
        float direction = clockwise ? 1f : -1f;
        this.transform.RotateAround(rotateAround.position, Vector3.forward,  direction * rotationSpd * Time.deltaTime);
    }
}