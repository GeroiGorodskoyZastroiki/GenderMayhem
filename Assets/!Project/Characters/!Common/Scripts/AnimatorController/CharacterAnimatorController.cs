using UnityEngine;
using VContainer;

public class CharacterAnimatorController : MonoBehaviour
{
    #region Data
    [Inject] public CharacterAnimatorControllerData Data { get; private set; }
    #endregion

    #region References
    [Inject] private ICharacterHealthDataRead _healthData;
    [Inject] private ICharacterStateControllerDataRead _stateControllerData;
    [Inject] private Animator _animator;
    #endregion

    void Update()
    {
        PlayState(MakeStateName());
    }

    public string MakeStateName()
    {
        string name = "";
        if (_healthData.IsDead || _healthData.IsUnconscious)
        {
            name = "Lying";
            if (_healthData.IsAttackedFromFront) name += "Back";
            else name += "Stomach";
            if (_healthData.IsDead) name += "Dead";
            else name += "Unconscious";
        }
        else
        {
            name += _stateControllerData.WeaponId.ToString();
            name += _stateControllerData.StateId.ToString();
        }
        return name;
    }

    void PlayState(string newStateName)
    {
        if (_animator.GetCurrentAnimatorClipInfo(0)[0].clip.name == newStateName) return;
        _animator.Play(newStateName);
        if (newStateName.Contains("Attack")) Data.AttackAnimationStarted?.Invoke(_animator.GetCurrentAnimatorClipInfo(0).Length);
    }
}