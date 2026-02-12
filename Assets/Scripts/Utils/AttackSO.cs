using UnityEngine;

[CreateAssetMenu(menuName ="Attack/NormalAttack")]
public class AttackSO : ScriptableObject
{
    public AnimatorOverrideController animatorOV;
    public int damage;
    
}
