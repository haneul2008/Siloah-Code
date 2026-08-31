using System;
using Code.Utility.PreBuilds;
using Code.Utility.PreBuilds.Runtime;
using UnityEngine;

namespace Code.SaveSystem
{
    public abstract class SaveableSO<T> : SaveableBaseSO, IPreBuildStep where T : SaveData, new()
    {
        /// <summary>
        /// 로드가 되어서 필요한 곳에 적용하기 위한 이벤트
        /// </summary>
        public event Action<T> OnDataLoaded;
        
        /// <summary>
        /// 저장을 할때 미리 저장해야할 데이터 세팅 위한 이벤트
        /// </summary>
        public event Action OnDataSave;
        public T data = new T();

        public override string GetPath(string fileName = "")
        {
            return base.GetPath(data.FileName);
        }

        public override void LoadFile()
        {
            data.Load(GetPath(data.FileName));
            OnDataLoaded?.Invoke(data);
        }

        public override void SaveFile()
        {
            OnDataSave?.Invoke();
            data.Save(GetPath(data.FileName));
        }

        [field:Header("Build settings")]
        [field:SerializeField] public int ExecutionOrder { get; private set; }
        [field:SerializeField] public string StepName { get; private set; }
        public abstract bool Execute();
    }
}