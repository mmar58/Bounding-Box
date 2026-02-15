using UnityEngine;
using UnityEngine.EventSystems;

namespace MMAR.BoundingBoxPack {
    public class Body : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler {
        public BoundingBox box { get; set; }
        public void OnDrag(PointerEventData eventData) {
            box.Move(eventData.delta);
        }

        void IBeginDragHandler.OnBeginDrag(PointerEventData eventData) {
            box.StartedModification();
        }

        void IEndDragHandler.OnEndDrag(PointerEventData eventData) {
            box.DoneModification();
        }
    }
}
