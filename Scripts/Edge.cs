using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MMAR.BoundingBoxPack {
    public class Edge : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler {
        public RawImage image;
        public bool selectedPoint = false;
        private void Start() {
            image = GetComponent<RawImage>();
        }
        public BoundingBox box { get; set; }
        public RectTransform.Edge location;
        void IBeginDragHandler.OnBeginDrag(PointerEventData eventData) {
            selectedPoint = true;
            box.StartedModification();
        }
        public void OnDrag(PointerEventData eventData) {
            box.ScaleWithEdge(location, eventData.delta);
        }

        void IEndDragHandler.OnEndDrag(PointerEventData eventData) {
            selectedPoint = false;
            box.DoneModification();
        }
    }
}
