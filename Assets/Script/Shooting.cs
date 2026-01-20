using UnityEngine;

public class Shooting : MonoBehaviour
{
    public Camera cam;
    public float maxDistance = 100f;
    public ScoreManager scoreManager;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, maxDistance))
        {
            if (hit.collider.CompareTag("Target"))
            {
                // distance ng target sa player/camera
                float distance = Vector3.Distance(
                    cam.transform.position,
                    hit.transform.position
                );

                // dagdag score
                scoreManager.AddScore(distance);

                // tanggalin ang target
                Destroy(hit.collider.gameObject);
            }
        }
    }
}
