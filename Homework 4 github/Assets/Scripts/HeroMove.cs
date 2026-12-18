using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeroMove : MonoBehaviour
{
    // Player speed
    public float speed = 5.0f;

    // Variables for future paths created
    List<Vector3> path = new List<Vector3>();
    int pathOrder = 0;

    // Determines the new path
    public void CreatePath(List<Vector3> newPath)
    {
        path.Clear();
        pathOrder = 0;
        if (newPath == null || newPath.Count == 0)
        {
            Debug.Log("The desired area is inaccessible...");
            return;
        }
        path = new List<Vector3>(newPath);
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Once the mouse is clicked, the location is determined
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                Vector3 markPoint = hit.point;
            }
        }

        // The hero moves
        if (pathOrder < path.Count)
        {
            transform.position = Vector3.MoveTowards(transform.position, path[pathOrder], speed * Time.deltaTime);
            
            if (transform.position == path[pathOrder])
            {
                    pathOrder++;
            }
        }
    }
}
