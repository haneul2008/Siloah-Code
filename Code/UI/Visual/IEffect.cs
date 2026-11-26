using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Code.UI.Visual
{
    public interface IEffect
    {
        void Initialize(GameObject tar);
        UniTask PlayEffect(string effect, int priority = 0);
    }
}