using System;
using MMAR.Util;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Splines;
using UnityEngine.UI;

namespace MMAR.BoundingBoxPack {
    public class BoundingBox : MonoBehaviour {
        [Header("Transforms")]
        public Transform mainBoundingBox;
        RectTransform topMenuRectTransform, mainBoundingBoxRectTranform;
        [Header("Menu")]
        public GameObject topMenu;
        public float topMenuOffset;
        public RectTransform target { get; private set; }
        [Header("Bounding Box Parts")]
        public Body body;
        public List<Edge> edges;
        public List<Point> points;
        public RotationPoint rotationPoint;
        Vector3 _lastEventPosition;
        Vector3 topMenuPosition = new();
        bool showTopMenuAtBottom = false;

        public static BoundingBox instance;

        void Awake() {
            #region Setting Rect Transform
            topMenuRectTransform = topMenu.GetComponent<RectTransform>();
            mainBoundingBoxRectTranform = mainBoundingBox.GetComponent<RectTransform>();
            #endregion
            body.box = this;

            foreach (var edge in edges) {
                edge.box = this;
            }

            foreach (var point in points) {
                point.box = this;
            }

            rotationPoint.box = this;
            //topLeftRotPoint.box = this;
            //topRightRotPoint.box = this;
            //bottomLeftRotPoint.box = this;
            //bottomRightRotPoint.box = this;
            instance = this;
        }

        public void Set(RectTransform target) {
            this.target = target;
            Refresh();
            mainBoundingBox.gameObject.SetActive(true);
            UpdateTopMenu();
        }

        public void Hide() {
            mainBoundingBox.gameObject.SetActive(false);
            topMenu.SetActive(false);
        }
        public void Refresh() {
            mainBoundingBox.position = target.transform.position;
            mainBoundingBox.rotation = target.transform.rotation;
            mainBoundingBoxRectTranform.sizeDelta = target.rect.size;
            CalculateTopMenuPosition();
        }

        void UpdateTopMenu() {
            topMenuRectTransform.position = topMenuPosition;
            topMenuRectTransform.sizeDelta = new(mainBoundingBoxRectTranform.sizeDelta.x, topMenuRectTransform.sizeDelta.y);
            topMenu.SetActive(true);
        }
        void CalculateTopMenuPosition() {
            #region Getting max height of the bounding box
            Vector3[] corners = new Vector3[4];
            mainBoundingBoxRectTranform.GetWorldCorners(corners);
            // Find the maximum Y position among the corners
            float maxHeight = Mathf.Max(corners[0].y, corners[1].y, corners[2].y, corners[3].y);
            #endregion
            #region Creating temp position
            var tempPosition = mainBoundingBox.position;
            tempPosition.y = maxHeight + topMenuOffset;
            #endregion
            //If the temp position doesn't exceed the screen height
            if (tempPosition.y + topMenuOffset / 2 < Screen.height) {
                //Saving the item option position
                topMenuPosition = tempPosition;

                showTopMenuAtBottom = false;
            }
            //If the temp position exceed the screen height
            else {
                //Grabbing min position
                float minHeight = Mathf.Min(corners[0].y, corners[1].y, corners[2].y, corners[3].y);
                //Updating temp position
                tempPosition.y = minHeight - topMenuOffset;
                //Saving the item option position
                topMenuPosition = tempPosition;

                showTopMenuAtBottom = true;
            }
        }
        /// <summary>
        /// Starteds the modification.
        /// </summary>
        public void StartedModification() {
            HideItems();
        }

        /// <summary>
        /// Dones the modification.
        /// </summary>
        public void DoneModification() {
            ShowItems();
        }
        /// <summary>
        /// Shows the items.
        /// </summary>
        void ShowItems() {
            rotationPoint.image.color = ColorUtil.ChangeAlpha(rotationPoint.image.color, 1);

            foreach (var edge in edges) {
                edge.image.color = Color.white;

            }

            foreach (var point in points) {
                point.image.color = ColorUtil.ChangeAlpha(Color.white, 1);
                point.gameObject.SetActive(true);
            }

            UpdateTopMenu();
        }
        /// <summary>
        /// Hides the items to give feel like canva.
        /// </summary>
        void HideItems() {
            rotationPoint.image.color = ColorUtil.ChangeAlpha(rotationPoint.image.color, 0);

            foreach (var edge in edges) {
                if (edge.selectedPoint) {
                    edge.image.color = Color.blue;
                    break;
                }

            }

            foreach (var point in points) {
                if (point.selectedPoint) {
                    point.image.color = ColorUtil.ChangeAlpha(Color.blue, 1);
                }
                else {
                    point.gameObject.SetActive(false);
                }
            }

            topMenu.SetActive(false);
        }
        public void Move(Vector2 delta) {
            target.position += (Vector3)delta;
            Refresh();
        }

        public void BeginRotate(PointerEventData eventData) {
            _lastEventPosition = eventData.position;
        }

        public void Rotate(PointerEventData eventData) {
            var from = _lastEventPosition - target.position;
            var to = (Vector3)eventData.position - target.position;

            target.Rotate(Vector3.forward, Vector3.SignedAngle(from, to, Vector3.forward));
            Refresh();

            _lastEventPosition = eventData.position;
        }

        public void ScaleWithPoint(Point.PointLocation point, Vector2 delta) {
            delta = target.InverseTransformVector(delta);

            Vector2 pivot;
            switch (point) {
                case Point.PointLocation.TopLeft:
                    pivot = new Vector2(1, 0);
                    delta.x *= -1;
                    break;
                case Point.PointLocation.TopRight:
                    pivot = new Vector2(0, 0);
                    break;
                case Point.PointLocation.BottomLeft:
                    pivot = new Vector2(1, 1);
                    delta.x *= -1;
                    delta.y *= -1;
                    break;
                case Point.PointLocation.BottomRight:
                    pivot = new Vector2(0, 1);
                    delta.y *= -1;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(point), point, null);
            }

            var affectRatio = new Vector2(0.5f, 0.5f) - pivot;
            var movement = delta * affectRatio;
            target.sizeDelta += delta;
            target.transform.position += target.TransformVector(movement);
            Refresh();
        }

        public void ScaleWithEdge(RectTransform.Edge edge, Vector2 delta) {
            Vector3 movement;
            delta = target.InverseTransformVector(delta);
            switch (edge) {
                case RectTransform.Edge.Left:
                    delta.x *= -1;
                    delta.y = 0;
                    movement = delta * 0.5f;
                    movement.x *= -1;
                    break;
                case RectTransform.Edge.Right:
                    delta.y = 0;
                    movement = delta * 0.5f;
                    break;
                case RectTransform.Edge.Top:
                    delta.x = 0;
                    movement = delta * 0.5f;
                    break;
                case RectTransform.Edge.Bottom:
                    delta.x = 0;
                    delta.y *= -1;
                    movement = delta * 0.5f;
                    movement.y *= -1;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(edge), edge, null);
            }

            target.sizeDelta += delta;
            target.transform.position += target.TransformVector(movement);
            Refresh();
        }


    }
}
