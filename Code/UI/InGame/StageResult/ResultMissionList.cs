using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Code.UI.InGame.StageResult
{
    public class ResultMissionList : MissionList<ResultMissionItem>
    {
        public async UniTask PlayResult()
        {
            var activeItems = new List<ResultMissionItem>();

            foreach (var item in _missionItems)
            {
                if (item == null || item.MissionView.Mission == null || item.gameObject.activeSelf == false)
                    continue;

                item.PrepareResult();
                activeItems.Add(item);
            }

            if (element != null)
                await element.AddState(UIStringKeys.ShowKey, 1, true);

            // var introTasks = new List<UniTask>(activeItems.Count);
            foreach (var item in activeItems)
            {
                await item.PlayIntro();
            }

            // await UniTask.WhenAll(introTasks);
        }
    }
}