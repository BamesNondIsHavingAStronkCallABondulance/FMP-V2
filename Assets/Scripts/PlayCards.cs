using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class PlayCards : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    public LineRenderer lineRenderer;

    public GameObject card;
    public GameObject enemyPosition;

    private Vector2 originalPosition;
    private Vector2 originalScale;

    private Vector2 startMousePos;
    private Vector2 mousePos;

    //-2.7, -2.2 for card 1

    public void OnBeginDrag(PointerEventData eventData)
    {
        originalPosition = transform.position;
        transform.localScale += new Vector3(0.2f, 0.2f, 0);

        startMousePos = Input.mousePosition;

        startMousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        //Vector2 worldPoint2d = new Vector2(worldPoint.x, worldPoint.y);
    }

    public void OnDrag(PointerEventData eventData)
    {
        mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition); //Input.mousePosition;

        /* if (mousePos.x >= -2.7f)
         {
             lineRenderer.SetPosition(0, new Vector3(-2.7f, -2.2f));
         }
        */

        // Try to get line to only start if above the card


        lineRenderer.SetPosition(0, new Vector3(-2.7f, -2.2f));
        lineRenderer.SetPosition(1, new Vector3(mousePos.x, mousePos.y));

    }

    public void OnEndDrag(PointerEventData eventData)
    {
        transform.position = new Vector2(originalPosition.x, originalPosition.y);
        transform.localScale = originalScale;

        lineRenderer.SetPosition(0, new Vector3(0, 0));
        lineRenderer.SetPosition(1, new Vector3(0, 0));
    }

    private void Start()
    {
        print(transform.position);
        originalScale = transform.localScale;
        card = GetComponent<GameObject>();
    }
}
