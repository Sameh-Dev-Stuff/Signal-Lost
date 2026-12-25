using UnityEngine;

public class Crosshair : MonoBehaviour
{
   // Register in Start, not OnEnable, because UiManager may not exist yet when OnEnable runs.
   private void Start()
   {
      UiManager.Instance.SetCrosshair((RectTransform)transform);
   }

   private void OnDisable()
   {
      UiManager.Instance.SetCrosshair(null);
   }
}
