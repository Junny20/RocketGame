using UnityEngine;
using UnityEngine.InputSystem;

public class Lander : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Rigidbody2D landerRigidbody2D;
    private void Awake()
    {
        landerRigidbody2D = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        float upForce = 700f;
        float downForce = 200f;
        float turnSpeed = 75;
        if (Keyboard.current.upArrowKey.isPressed)
        {

            landerRigidbody2D.AddForce(transform.up * upForce * Time.deltaTime);
        }

        if (Keyboard.current.downArrowKey.isPressed)
        {
            landerRigidbody2D.AddForce(-transform.up * downForce * Time.deltaTime);
        }

        if (Keyboard.current.leftArrowKey.isPressed)
        {
            landerRigidbody2D.AddTorque(+turnSpeed * Time.deltaTime);
        }

        if (Keyboard.current.rightArrowKey.isPressed)
        {
            landerRigidbody2D.AddTorque(-turnSpeed * Time.deltaTime);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision2D)
    {
        if (!collision2D.collider.TryGetComponent(out LandingPad landingPad))
        {
            Debug.Log("Landed on terrain!");
            return;
        }

        float softLandingVelocityMagnitude = 4f;
        float Speed = collision2D.relativeVelocity.magnitude;
        if (Speed > softLandingVelocityMagnitude)
        {
            Debug.Log($"Too hard: {Speed}");
            return;
        }

        float dotVector = Vector2.Dot(Vector2.up, transform.up);
        float minDotVector = 0.9f;

        if (dotVector < minDotVector)
        {
            Debug.Log($"Too hard of an angle: {dotVector}");
            return;
        }

        Debug.Log("Successful landing!");

        float MaxScore = 100f;
        float AngleMultiplier = 200f;
        float SpeedMultiplier = 7.5f;
        float NormalizedDotVector = dotVector - 1;

        float LandingScore = MaxScore - Mathf.Abs(NormalizedDotVector) * AngleMultiplier;
        Debug.Log(LandingScore);
        float SpeedScore = MaxScore - Speed * SpeedMultiplier;
        Debug.Log(SpeedScore);
        float Score = (LandingScore + SpeedScore) * landingPad.getScoreMultiplier();
        Debug.Log(Score);
    }
}
