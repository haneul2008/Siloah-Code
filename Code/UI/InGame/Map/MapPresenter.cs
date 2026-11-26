using Code.Stages;
using Code.UI.InGame.Models;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Code.UI.InGame.Map
{
    public class MapPresenter : PresenterBase<MapModel, MapView>
    {
        public override async UniTask Initialize(ModelBase m)
        {
            await base.Initialize(m);
            
            view.OnStageFocus += HandleStageFocus;
            view.OnStagePress += HandleStagePress;
        }

        private void HandleStageFocus(StageDataSO obj)
        {
            model.FocusedStage = obj;
        }

        private void HandleStagePress(StageDataSO obj)
        {
            model.MoveStage(obj);
        }
    }
}
