using UnityEngine;
using System;

public class InputReader : MonoBehaviour
{
    public static event Action<Vector2> OnSwipe;
    private Vector2 fingerStartPos;
    private bool pressing = false;
    private float minSwipeDistance = 20f;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            fingerStartPos = Input.mousePosition;
            pressing = true;
        }

        if (Input.GetMouseButtonUp(0) && pressing)
        {
            pressing = false;
            Vector2 direction = (Vector2)Input.mousePosition - fingerStartPos;
            if (direction.magnitude > minSwipeDistance)
                OnSwipe?.Invoke(direction.normalized);
        }
    }
}