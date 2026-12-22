using UnityEngine;

public class BomberTrigger : MonoBehaviour
{
    public GameObject bomber;
    void OnTriggerEnter2D(Collider2D collider)
    {
        bomber.SetActive(true);
    }
}
