using UnityEngine;
using UnityEngine.UI;

public class WeaponSwitcher : MonoBehaviour
{
    [SerializeField] private int index;

    private Button button;

    private void Awake() => button = GetComponent<Button>();

    private void Start() => button.onClick.AddListener(() => GameManager.instance.InputManager.SwitchWeaponInvoke(index));
}
