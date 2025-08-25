using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour, IDamagable
{
    public static PlayerController instance;

    [SerializeField] private float maximumSpeed;
    [SerializeField] private float gravityMultiplier;
    [SerializeField] private FadeHitEffect hitEffect;
    [SerializeField] private HealthSystem healthSystem;

    private float ySpeed;
    private CharacterController characterController;
    private bool isAiming;

    private void Awake()
    {
        instance = this;
        characterController = GetComponent<CharacterController>();
    }

    private IEnumerator Start()
    {
        yield return new WaitUntil(() => GameManager.instance.IsInitialized);

        GameManager.instance.InputManager.OnPlayerMoveChanged += Move;
        GameManager.instance.InputManager.OnAimingChanged += Aiming;
    }

    private void OnDisable()
    {
        GameManager.instance.InputManager.OnPlayerMoveChanged -= Move;
        GameManager.instance.InputManager.OnAimingChanged -= Aiming;
    }

    private void Move(Vector2 dir)
    {
        Vector3 movedirection = new(dir.x, 0f, dir.y);

        float inputMagnitude = Mathf.Clamp01(movedirection.magnitude);

        var speed = inputMagnitude * maximumSpeed;

        movedirection.y = 0f;
        movedirection.Normalize();

        float gravity = Physics.gravity.y * gravityMultiplier;

        if (ySpeed > -70)
        {
            ySpeed += gravity * Time.deltaTime;
        }

        Vector3 velocity = movedirection * speed;
        velocity.y = ySpeed;

        characterController.Move(velocity * Time.deltaTime);

        if (movedirection != Vector3.zero && !isAiming)
        {
            Quaternion toRotation = Quaternion.LookRotation(movedirection, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, toRotation, 850 * Time.deltaTime);
        }
    }


    private void Aiming(Vector3 dir)
    {
        if (dir.magnitude > 0)
        {
            Vector3 direction = dir - transform.position;
            direction.y = 0;

            isAiming = true;

            Quaternion toRotation = Quaternion.LookRotation(direction, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, toRotation, 850 * Time.deltaTime);
        }
        else
        {
            isAiming = false;
        }
    }

    public void TakeDamage(float damage)
    {
        if (hitEffect != null)
        {
            hitEffect.OnHit();
        }

        healthSystem.TakeDamage(damage);
    }
}
