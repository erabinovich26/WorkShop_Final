using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public enum PlayerState 
    { 
        Move, 
        Dash, 
        Charge, 
        Release
    }

    PlayerState state = PlayerState.Move;
    CharacterController controller;


    [Header("movement variables-----------------------")]

    public float playerSpeed = 5;

    [Header("Dash variables---------------------------")]

    public float dashDistance = 4;
    public float dashDuration = .15f;
    public float dashCooldown = .5f;
    private float lastDashTime = -100f;
    private float dashTimer;
    public int dashesUsed;
    public int maxDashes;
    public float comboWindow = .3f;
    private Vector3 dashDirection;

    [Header("Bow variables----------------------------")]

    public float maxChargeTime = 1.5f;
    private float chargeTime;
    private float chargeLevel; 
    public float shotRange = 0; 
    public bool isBombLoaded = false;
    public GameObject arrowPrefab;

    public GameObject bowSliderCanvas;
    public Slider bowSlider;

   

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = GetComponent<CharacterController>();
        maxDashes = PlayerStatsHolder.maxDashes;
        bowSlider.value = 0;
    }

    // Update is called once per frame
    void Update()
    {
        switch (state) 
        {
            case PlayerState.Move:
                TickMove(); 
                break;

            case PlayerState.Dash:               
                TickDash(); 
                break;

            case PlayerState.Charge: 
                TickCharge(); 
                break;

            case PlayerState.Release: 
                TickRelease(); 
                break;

        }
    }

    void SetState(PlayerState newState)
    {
        if (newState == PlayerState.Dash)
        {
            //Debug.Log("dashing");
        }

        else if (state == newState)
        {
            return;
        }

        ExitState(state);

        state = newState;

        EnterState(newState);
    }

    void EnterState(PlayerState newState)
    {
        switch (newState)
        {
            //case PlayerState.Idle: break;
            case PlayerState.Move:
                break;
            case PlayerState.Dash:
                StartDash();
                break;
            case PlayerState.Charge: 
                bowSlider.value = 0;
                chargeTime = 0;
                chargeLevel = 0;
                break;
            case PlayerState.Release:
                float shotDistance = chargeLevel * shotRange;
                Vector3 spawnPos = transform.position + transform.forward * .8f;
                GameObject arrow = Instantiate(arrowPrefab, spawnPos, Quaternion.identity);
                arrow.GetComponent<Arrow>().Launch(transform.forward, shotDistance);

                //Debug.Log("Fired at charge " + chargeLevel + ", distance " + chargeLevel * shotRange);
                break;
        }
    }

    void ExitState(PlayerState oldState)
    {
        switch (oldState)
        {
            //case PlayerState.Idle: break;
            case PlayerState.Move: break;
            case PlayerState.Dash: 
                lastDashTime = Time.time;
                break;
            case PlayerState.Charge:
                bowSlider.value = 0;
                break;
            case PlayerState.Release: break;
        }
    }

    void TickMove()
    {
        maxDashes = PlayerStatsHolder.maxDashes;
        Vector2 input = Vector2.zero;

        if (Keyboard.current.wKey.isPressed) input.y += 1;
        if (Keyboard.current.sKey.isPressed) input.y -= 1;
        if (Keyboard.current.dKey.isPressed) input.x += 1;
        if (Keyboard.current.aKey.isPressed) input.x -= 1;

        Vector3 direction = new Vector3(input.x, 0, input.y).normalized;
        controller.Move(direction * playerSpeed * Time.deltaTime);

        if (direction != Vector3.zero) transform.forward = direction;

        if(Keyboard.current.spaceKey.wasPressedThisFrame) 
        {
            bool inComboWindow = dashesUsed > 0 && dashesUsed < maxDashes && Time.time <= lastDashTime + comboWindow;
            bool cooldownReady = Time.time >= lastDashTime + dashCooldown;

            if (inComboWindow)
            {
                SetState(PlayerState.Dash);
            }
            else if(cooldownReady)
            {
                dashesUsed = 0;
                SetState(PlayerState.Dash);
            }
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            SetState(PlayerState.Charge);
        }
    }

    void TickDash()
    {
        float dashSpeed = dashDistance / dashDuration; 
        controller.Move(dashDirection * dashSpeed * Time.deltaTime);

        dashTimer += Time.deltaTime;

        maxDashes = PlayerStatsHolder.maxDashes;

        if (Keyboard.current.spaceKey.wasPressedThisFrame && dashesUsed < maxDashes) // starts the second dahs while not going through the set state route 
        {
            //Debug.Log("second Dash");
            StartDash();
            return;
        }

        if (dashTimer > dashDuration) 
        { 
            SetState(PlayerState.Move); 
        }
    }

    void TickCharge()
    {
        chargeTime += Time.deltaTime;
        chargeLevel = Mathf.Clamp01(chargeTime / maxChargeTime);
        bowSlider.value = chargeLevel;

        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        Plane groundPlane = new Plane(Vector3.up, transform.position);

        if (groundPlane.Raycast(ray, out float distance))
        {
            Vector3 hitPoint = ray.GetPoint(distance);
            Vector3 aimDirection = hitPoint - transform.position;
            aimDirection.y = 0;

            Debug.DrawLine(transform.position, hitPoint, Color.red);

            if (aimDirection != Vector3.zero)
            {
                transform.forward = aimDirection.normalized;
            }

        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            SetState(PlayerState.Release);
        }
    }

    void TickRelease()
    {
        SetState(PlayerState.Move);
    }

    void StartDash()
    {
        dashesUsed++;
        dashDirection = transform.forward;
        dashTimer = 0;
        //Debug.Log($"StartDash: {dashesUsed}/{maxDashes}");
    }
}
