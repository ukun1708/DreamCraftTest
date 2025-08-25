using UnityEngine;
using UnityEngine.EventSystems;

public class InputHandler : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private bool aiming;
    private Vector2 dir;

    [SerializeField] private LayerMask groundLayer;

    private void Start()
    {
        aiming = false;
    }

    private void Update()
    {
        dir = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));

        GameManager.instance.InputManager.PlayerMoveInvoke(dir);

        if (aiming == true)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, Mathf.Infinity, groundLayer))
            {
                GameManager.instance.InputManager.PlayerAimingInvoke(hit.point);
            }
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.pointerCurrentRaycast.gameObject == gameObject)
        {
            aiming = true;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        aiming = false;
        GameManager.instance.InputManager.PlayerAimingInvoke(Vector3.zero);
    }
}
