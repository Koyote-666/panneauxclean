using UnityEngine;

public class PlaceOnGround : MonoBehaviour
{
    [ContextMenu("Poser au sol")]
    void PlaceOnFloor()
    {
        RaycastHit hit;
        // Lance un rayon vers le bas depuis le centre de l'objet
        if (Physics.Raycast(transform.position + Vector3.up * 10f, Vector3.down, out hit, 100f))
        {
            // Place l'objet à la position du sol
            transform.position = hit.point;
        }
    }
}