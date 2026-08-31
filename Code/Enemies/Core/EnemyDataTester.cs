using System;
using UnityEngine;

namespace Code.Enemies.Core
{
    [RequireComponent(typeof(SpriteRenderer), typeof(Animator))]
    public class EnemyDataTester : MonoBehaviour
    {
        [SerializeField] private EnemyDataSO enemyData;
        
        private Animator _animator;

        private const string Idle = "Idle"; 

        private void OnValidate()
        {
            if (enemyData == null) return;
            if (enemyData.controller != null)
            {
                _animator = GetComponent<Animator>();
                _animator.runtimeAnimatorController = enemyData.controller;
                _animator.Play(Idle);
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
        }
    }
}
