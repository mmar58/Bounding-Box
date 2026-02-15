
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MMAR.BoundingBoxPack {
    public class Point : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler {
        public RawImage image;
        public bool selectedPoint = false;
        private void Start() {
            image = GetComponent<RawImage>();
        }
        public enum PointLocation {
            TopLeft,
            TopRight,
            BottomLeft,
            BottomRight
        }
        public BoundingBox box { get; set; }
        public PointLocation location;
        void IBeginDragHandler.OnBeginDrag(PointerEventData eventData) {
            selectedPoint = true;
            box.StartedModification();
        }
        public void OnDrag(PointerEventData eventData) {

            box.ScaleWithPoint(location, eventData.delta);
        }

        public void OnEndDrag(PointerEventData eventData) {
            selectedPoint = false;
            box.DoneModification();
        }


    }
}
