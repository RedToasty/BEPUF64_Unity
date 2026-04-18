using FixMath.NET;
using UnityEngine;
using BEPUphysics.Entities;

namespace BEPUUnity
{
    [ExecuteInEditMode]
    public abstract class ShapeBase : MonoBehaviour
    {
        [SerializeField] protected BEPUutilities.Vector3 m_startPosition;
        [SerializeField] protected BEPUutilities.Quaternion m_startOrientation;
        [SerializeField] protected Fix64 m_mass;

        protected Entity m_entity = null;

        public Entity GetEntity()
        {
            return m_entity;
        }

        private void Update()
        {
            if(!Application.isPlaying)
            {
                m_startPosition.X = (Fix64)transform.position.x;
                m_startPosition.Y = (Fix64)transform.position.y;
                m_startPosition.Z = (Fix64)transform.position.z;

                m_startOrientation.X = (Fix64)transform.rotation.x;
                m_startOrientation.Y = (Fix64)transform.rotation.y;
                m_startOrientation.Z = (Fix64)transform.rotation.z;
                m_startOrientation.W = (Fix64)transform.rotation.w;
            }
        }

        private void LateUpdate()
        {
            if (Application.isPlaying)
            {
                var interpolated = m_entity.BufferedStates.InterpolatedStates;
                var pos = interpolated.Position;
                var rot = interpolated.Orientation;
                transform.position = new Vector3((float)pos.X, (float)pos.Y, (float)pos.Z);
                transform.rotation = new Quaternion((float)rot.X, (float)rot.Y, (float)rot.Z, (float)rot.W);
            }
        }
    }
}