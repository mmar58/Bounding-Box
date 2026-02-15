using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MMAR.BoundingBoxPack {
    public class RotationPoint : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler {
        public RawImage image;
        private void Start() {
            image = GetComponent<RawImage>();
        }
        public BoundingBox box { get; set; }

        public void OnBeginDrag(PointerEventData eventData) {
            box.StartedModification();
            box.BeginRotate(eventData);
        }
        public void OnDrag(PointerEventData eventData) {
            box.Rotate(eventData);
        }

        void IEndDragHandler.OnEndDrag(PointerEventData eventData) {
            box.DoneModification();
        }
    }
}
