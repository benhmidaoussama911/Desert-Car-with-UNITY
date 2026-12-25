using UnityEngine;

public class EngineSound : MonoBehaviour
{
    public AudioClip idleSound;      // car standing
    public AudioClip drivingSound;   // car moving
    public float volume = 0.5f;
    public float fullSpeedKmh = 20f;

    AudioSource idle, driving;
    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        idle = CreateSource(idleSound);
        driving = CreateSource(drivingSound);
    }

    AudioSource CreateSource(AudioClip clip)
    {
        AudioSource s = gameObject.AddComponent<AudioSource>();
        s.clip = clip;
        s.loop = true;
        s.volume = 0f;
        s.Play();
        return s;
    }

    void Update()
    {
        // No engine after you win or lose
        if (rb.isKinematic)
        {
            idle.volume = 0f;
            driving.volume = 0f;
            return;
        }

        float speed = rb.linearVelocity.magnitude * 3.6f;
        float moving = Mathf.Clamp01(speed / fullSpeedKmh);

        idle.volume = (1f - moving) * volume;
        driving.volume = moving * volume;
        driving.pitch = 0.9f + speed / 150f;
    }
}