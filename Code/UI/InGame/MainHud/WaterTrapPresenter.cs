using Assets.Code.Skills.ActiveSkills.WaterSouls.WaterTrapSkills;
using Code.Souls.Core;
using Code.UI.InGame.Models;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Code.UI.InGame.MainHud
{
    public class WaterTrapPresenter : PresenterBase<SoulModel, WaterTrapView>
    {
        [SerializeField] private SoulDataSO waterGodSoulData;

        private WaterTrapSkill _waterTrapSkill;

        public override async UniTask Initialize(ModelBase m)
        {
            view.gameObject.SetActive(false);

            await base.Initialize(m);

            model.OnActiveSoulChanged += HandleChangeSoul;
            HandleChangeSoul();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            if (model != null)
                model.OnActiveSoulChanged -= HandleChangeSoul;
            BindSkill(null);
        }

        private void HandleChangeSoul()
        {
            WaterTrapSkill nextSkill = IsWaterGod() ? model.CurrentActiveSkill as WaterTrapSkill : null;
            if (nextSkill == null)
            {
                BindSkill(null);
                view.gameObject.SetActive(false);
                return;
            }

            BindSkill(nextSkill);
            HandleTrapCountChange();
            view.gameObject.SetActive(true);
        }

        private void BindSkill(WaterTrapSkill nextSkill)
        {
            if (ReferenceEquals(_waterTrapSkill, nextSkill)) return;

            if (_waterTrapSkill is not null)
                _waterTrapSkill.OnTrapCountChange -= HandleTrapCountChange;

            _waterTrapSkill = nextSkill;

            if (_waterTrapSkill != null)
                _waterTrapSkill.OnTrapCountChange += HandleTrapCountChange;
        }

        private void HandleTrapCountChange()
        {
            if (view != null && _waterTrapSkill != null)
                view.Bind(SoulUIProperty.WaterTrapSkill, _waterTrapSkill.CurrentTrapCount);
        }

        private bool IsWaterGod()
        {
            return waterGodSoulData != null && model.CurrentActiveSoul == waterGodSoulData;
        }
    }
}
