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
                Debug.Log("using existing gauge");
                gauge.SetCurrentCombo(obj.CurrentBurnGauge);
                return;
            }

            Debug.Log("Creating new gauge");
            var newGauge = Instantiate(gaugePrefab).GetComponent<ComboGauge>();
            newGauge.transform.SetParent(transform);
            newGauge.transform.localScale = Vector3.one;
            _comboGauges.Add(obj.TargetOwner, newGauge);
            if (!_gauges.Add(newGauge))
            {
                Debug.Log("DIDIEDIEIDEIDIEDIEID");
            }
            
            newGauge.Setup(obj.TargetTrm, obj.TargetOwner, obj.Offset, obj.MaxBurnGauge, obj.CurrentBurnGauge);
            newGauge.OnPush += HandleGaugePush;
        }

        private void HandleGaugePush(ModuleOwner obj, ComboGauge gauge)
        {
            Debug.Log("HEY BIITCH!!!!!!!!!!!!!");
            gauge.OnPush -= HandleGaugePush;
            
            _comboGauges.Remove(obj);
            _gauges.Remove(gauge);
            
            Destroy(gauge.gameObject);
        }
    }
}