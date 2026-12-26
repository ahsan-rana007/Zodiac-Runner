using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseDrag1 : MonoBehaviour
{
    void OnMouseDrag()
    {
        float distance_to_screen = Camera.main.WorldToScreenPoint(gameObject.transform.position).x;
        transform.position = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, Input.mousePosition.z));

        transform.position = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, 0, 0));
    }
}

