using UnityEngine;

public class FollowPath : MonoBehaviour
{
    public Transform[] waypoints;
    public float speed = 5f;

    public int startWaypointIndex = 0;  // Posicion inicial
    private int direction = 1; // 1 = adelante, -1 = atrás

    private int currentWaypointIndex = 0;

    void Start()
    {
        if (waypoints.Length == 0) return;

        // Colocar personaje en el punto inicial
        transform.position = waypoints[startWaypointIndex].position;

        currentWaypointIndex = startWaypointIndex;

        // Elegir siguiente punto según dirección
        currentWaypointIndex += direction;

        // Evitar salir del rango al inicio
        currentWaypointIndex = Mathf.Clamp(currentWaypointIndex, 0, waypoints.Length - 1);
    }

    void Update()
    {
        if (waypoints.Length == 0) return;

        Transform target = waypoints[currentWaypointIndex];

        // Movimiento
        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        // Rotación
        Vector3 directionVector = (target.position - transform.position).normalized;
        if (directionVector != Vector3.zero)
        {
            transform.forward = directionVector;
        }

        // Llegada al punto
        if (Vector3.Distance(transform.position, target.position) < 0.2f)
        {
            currentWaypointIndex += direction;

            // Si llega al final o inicio → cambiar dirección
            if (currentWaypointIndex >= waypoints.Length)
            {
                direction = -1;
                currentWaypointIndex = waypoints.Length - 2;
            }
            else if (currentWaypointIndex < 0)
            {
                direction = 1;
                currentWaypointIndex = 1;
            }
        }
    }

}
