using System.Collections;
using UnityEngine;

// Lecture 06's roll-a-ball controller, plus a speed boost a PowerUp can ask for.
public class PlayerController : MonoBehaviour
{
    [SerializeField] float moveForce = 10f;
    Rigidbody rb;
    Vector3 input;
    float speedMultiplier = 1f;
    Coroutine boost;

    void Awake() => rb = GetComponent<Rigidbody>();

    void Update()
    {
        if (PauseMenu.IsPaused) return;   // Update still runs at timeScale 0
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        input = Vector3.ClampMagnitude(new Vector3(h, 0f, v), 1f);
    }

    void FixedUpdate()
    {
        rb.AddForce(input * moveForce * speedMultiplier);
    }

    // A second pickup restarts the clock: stop the running boost before starting a new one.
    public void BoostSpeed(float multiplier, float seconds)
    {
        if (boost != null) StopCoroutine(boost);
        boost = StartCoroutine(Boost(multiplier, seconds));
    }

    IEnumerator Boost(float multiplier, float seconds)
    {
        speedMultiplier = multiplier;
        yield return new WaitForSeconds(seconds);
        speedMultiplier = 1f;
        boost = null;
    }
}