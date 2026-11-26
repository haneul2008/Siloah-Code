using System.Collections.Generic;
using Code.Modules;
using EventSystem;
using UnityEngine;

namespace Code.UI.InGame.ETC
{
    public class ComboGaugeController : MonoBehaviour
    {
        [SerializeField] private GameObject gaugePrefab;
        [SerializeField] private GameEventChannelSO statusChannel;
        
        private Dictionary<ModuleOwner, ComboGauge> _comboGauges = new Dictionary<ModuleOwner, ComboGauge>();
        private HashSet<ComboGauge> _gauges = new HashSet<ComboGauge>();

        private void Awake()
        {
            statusChannel.AddListener<BurnGaugeEvent>(HandleBurnGauge);
            statusChannel.AddListener<BurnGaugeHideEvent>(HandleGaugeHide);
        }

        private void OnDestroy()
        {
            statusChannel.RemoveListener<BurnGaugeEvent>(HandleBurnGauge);
            statusChannel.RemoveListener<BurnGaugeHideEvent>(HandleGaugeHide);

            foreach (var g in _gauges)
            {
                g.OnPush -= HandleGaugePush;
            }
        }

        private void HandleGaugeHide(BurnGaugeHideEvent obj)
        {
            if (_comboGauges.TryGetValue(obj.Target, out var gauge))
            {
                gauge.Hide();
            }            
        }

        private void HandleBurnGauge(BurnGaugeEvent obj)
        {
            if (obj.TargetTrm == null)
            {
                Debug.LogWarning("[ComboGaugeController] Target is null");
                return;
            }
            
            if (_comboGauges.TryGetValue(obj.TargetOwner, out var gauge))
            {
                gauge.SetCurrentCombo(obj.CurrentBurnGauge);
                return;
            }

            var newGauge = Instantiate(gaugePrefab).GetComponent<ComboGauge>();
            newGauge.transform.SetParent(transform);
            newGauge.transform.localScale = Vector3.one;
            _comboGauges.Add(obj.TargetOwner, newGauge);
            _gauges.Add(newGauge);
            
            newGauge.Setup(obj.TargetTrm, obj.TargetOwner, obj.Offset, obj.MaxBurnGauge, obj.CurrentBurnGauge);
            newGauge.OnPush += HandleGaugePush;
        }

        private void HandleGaugePush(ModuleOwner obj, ComboGauge gauge)
        {
            gauge.OnPush -= HandleGaugePush;
            
            _comboGauges.Remove(obj);
            _gauges.Remove(gauge);
            
            Destroy(gauge.gameObject);
        }
    }
}
