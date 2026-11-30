using DependencyInjection.Runtime;
using Code.Modules;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Code.Statuses
{
    public class StatusModule : MonoBehaviour, IModule, IManageStatus
    {
        [Inject] private Injector _injector;

        [SerializeField] protected StatusDataListSO statusDataList;

        public event Action<StatusType> OnStatusApply; //상태 적용
        public event Action<StatusType> OnStatusRefresh; //상태 갱신(같은 상태 들어왔을 때)
        public event Action<StatusType> OnStatusEnd; //상태 종료

        public HashSet<StatusType> CurrentStatuses { get; protected set; } //현재 상태들
        public bool HasStatuses => CurrentStatuses.Count > 0; //상태가 있는지

        protected readonly HashSet<StatusType> _removeTargets = new HashSet<StatusType>();
        protected ModuleOwner _owner;

        private readonly Dictionary<StatusType, Status> _statusDict = new Dictionary<StatusType, Status>();
        private StatusType[] _updateBuffer;

        public virtual void Initialize(ModuleOwner owner)
        {
            ClearStatus();

            _owner = owner;
            if (CurrentStatuses == null)
                CurrentStatuses = new HashSet<StatusType>();
            else
                CurrentStatuses.Clear();

            _updateBuffer = new StatusType[statusDataList.statusList.Count];

            foreach (StatusDataSO statusData in statusDataList.statusList)
            {
                Status status = statusData.factory.GetInstance(_injector);
                if (status == null) continue;

                status.transform.SetParent(transform, false);
                _statusDict.TryAdd(statusData.statusType, status);
            }

            foreach (Status status in _statusDict.Values)
            {
                status.Initialize(owner);
                status.OnStatusEnd += HandleStatusEnd;
            }
        }

        private void HandleStatusEnd(StatusType type)
        {
            _removeTargets.Add(type);
        }

        protected virtual void Update()
        {
            int updateCount = CurrentStatuses.Count;
            CurrentStatuses.CopyTo(_updateBuffer);

            for (int i = 0; i < updateCount; i++)
            {
                StatusType type = _updateBuffer[i];
                if (!CurrentStatuses.Contains(type)) continue;
                if (_statusDict.TryGetValue(type, out Status status))
                    status?.UpdateStatus();
            }

            foreach (StatusType type in _removeTargets)
            {
                RemoveStatus(type);
            }

            _removeTargets.Clear();
        }

        public virtual bool ApplyStatus(StatusPayLoad payLoad)
        {
            StatusType statusType = payLoad.statusType;

            if (!_statusDict.TryGetValue(statusType, out Status status)) return false;

            StatusDataSO statusData = status.StatusData;

            //만약 같은 상태가 존재하면 갱신하기
            if (CurrentStatuses.Contains(statusType))
            {
                status.Refresh(payLoad);
                OnStatusRefresh?.Invoke(statusType);
                return true;
            }

            //중첩 안되는 상태일 경우 우선순위 비교
            if (statusData.stackType == StatusStackType.NonStackable && GetNonStackableStatus(out StatusDataSO nonStackable))
            {
                if (nonStackable.priority > statusData.priority) return false;

                RemoveStatus(nonStackable.statusType); //새로운 상태의 우선순위가 더 높다면 기존 상태 제거
            }

            //상태 추가
            CurrentStatuses.Add(statusType);
            status.Apply(payLoad);

            if (!CurrentStatuses.Contains(statusType)) return false;

            OnStatusApply?.Invoke(statusType);
            return true;
        }

        public virtual void ClearStatus()
        {
            if (CurrentStatuses != null)
            {
                foreach (StatusType type in CurrentStatuses.ToList())
                {
                    if (_statusDict.TryGetValue(type, out Status status))
                        status.End();
                }
                CurrentStatuses.Clear();
            }

            foreach (Status status in _statusDict.Values)
            {
                status.OnStatusEnd -= HandleStatusEnd;
                if (status.gameObject != null)
                    Destroy(status.gameObject);
            }

            _statusDict.Clear();
            _removeTargets.Clear();
        }

        public virtual void RemoveStatus(StatusType type)
        {
            if (CurrentStatuses == null || CurrentStatuses.Contains(type) == false) return;
            if (!_statusDict.TryGetValue(type, out Status endStatus)) return;

            CurrentStatuses.Remove(type);
            endStatus.End();
            OnStatusEnd?.Invoke(type);
        }

        //중첩가능한 상태가 있는지
        private bool GetNonStackableStatus(out StatusDataSO status)
        {
            status = null;

            foreach (StatusType type in CurrentStatuses)
            {
                StatusDataSO data = _statusDict[type].StatusData;
                if (data.stackType == StatusStackType.NonStackable)
                {
                    status = data;
                    return true;
                }
            }

            return false;
        }

        public virtual bool Has(StatusType type) => CurrentStatuses.Contains(type);

        public virtual StatusDataSO GetStatusData(StatusType type) => _statusDict.TryGetValue(type, out Status status) ? status.StatusData : null;
    }
}
