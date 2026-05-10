using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SinexProgs.Helpers
{
    public static class UsefulFunctions
    {
        #region Functions
        public static float AverageFloatArray(float[] array)
        {
            float avg = 0;
            foreach (float f in array)
                avg += f;

            avg /= array.Length;
            return avg;
        }
        public static float AverageFloatArray(List<float> array)
        {
            float avg = 0;
            foreach (float f in array)
                avg += f;

            avg /= array.Count;
            return avg;
        }

        public static float AverageIntArray(int[] array)
        {
            float avg = 0;
            foreach (int i in array)
                avg += i;

            avg /= array.Length;
            return avg;
        }
        public static float AverageIntArray(List<int> array)
        {
            float avg = 0;
            foreach (int i in array)
                avg += i;

            avg /= array.Count;
            return avg;
        }

        public static int GetLayerCollisionMask(int layer)
        {
            int layerMask = 0;
            for (int i = 0; i < 32; i++)
            {
                if (!Physics.GetIgnoreLayerCollision(layer, i))
                {
                    layerMask = layerMask | 1 << i;
                }
            }
            return layerMask;
        }

        public static bool CheckCapsuleCollider(CapsuleCollider capsule, Vector3 offset, LayerMask layerMask)
        {
            Vector3 totalOffset = capsule.center + offset;
            float pointOffset = capsule.height / 2f - capsule.radius;
            Vector3 point3DOffset = Vector3.zero;
            switch (capsule.direction)
            {
                case 0:
                    point3DOffset.x = pointOffset; break;
                case 1:
                    point3DOffset.y = pointOffset; break;
                case 2:
                    point3DOffset.z = pointOffset; break;
            }
            Vector3 p1 = totalOffset + point3DOffset;
            Vector3 p2 = totalOffset - point3DOffset;
            return Physics.CheckCapsule(p1, p2, capsule.radius, layerMask);
        }
        public static bool CheckCapsuleCollider(CapsuleCollider capsule, Vector3 offset)
        {
            return CheckCapsuleCollider(capsule, offset, GetLayerCollisionMask(capsule.gameObject.layer));
        }
        
        public static bool RaycastAtYPlane(Ray ray, float yPlane, out Vector3 point)
        {
            point.y = yPlane;

            float dy = yPlane - ray.origin.y;
            float dx = ray.direction.x * dy / ray.direction.y;
            float dz = ray.direction.z * dy / ray.direction.y;
            point.x = ray.origin.x + dx;
            point.z = ray.origin.z + dz;

            return -ray.direction.y * (ray.origin.y - yPlane) > 0;
        }
        
        public static float Max(float a, float b, float c, float d)
        {
            float ab = a > b ? a : b;
            float cd = c > d ? c : d;
            return   ab > cd ? ab : cd;
        }
        public static float Min(float a, float b, float c, float d)
        {
            float ab = a < b ? a : b;
            float cd = c < d ? c : d;
            return   ab < cd ? ab : cd;
        }
        
        public static float Max(float a, float b, float c)
        {
            float ab = a > b ? a : b;
            return    ab > c ? ab : c;
        }
        public static float Min(float a, float b, float c)
        {
            float ab = a < b ? a : b;
            return    ab < c ? ab : c;
        }

        private static PointerEventData _eventDataCurrentPosition;
        private static List<RaycastResult> _results;
        public static readonly int IgnoreUIRaycastLayer = LayerMask.NameToLayer("Ignore UI Raycast");
        public static bool IsOverUI()
        {
            _eventDataCurrentPosition = new PointerEventData(EventSystem.current) { position = Input.mousePosition };
            _results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(_eventDataCurrentPosition, _results);
            foreach (RaycastResult r in _results)
            {
                if (r.gameObject.layer != IgnoreUIRaycastLayer)
                    return true;
            }
            return false;
        }
        
        public static bool IsUIInputSelected()
        {
            GameObject curGO = EventSystem.current.currentSelectedGameObject;
            return !curGO || !curGO.TryGetComponent(out InputField _);
        }

        public static int SetBit(int value, bool bitval, int bitpos)
        {
            return bitval ? EnableBit(value, bitpos) : DisableBit(value, bitpos);
        }
        public static int EnableBit(int value, int bitpos) => value | (1 << bitpos);
        public static int DisableBit(int value, int bitpos) => value & ~(1 << bitpos);
        public static int FlipBit(int value, int bitpos) => value ^ (1 << bitpos);

        public static void SetBitRef(ref int value, bool bitval, int bitpos)
        {
            if (bitval)
                EnableBitRef(ref value, bitpos);
            else
                DisableBitRef(ref value, bitpos);
        }
        public static void EnableBitRef(ref int value, int bitpos) => value |= (1 << bitpos);
        public static void DisableBitRef(ref int value, int bitpos) => value &= ~(1 << bitpos);
        public static bool GetBit(int value, int bitpos) => (value & (1 << bitpos)) != 0;
        
        public static Rect GetWorldRect(RectTransform rectTrans)
        {
            Rect rect = rectTrans.rect;
            rect.min = rectTrans.TransformPoint(rect.min);
            rect.max = rectTrans.TransformPoint(rect.max);
            return rect;
        }
        public static Rect GetLocalRect(RectTransform rectTrans, Transform localTrans)
        {
            Rect rect = rectTrans.rect;
            RectTransform parent = (RectTransform)rectTrans.parent;
            rect.min = localTrans.InverseTransformPoint(parent.TransformPoint(rect.min));
            rect.max = localTrans.InverseTransformPoint(parent.TransformPoint(rect.max));
            return rect;
        }


        #endregion

        #region Unsafe Functions
        /*public static float InverseSqrtFast(float x)
        {
            unsafe
            {
                var xhalf = 0.5f * x;
                var i = *(int*)&x; // Read bits as integer.
                i = 0x5f375a86 - (i >> 1); // Make an initial guess for Newton-Raphson approximation
                x = *(float*)&i; // Convert bits back to float
                x = x * (1.5f - (xhalf * x * x)); // Perform left single Newton-Raphson step.
                return x;
            }
        }*/
        #endregion

        #region Extensions
        public static float Squared(this float f) => f * f;
        public static int Squared(this int i) => i * i;

        public static void Invert(this ref bool b) => b = !b;

        public static bool Contains(this Rect rect, Rect other)
        {
            return other.xMin >= rect.xMin &&
                   other.yMin >= rect.yMin &&
                   other.xMax <= rect.xMax &&
                   other.yMax <= rect.yMax;
        }
        
        public static Rect InverseTransformRect(this RectTransform transform, Rect rect)
        {
            rect.min = transform.InverseTransformPoint(rect.min);
            rect.max = transform.InverseTransformPoint(rect.max);
            return rect;
        }
        public static Rect TransformRect(this RectTransform transform, Rect rect)
        {
            rect.min = transform.TransformPoint(rect.min);
            rect.max = transform.TransformPoint(rect.max);
            return rect;
        }
        public static Rect TransformRect(this RectTransform transform, Rect rect, RectTransform targetTransform)
        {
            rect.min = targetTransform.InverseTransformPoint(transform.TransformPoint(rect.min));
            rect.max = targetTransform.InverseTransformPoint(transform.TransformPoint(rect.max));
            return rect;
        }
        #endregion
    }
}
