using UnityEngine;

/// <summary>
/// Connects weapon reload gameplay to a Unity Animator.
/// Add this component to the weapon object and assign an Animator
/// with a trigger parameter named "Reload".
/// The actual reload clip and transitions must be authored in Unity.
/// </summary>
[DisallowMultipleComponent]
public sealed class WeaponReloadAnimation : MonoBehaviour
{
    [SerializeField] private Animator weaponAnimator;
    [SerializeField] private string reloadTrigger = "Reload";
    [SerializeField, Min(0f)] private float minimumReloadInterval = 0.1f;

    private float nextReloadTime;

    private void Reset()
    {
        weaponAnimator = GetComponentInChildren<Animator>();
    }

    private void Awake()
    {
        if (weaponAnimator == null)
            weaponAnimator = GetComponentInChildren<Animator>();
    }

    /// <summary>Call this when the weapon begins a valid reload.</summary>
    public void PlayReload()
    {
        if (weaponAnimator == null || string.IsNullOrWhiteSpace(reloadTrigger))
            return;

        if (Time.time < nextReloadTime)
            return;

        nextReloadTime = Time.time + minimumReloadInterval;
        weaponAnimator.ResetTrigger(reloadTrigger);
        weaponAnimator.SetTrigger(reloadTrigger);
    }
}
