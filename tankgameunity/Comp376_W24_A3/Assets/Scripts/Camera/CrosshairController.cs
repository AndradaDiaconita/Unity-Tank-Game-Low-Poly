using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class CrosshairController : MonoBehaviour
{
    private EventSystem eventSystem; // Reference to the EventSystem
    public RectTransform crosshair; // Crosshair UI element
    private PointerEventData pointerEventData; // Pointer data for UI interaction
    private GraphicRaycaster graphicRaycaster; // GraphicRaycaster for UI raycasting

    void Start()
    {
        // Get references to the GraphicRaycaster and EventSystem components
        graphicRaycaster = FindObjectOfType<GraphicRaycaster>();
        eventSystem = FindObjectOfType<EventSystem>();

        if (graphicRaycaster == null)
        {
            Debug.LogError("GraphicRaycaster component is missing in the scene!");
        }
        if (eventSystem == null)
        {
            Debug.LogError("EventSystem component is missing in the scene!");
        }
    }

    void Update()
    {
        // Move the crosshair to follow the mouse position
        crosshair.position = Input.mousePosition;

        
        if (Input.GetMouseButtonDown(0))
        {
            if (!IsPointerOverUIElement())
            {
                TriggerShakeOrAction(); 
            }
        }
    }

    
    private void TriggerShakeOrAction()
    {
        
    }

    // Check if the mouse is over a UI element
    private bool IsPointerOverUIElement()
    {
        // Set up pointer data based on mouse position
        pointerEventData = new PointerEventData(eventSystem)
        {
            position = Input.mousePosition
        };

        
        List<RaycastResult> results = new List<RaycastResult>();

        // The raycast
        graphicRaycaster.Raycast(pointerEventData, results);

        
        return results.Count > 0;
    }
}
