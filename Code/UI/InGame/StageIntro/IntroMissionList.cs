using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Code.UI.InGame.StageIntro
{
    public class IntroMissionList : MissionList<IntroMissionItem>
    {
        public async UniTask<bool> PlayIntro()
        {
            var activeItems = new List<IntroMissionItem>();

            foreach (IntroMissionItem item in _missionItems)
            {
                if (item == null || item.MissionView.Mission == null || item.gameObject.activeSelf == false)
                    continue;

                item.PrepareIntro();
                activeItems.Add(item);
            }

            if (element != null)
                await element.AddState(UIStringKeys.ShowKey, 1, true);

            // var introTasks = new List<UniTask>(activeItems.Count);
            foreach (IntroMissionItem item in activeItems)
            {
                bool completed = await item.PlayIntro(item == activeItems[activeItems.Count - 1]);
                if (!completed)
                    return false;
            }

            return true;
        }


    }
}
