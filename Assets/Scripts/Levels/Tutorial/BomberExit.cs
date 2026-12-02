using UnityEngine;

public class BomberExit : MonoBehaviour
{
    void OnTriggerExit2D(Collider2D collider)
    {
        if(collider.name == "Boundary")
        {
            Destroy(gameObject, 2f);
        }
    }
}
