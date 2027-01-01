using System.ComponentModel.Design;
using UnityEngine;

public class Laser : MonoBehaviour
{
    public BoxCollider2D collider;
    public SpriteRenderer beam;
    public bool isActive = false;
    public float timeToFull = 1f;

    private Vector2 intialScale;
    private bool isIncreasing = false;

    // note for developer
    // when creating a laser, resize it properly 
    // does not matter if you want it active or inactive

    void Start()
    {
        intialScale = beam.transform.localScale;
        if (!isActive)
        {
            beam.transform.localScale = Vector2.zero;
            isActive = false;
        }
    }

    void Update()
    {
        if (isIncreasing)
        {
            float newY = beam.transform.localScale.y + .4f * Time.deltaTime;
            beam.transform.localScale = new Vector2(
                intialScale.x,
                newY
            );

            if(beam.transform.localScale.y >= intialScale.y)
            {
                isIncreasing = false;
                isActive = true;
            }
        }
    }

    void ActivateLaser(bool activate)
    {
        if(activate && !isActive)
        {
            isIncreasing = true;
        }
    }
}
