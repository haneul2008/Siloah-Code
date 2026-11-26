using System.Collections.Generic;
using System.Linq;
using Code.Modules;
using UnityEngine;

namespace Code.Vehicles.Modules
{
    public class PatrolPointSelector : MonoBehaviour, IModule
    {
        private List<PatrolPoint> _patrolPoints;
        private int _currentPatrolPointIndex;
        private Vector3 defaultPatrolPoint;
        private ModuleOwner _owner;
        
        public void Initialize(ModuleOwner owner)
        {
            _owner = owner;
            
            SetThisPosDefaultPoint();
            transform.SetParent(null);
            
            _patrolPoints = GetComponentsInChildren<PatrolPoint>().ToList();
        }

        public void SetThisPosDefaultPoint()
        {
            transform.position = _owner.transform.position;
            defaultPatrolPoint = transform.position;
        }

        public Vector3 GetNextPatrolPoint()
        { 
            PatrolPoint tempPoint = _patrolPoints[_currentPatrolPointIndex];
            _patrolPoints.RemoveAt(_currentPatrolPointIndex);

            int nextIdx = Random.Range(0, _patrolPoints.Count);
            PatrolPoint selectPoint = _patrolPoints[nextIdx];
            _patrolPoints.Add(tempPoint);
            _currentPatrolPointIndex = _patrolPoints.IndexOf(selectPoint);
            
            return selectPoint.Point;
        }
    }
}