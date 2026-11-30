using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;

namespace CustomMath
{
    public class MyTransform
    {
        private MyTransform _parent;
        private List<MyTransform> _children = new List<MyTransform>();

        private Vec3 _localPosition = Vec3.Zero;
        private Quat _localRotation = Quat.identity;
        private Vec3 _localScale = Vec3.One;

        public Vec3 position
        {
            get
            {
                if (parent == null)
                    return localPosition;
                return parent.TransformPoint(_localPosition);
            }
            set
            {
                if (parent == null)
                    _localPosition = value;
                else
                    _localPosition = parent.InverseTransformPoint(value);
            }
        }
        public Vec3 localPosition
        {
            get
            {
                return _localPosition;
            }
            set
            {
                _localPosition = value;
            }
        }
        public Vec3 eulerAngles
        {
            get
            {
                if (parent == null)
                    return _localRotation.ToEuler();
                return rotation.ToEuler();
            }
            set
            {
                if (parent == null)
                    localRotation = Quat.Euler(value);
                else
                    rotation = Quat.Euler(value);
            }
        }
        public Vec3 localEulerAngles
        {
            get
            {
                return _localRotation.ToEuler();
            }
            set
            {
                _localRotation = Quat.Euler(value);
            }
        }
        public Vec3 right
        {
            get
            {
                return rotation * Vec3.Right;
            }
            set
            {
                rotation = Quat.FromToRotation(right, value) * rotation;
            }
        }
        public Vec3 up
        {
            get
            {
                return rotation * Vec3.Up;
            }
            set
            {
                rotation = Quat.FromToRotation(up, value) * rotation;
            }
        }
        public Vec3 forward
        {
            get
            {
                return rotation * Vec3.Forward;
            }
            set
            {
                rotation = Quat.FromToRotation(forward, value) * rotation;
            }
        }
        public Quat rotation
        {
            get
            {
                if (parent == null)
                    return _localRotation;
                return parent.rotation * _localRotation;
            }
            set
            {
                if (parent == null)
                    _localRotation = value;
                else
                    _localRotation = Quat.Inverse(parent.rotation) * value;
            }
        }
        public Quat localRotation
        {
            get
            {
                return _localRotation;
            }
            set
            {
                _localRotation = value;
            }
        }
        public Vec3 localScale
        {
            get
            {
                return _localScale;
            }
            set
            {
                _localScale = value;
            }
        }
        public MyTransform parent
        {
            get
            {
                return GetParent();
            }
            set
            {
                SetParent(value);
            }
        }
        public Mat4x4 worldToLocalMatrix
        {
            get
            {
                return localToWorldMatrix.inverse;
            }
        }
        public Mat4x4 localToWorldMatrix
        {
            get
            {
                Mat4x4 mat = Mat4x4.TRS(localPosition, localRotation, localScale);
                if (parent == null)
                    return mat;
                return parent.localToWorldMatrix * mat;
            }
        }

        public MyTransform root => GetRoot();

