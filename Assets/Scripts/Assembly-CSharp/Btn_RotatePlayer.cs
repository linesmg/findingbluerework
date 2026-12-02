using System;
using UnityEngine;

public class Btn_RotatePlayer : MonoBehaviour
{
    [Serializable]
    public class RotatePlayerBtn
    {
        public float rotatePlayerDivider5 = 0.8f;
        public float mouseSensitivityX = 15f;
        public float mouseSensitivityY = 15f;
    }

    public EZButtoncs ebtn;
    public FPS_Input.Button btnInfo = new FPS_Input.Button();
    public RotatePlayerBtn rotatePlayerBtn = new RotatePlayerBtn();
    private bool isComputerControlled;

    public void Reset() { }

    public void Awake()
    {
        ebtn = GameObject.Find("EZButtonController").GetComponent<EZButtoncs>();
        isComputerControlled = ((Application.platform != RuntimePlatform.IPhonePlayer && Application.platform != RuntimePlatform.Android) ? true : false);
        btnInfo.OnTouchDown = OnTouchDown;
        btnInfo.OnTouchHold = OnTouchHold;
        btnInfo.OnTouchUp = OnTouchUp;
    }

    private void Update()
    {
        if (ebtn.turnedoff)
        {
            if (ebtn.rsC == 1) rotatePlayerBtn.rotatePlayerDivider5 = 4f;
            if (ebtn.rsC == 2) rotatePlayerBtn.rotatePlayerDivider5 = 3.8f;
            if (ebtn.rsC == 3) rotatePlayerBtn.rotatePlayerDivider5 = 3.6f;
            if (ebtn.rsC == 4) rotatePlayerBtn.rotatePlayerDivider5 = 3.4f;
            if (ebtn.rsC == 5) rotatePlayerBtn.rotatePlayerDivider5 = 3f;
        }
        else if (!ebtn.turnedoff && ebtn.rsC == 1)
        {
            rotatePlayerBtn.rotatePlayerDivider5 = 2f;
        }
        else if (!ebtn.turnedoff && ebtn.rsC == 2)
        {
            rotatePlayerBtn.rotatePlayerDivider5 = 1.6f;
        }
        else if (!ebtn.turnedoff && ebtn.rsC == 3)
        {
            rotatePlayerBtn.rotatePlayerDivider5 = 1.2f;
        }
        else if (!ebtn.turnedoff && ebtn.rsC == 4)
        {
            rotatePlayerBtn.rotatePlayerDivider5 = 0.8f;
        }
        else if (!ebtn.turnedoff && ebtn.rsC == 5)
        {
            rotatePlayerBtn.rotatePlayerDivider5 = 0.6f;
        }

        if (isComputerControlled && !ScoreManager.EscPaused)
        {
            float num = PortSettings.MouseSensitivity * ((!ebtn.turnedoff) ? 1f : 0.4f);
            float x = Input.GetAxisRaw("Mouse X") * rotatePlayerBtn.mouseSensitivityX * num;
            float y = Input.GetAxisRaw("Mouse Y") * rotatePlayerBtn.mouseSensitivityY * num;
            FPS_Events.InputRotationVector(new Vector3(x, y, 0f));
        }
    }

    public void OnTouchDown(Touch touch) { }

    public void OnTouchHold(Touch touch)
    {
        FPS_Events.InputRotationVector(new Vector3(
            touch.deltaPosition.x / (rotatePlayerBtn.rotatePlayerDivider5 * ((float)Screen.width / 960f)),
            touch.deltaPosition.y / (rotatePlayerBtn.rotatePlayerDivider5 * ((float)Screen.height / 640f)),
            0f));
    }

    public void OnTouchUp(Touch touch)
    {
        FPS_Events.InputRotationVector(Vector3.zero);
    }

    private void OnEnable()
    {
        FPS_Input.AddButton(btnInfo);
    }

    private void OnDisable()
    {
        FPS_Input.RemoveButton(btnInfo);
    }
}