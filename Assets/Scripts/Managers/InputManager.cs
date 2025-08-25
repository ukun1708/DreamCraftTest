using System;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    public event Action<Vector2> OnPlayerMoveChanged;
    public event Action<Vector3> OnAimingChanged;
    public event Action<int> OnSwitchWeaponChanged;

    public void Init()
    {
        print("InputManager init");
    }

    public void PlayerMoveInvoke(Vector2 dir) => OnPlayerMoveChanged?.Invoke(dir);
    public void PlayerAimingInvoke(Vector3 dir) => OnAimingChanged?.Invoke(dir);
    public void SwitchWeaponInvoke(int index) => OnSwitchWeaponChanged?.Invoke(index);
}