        public int childCount
        {
            get
            {
                return _children.Count;
            }
        }
        public Vec3 lossyScale
        {
            get
            {
                if (parent == null)
                    return _localScale;
                return localToWorldMatrix.lossyScale;
            }
        }
        public bool hasChanged
        {
            get; set;
        }
        public int hierarchyCapacity
        {
            get
            {
                return _children.Capacity;
            }
            set
            {
                _children.Capacity = value;
            }
        }
        public int hierarchyCount
        {
            get
            {
                int count = 1;
                foreach (MyTransform child in _children)
                {
                    count += child.hierarchyCount;
                }
                return count;
            }
        }
        private MyTransform GetParent()
        {
            return _parent;
        }
        public void SetParent(MyTransform p)
        {
            SetParent(p, true);
        }
        public void SetParent(MyTransform parent, bool worldPositionStays)
        {
            if (parent == _parent)
                return;

            if (parent != null && parent.IsChildOf(this))
                return;

            if (_parent != null)
                _parent._children.Remove(this);

            if (worldPositionStays)
            {
                Vec3 pos = position;
                Quat rot = rotation;
                Vec3 scl = lossyScale;

                _parent = parent;
                if (_parent != null)
                    _parent._children.Add(this);

                position = pos;
                rotation = rot;

                if (_parent != null)
                {
                    Vec3 parentScl = _parent.lossyScale;
                    localScale = new Vec3(parentScl.x != 0 ? scl.x / parentScl.x : 0, parentScl.y != 0 ? scl.y / parentScl.y : 0, parentScl.z != 0 ? scl.z / parentScl.z : 0);
                }
                else
                    localScale = scl;
            }
            else
            {
                _parent = parent;
                if (_parent != null)
                    _parent._children.Add(this);
            }
        }
        public void SetPositionAndRotation(Vec3 position, Quat rotation)
        {
            this.position = position;
            this.rotation = rotation;
        }
        public void SetLocalPositionAndRotation(Vec3 localPosition, Quat localRotation)
        {
            _localPosition = localPosition;
            _localRotation = localRotation;
        }
        public void GetPositionAndRotation(out Vec3 position, out Quat rotation)
        {
            position = this.position;
            rotation = this.rotation;
        }
        public void GetLocalPositionAndRotation(out Vec3 localPosition, out Quat localRotation)
        {
            localPosition = _localPosition;
            localRotation = _localRotation;
        }
        public void Translate(Vec3 translation, [DefaultValue("Space.Self")] Space relativeTo)
        {
            if (relativeTo == Space.World)
                position += translation;
            else if (relativeTo == Space.Self)
                position += TransformDirection(translation);

        }
        public void Translate(Vec3 translation)
        {
            Translate(translation, Space.Self);
        }
        public void Translate(float x, float y, float z, [DefaultValue("Space.Self")] Space relativeTo)
        {
            Translate(new Vec3(x, y, z), relativeTo);
        }
        public void Translate(float x, float y, float z)
        {
            Translate(new Vec3(x, y, z), Space.Self);
        }
        public void Translate(Vec3 translation, MyTransform relativeTo)
        {
            if (relativeTo == null)
                position += translation;
            else
                position += relativeTo.TransformDirection(translation);
        }
        public void Translate(float x, float y, float z, MyTransform relativeTo)
        {
            Translate(new Vec3(x, y, z), relativeTo);
        }
        public void Rotate(Vec3 eulers, [DefaultValue("Space.Self")] Space relativeTo)
        {
            Quat quat = Quat.Euler(eulers);
            if (relativeTo == Space.Self)
                _localRotation *= quat;
            else if (relativeTo == Space.World)
                rotation = quat * rotation;
        }
        public void Rotate(Vec3 eulers)
        {
            Rotate(eulers, Space.Self);
        }
        public void Rotate(float xAngle, float yAngle, float zAngle, [DefaultValue("Space.Self")] Space relativeTo)
        {
            Rotate(new Vec3(xAngle, yAngle, zAngle), relativeTo);
        }
        public void Rotate(float xAngle, float yAngle, float zAngle)
        {
            Rotate(new Vec3(xAngle, yAngle, zAngle), Space.Self);
        }
        public void Rotate(Vec3 axis, float angle, [DefaultValue("Space.Self")] Space relativeTo)
        {
            Quat quat = Quat.AngleAxis(angle, axis);
            if (relativeTo == Space.Self)
                localRotation *= quat;
            else if (relativeTo == Space.World)
                rotation = quat * rotation;
        }
        public void Rotate(Vec3 axis, float angle)
        {
            Rotate(axis, angle, Space.Self);
        }
        public void RotateAround(Vec3 point, Vec3 axis, float angle)
        {
            Quat quat = Quat.AngleAxis(angle, axis);
            Vec3 delta = position - point;
            delta = quat * delta;
            rotation = quat * rotation;
            position = point + delta;
        }
        public void LookAt(MyTransform target, [DefaultValue("Vec3.up")] Vec3 worldUp)
        {
            LookAt(target.position, worldUp);
        }
        public void LookAt(MyTransform target)
        {
            LookAt(target.position, Vec3.Up);
        }
        public void LookAt(Vec3 worldPosition, [DefaultValue("Vec3.up")] Vec3 worldUp)
        {
            Vec3 forward = worldPosition - position;
            if (forward.sqrMagnitude > Vec3.epsilon)
                rotation = Quat.LookRotation(forward, worldUp);
        }
        public void LookAt(Vec3 worldPosition)
        {
            LookAt(worldPosition, Vec3.Up);
        }
        public Vec3 TransformDirection(Vec3 direction)
        {
            return rotation * direction;
        }
        public Vec3 TransformDirection(float x, float y, float z)
        {
            return TransformDirection(new Vec3(x, y, z));
        }
        public void TransformDirections(ReadOnlySpan<Vec3> directions, Span<Vec3> transformedDirections)
        {
            for (int i = 0; i < directions.Length; i++)
                transformedDirections[i] = TransformDirection(directions[i]);
        }
        public void TransformDirections(Span<Vec3> directions)
        {
            TransformDirections(directions, directions);
        }
        public Vec3 InverseTransformDirection(Vec3 direction)
        {
            return Quat.Inverse(rotation) * direction;
        }
        public Vec3 InverseTransformDirection(float x, float y, float z)
        {
            return InverseTransformDirection(new Vec3(x, y, z));
        }
        public void InverseTransformDirections(ReadOnlySpan<Vec3> directions, Span<Vec3> transformedDirections)
        {
            for (int i = 0; i < directions.Length; i++)
                transformedDirections[i] = InverseTransformDirection(directions[i]);
        }
        public void InverseTransformDirections(Span<Vec3> directions)
        {
            InverseTransformDirections(directions, directions);
        }
        public Vec3 TransformVector(Vec3 vector)
        {
            return localToWorldMatrix.MultiplyVector(vector);
        }
        public Vec3 TransformVector(float x, float y, float z)
        {
            return TransformVector(new Vec3(x, y, z));
        }
        public void TransformVectors(ReadOnlySpan<Vec3> vectors, Span<Vec3> transformedVectors)
        {
            for (int i = 0; i < vectors.Length; i++)
                transformedVectors[i] = TransformVector(vectors[i]);
        }
        public void TransformVectors(Span<Vec3> vectors)
        {
            TransformVectors(vectors, vectors);
        }
        public Vec3 InverseTransformVector(Vec3 vector)
        {
            return worldToLocalMatrix.MultiplyVector(vector);
        }
        public Vec3 InverseTransformVector(float x, float y, float z)
        {
            return InverseTransformVector(new Vec3(x, y, z));
        }
        public void InverseTransformVectors(ReadOnlySpan<Vec3> vectors, Span<Vec3> transformedVectors)
        {
            for (int i = 0; i < vectors.Length; i++)
                transformedVectors[i] = InverseTransformVector(vectors[i]);
        }
        public void InverseTransformVectors(Span<Vec3> vectors)
        {
            InverseTransformVectors(vectors, vectors);
        }
        public Vec3 TransformPoint(Vec3 position)
        {
            return localToWorldMatrix.MultiplyPoint3x4(position);
        }
        public Vec3 TransformPoint(float x, float y, float z)
        {
            return TransformPoint(new Vec3(x, y, z));
        }
        public void TransformPoints(ReadOnlySpan<Vec3> positions, Span<Vec3> transformedPositions)
        {
            for (int i = 0; i < positions.Length; i++)
                transformedPositions[i] = TransformPoint(positions[i]);
        }
        public void TransformPoints(Span<Vec3> positions)
        {
            TransformPoints(positions, positions);
        }
        public Vec3 InverseTransformPoint(Vec3 position)
        {
            return worldToLocalMatrix.MultiplyPoint3x4(position);
        }
        public Vec3 InverseTransformPoint(float x, float y, float z)
        {
            return InverseTransformPoint(new Vec3(x, y, z));
        }
        public void InverseTransformPoints(ReadOnlySpan<Vec3> positions, Span<Vec3> transformedPositions)
        {
            for (int i = 0; i < positions.Length; i++)
                transformedPositions[i] = InverseTransformPoint(positions[i]);
        }
        public void InverseTransformPoints(Span<Vec3> positions)
        {
            InverseTransformPoints(positions, positions);
        }
        private MyTransform GetRoot()
        {
            MyTransform root = this;
            while (root.parent != null)
                root = root.parent;
            return root;
        }
        public void DetachChildren()
        {
            for (int i = _children.Count - 1; i >= 0; i--)
            {
                _children[i].SetParent(null);
            }
        }
        public void SetAsFirstSibling()
        {
            if (parent == null)
                return;

            parent._children.Remove(this);
            parent._children.Insert(0, this);
        }
        public void SetAsLastSibling()
        {
            if (parent == null)
                return;

            parent._children.Remove(this);
            parent._children.Add(this);
        }
        public void SetSiblingIndex(int index)
        {
            if (parent == null)
                return;

            parent._children.Remove(this);
            parent._children.Insert(index, this);
        }
        public int GetSiblingIndex()
        {
            if (parent == null)
                return 0;

            return parent._children.IndexOf(this);
        }
        public bool IsChildOf([NotNull] MyTransform parent)
        {
            if (this == parent)
                return true;
            if (_parent == null)
                return false;
            if (_parent == parent)
                return true;

            return _parent.IsChildOf(parent);
        }
        public MyTransform GetChild(int index)
        {
            if (index < 0 || index >= _children.Count)
                throw new ArgumentOutOfRangeException();
            return _children[index];
        }
    }
}