using System;
using UnityEngine;

[Serializable]
public class FPSCcameraScript : MonoBehaviour
{
    public float maxRayDistance = 2f;
    public LayerMask layerMask;
    public GUISkin mySkin;
    public bool showGui;
    public UIButton actBtn;

    private EZButtoncs cachedEZButtoncs;

    public virtual void Awake()
    {
        // Безопасный поиск кнопки EZGUI
        GameObject btnObj = GameObject.Find("EZatcBtn");
        if (btnObj != null)
            actBtn = btnObj.GetComponent<UIButton>();

        // Безопасный поиск контроллера
        GameObject controllerObj = GameObject.Find("EZButtonController");
        if (controllerObj != null)
            cachedEZButtoncs = controllerObj.GetComponent<EZButtoncs>();
    }

    public virtual void Update()
    {
        Vector3 direction = transform.TransformDirection(Vector3.forward);
        Vector3 position = transform.position;

        if (Physics.Raycast(position, direction, out RaycastHit hitInfo, maxRayDistance, layerMask.value))
        {
            if (actBtn != null) actBtn.Hide(false);

            bool usePressed = Input.GetButtonDown("Use");
            if (!usePressed && cachedEZButtoncs != null)
                usePressed = cachedEZButtoncs.btpress5;

            if (usePressed)
            {
                GameObject gameObject = hitInfo.collider.gameObject;
                if (gameObject != null)
                    gameObject.BroadcastMessage("Action", SendMessageOptions.DontRequireReceiver);
            }
        }
        else
        {
            if (actBtn != null) actBtn.Hide(true);
        }
    }

    public virtual void Main() { }
}