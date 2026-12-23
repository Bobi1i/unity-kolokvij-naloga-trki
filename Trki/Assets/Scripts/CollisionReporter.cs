using UnityEngine;

public class CollisionReporter : MonoBehaviour
{
    [SerializeField] Color hitColor = Color.yellow;

    Renderer rend;
    Color originalColor;
    float stayTime;

    void Awake()
    {
        rend = GetComponent<Renderer>();
        originalColor = rend.material.color;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Plane") return;

        ContactPoint contact = collision.GetContact(0);
        string msg = $"[ENTER] {name} -> {collision.gameObject.name} | " +
                     $"hitrost: {collision.relativeVelocity.magnitude:F2} m/s | " +
                     $"impulz: {collision.impulse.magnitude:F2} Ns | " +
                     $"tocka: {contact.point}";
        Debug.Log(msg);
        EventLog.Add(msg);

        rend.material.color = hitColor;
        stayTime = 0f;
    }

    void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.name == "Plane") return;
        stayTime += Time.fixedDeltaTime;
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.name == "Plane") return;

        string msg = $"[EXIT]  {name} -> {collision.gameObject.name} | stik je trajal {stayTime:F2} s";
        Debug.Log(msg);
        EventLog.Add(msg);

        rend.material.color = originalColor;
    }

    void OnTriggerEnter(Collider other)
    {
        string msg = $"[TRIGGER] {name} je vstopil v {other.name}";
        Debug.Log(msg);
        EventLog.Add(msg);
    }
}
