using System.Collections.Generic;
using Code.Modules;
using EventSystem;
using Unity.VisualScripting;
using UnityEngine;

namespace Code.UI.InGame.ETC
{
    public class WorldHealthController : MonoBehaviour
    {
        [SerializeField] private GameObject healthPrefab;
        [SerializeField] private GameEventChannelSO statusChannel;

        private Dictionary<ModuleOwner, WorldHealthBar>
            _worldHealthBars = new Dictionary<ModuleOwner, WorldHealthBar>();

        private HashSet<WorldHealthBar> _healthBars = new HashSet<WorldHealthBar>();

        private void Awake()
        {
            statusChannel.AddListener<FireChallengeGaugeEvent>(HandleFireChallengeGauge);
            statusChannel.AddListener<FireChallengeGaugeHideEvent>(HandleFireChallengeGaugeHide);
        }

        private void OnDestroy()
        {
            statusChannel.RemoveListener<FireChallengeGaugeEvent>(HandleFireChallengeGauge);
            statusChannel.RemoveListener<FireChallengeGaugeHideEvent>(HandleFireChallengeGaugeHide);
            foreach (var h in _healthBars)
            {
                h.OnPush -= HandleHealthBarPush;
            }
        }

        private void HandleFireChallengeGauge(FireChallengeGaugeEvent obj)
        {
            if (obj.TargetTrm == null)
            {
                // Debug.LogWarning("[ComboGaugeController] Target is null");
                Debug.LogWarning("[WorldHealthController] Target Trm is null");
                return;
            }
            SetHealth(obj.TargetOwner, obj.TargetTrm, obj.Offset, obj.MaxBurnGauge, obj.CurrentBurnGauge);
        }

        private void HandleFireChallengeGaugeHide(FireChallengeGaugeHideEvent obj)
        {
            if (_worldHealthBars.TryGetValue(obj.Target, out var healthBar))
            {
                healthBar.Hide();
            }
        }
        
        private void SetHealth(ModuleOwner owner, Transform targetTransform, Vector2 offset, int maxHealth,
            int currentHealth)
        {
            if (_worldHealthBars.TryGetValue(owner, out var gauge))
            {
                gauge.SetCurrentHealth(currentHealth, offset);
                return;
            }

            var newGauge = Instantiate(healthPrefab).GetComponent<WorldHealthBar>();
            newGauge.transform.SetParent(transform);
            newGauge.transform.localScale = Vector3.one;
            _worldHealthBars.Add(owner, newGauge);
            _healthBars.Add(newGauge);

            newGauge.Setup(targetTransform, owner, offset, maxHealth, currentHealth);
            newGauge.OnPush += HandleHealthBarPush;
        }

        private void HandleHealthBarPush(ModuleOwner obj, WorldHealthBar healthBar)
        {
            healthBar.OnPush -= HandleHealthBarPush;

            _worldHealthBars.Remove(obj);
            _healthBars.Remove(healthBar);

            Destroy(healthBar.gameObject);
        }
    }
}