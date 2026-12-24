using System;
using FMOD.Studio;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerInputHandler : MonoBehaviour
{
    Camera camera;
    
    public enum ControlScheme
    {
        KeyboardMouse,
        Controller,
        XboxController
    }
    private InputActions inputActions;

    private ControlScheme controlScheme;
    private ControlScheme startingControlScheme = ControlScheme.KeyboardMouse;

    public Vector2 LastNotNullMoveInput;
    public Vector2 MoveInput { get; private set; }
    public Vector2 MousePosition { get; private set; }
    public Vector2 RightStickInput { get; private set; }

    private Vector3 lastLookDirection;
    
    //TODO: [TODO-3D-009] Convert `AimDirection` and `LookDirection` from 2D screen-space vectors to 3D world-space XZ ground directions (`Vector3`).
    // Why: Subtracting `Camera.main.WorldToScreenPoint(transform.position)` from `MousePosition` in 2D screen pixels does not map 1:1
    // to 3D world XZ directions under an angled or perspective 3D camera (due to perspective foreshortening and camera yaw), and raw
    // gamepad stick `(x, y)` must also be rotated by the camera's horizontal yaw to match camera-relative movement in `PlayerController`.
    // Approach: For `KeyboardMouse`, cast `Camera.main.ScreenPointToRay(MousePosition)` against a horizontal mathematical plane at player
    // pivot height (`new Plane(Vector3.up, transform.position)`) or 3D ground raycast and take `(hitPoint - transform.position)` flattened
    // to XZ (`y = 0`). For `Controller`/`XboxController`, map stick `(x, y)` onto `camRightXZ * stick.x + camForwardXZ * stick.y`.
    // Dependencies: PlayerCombat, PlayerController, UtilityItem, FishingRodAimEffect, Main Camera.
    public Vector3 AimDirection 
    {
        get
        {
            if (controlScheme == ControlScheme.KeyboardMouse)
            {
                return LookDirection;
            }
            else
            {
                return RightStickInput.normalized;
            }
        }
    }

    public Vector3 LookDirection
    {
        get
        {
            Vector3 lookDirection = Vector3.zero;

            if (!camera)
            {
                Debug.LogWarning("No camera assigned inside PlayerInputHandler while calling for LookDirection property");
                return Vector3.zero;
            }
            
            if (controlScheme == ControlScheme.KeyboardMouse)
            {
                Ray ray = camera.ScreenPointToRay(MousePosition);
                
                Plane groundPlane = new Plane(Vector3.up, transform.position);

                if (groundPlane.Raycast(ray, out float distance))
                {
                    Vector3 mouseWorldPosition = ray.GetPoint(distance);
                    
                    lookDirection = mouseWorldPosition - transform.position;
                    
                    lookDirection.y = 0;
                    lookDirection.Normalize();
                }
            }

            if (controlScheme == ControlScheme.Controller ||  controlScheme == ControlScheme.XboxController)
            {
                lookDirection = GetCameraRelativeDirection(MoveInput);
            }

            if (lookDirection.sqrMagnitude > 0.0001f)
            {
                lastLookDirection = lookDirection;
                return lookDirection;
            }
            return lastLookDirection;
        }
    }

    public float FishingRodTimePressed { get; private set; }
    
    //Upgrade Menu
    private bool isBuyPressed = false;
    public float BuyTimePressed { get; private set; }
    public event Action<float> BuyTimePressedChanged;
    public event Action BuyPressed;
    public event Action BuyReleased;
    public event Action SavepointExitPressed;
    public event Action OpenUpgradeMenuPressed;
    public event Action CloseUpgradeMenuPressed;
    public event Action ToggleDescriptionPressed;
    public event Action<float> YDirectionalInputPressed;

    //Control Schemes
    public event Action controlSchemeChanged;
    
    //
    public event Action NextPanel;
    public event Action InteractPressed;

    public event Action AttackPressed;

    public event Action SecondaryAttackPressed;
    public event Action UtilityPressed;
    public event Action UtilityReleased;
    

    public event Action UtilityAttack;

    public event Action Dash;

    public event Action Heal;

    public event Action DialogueNext;
    public event Action ExitRestSpot;

    public event Action ComicNext;
    
    public event Action AnyFkngButtonPressed;
    
    
    private bool fishingRodPressed = false;
    
    private void Awake()
    {
        inputActions = new InputActions();
        controlScheme = ControlScheme.KeyboardMouse;
    }

    private void Start()
    {
        camera = Camera.main;
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();
        inputActions.InputScheme.Enable();
        inputActions.Menus.Enable();
    }

    private void OnDisable()
    {
        inputActions.Player.Disable();
        inputActions.InputScheme.Disable();
        inputActions.Menus.Disable();
    }

    private void Update()
    {
        if (inputActions.Player.Restart.WasPressedThisFrame() && SceneManager.GetActiveScene().name == "FinalTutorial")
        {
            EnvironmentDirector.Instance.GetCurrentMusic().stop(STOP_MODE.IMMEDIATE);
            EnvironmentDirector.Instance.GetCurrentMusic().release();
            SceneManager.LoadScene("MainMenu");
        }
        
        if (inputActions.InputScheme.EVERYFUCKINGBUTTON.WasPressedThisFrame())
        {
            AnyFkngButtonPressed?.Invoke();
        }
        
        if (!GameManager.Instance)
            return;
        
        if (GameManager.Instance.CurrentState == GameState.Dialogue)
        {
            if (inputActions.Player.Interact.WasPressedThisFrame())
            {
                Debug.Log("new dialogue line");
                DialogueNext?.Invoke();
                NextPanel?.Invoke();
            }
        }
        
        bool controlSchemeChanged = false;
        
        if (inputActions.InputScheme.KeyboardMouseInput.WasPressedThisFrame() && controlScheme != ControlScheme.KeyboardMouse)
        {
            Cursor.visible = true;
            controlScheme = ControlScheme.KeyboardMouse;
            GameManager.Instance.SetControlScheme(controlScheme);
            Debug.Log("Now using Keyboard Mouse");
        }

        if (inputActions.InputScheme.ControllerInput.WasPressedThisFrame() && controlScheme != ControlScheme.Controller)
        {
            Cursor.visible = false;
            controlScheme = ControlScheme.Controller;
            GameManager.Instance.SetControlScheme(controlScheme);
            Debug.Log("Now using PlayStation Controller");
        }

        if (inputActions.InputScheme.XboxInput.WasPressedThisFrame() && controlScheme != ControlScheme.XboxController)
        {
            Cursor.visible = false;
            controlScheme = ControlScheme.XboxController;
            GameManager.Instance.SetControlScheme(controlScheme);
            Debug.Log("Now using Xbox Controller");
        }

        UpdateRestSpotInputs();

        UpdateComicInputs();

        if (GameManager.Instance.CurrentState != GameState.Gameplay) return;
        
        MoveInput = inputActions.Player.Move.ReadValue<Vector2>();
        if (MoveInput != Vector2.zero)
        {
            LastNotNullMoveInput = MoveInput.normalized;
        }
        
        MousePosition = inputActions.Player.Look.ReadValue<Vector2>();
        RightStickInput = inputActions.Player.ControllerStickLook.ReadValue<Vector2>().normalized;

        

        if (inputActions.Player.Interact.WasPressedThisFrame())
        {
            InteractPressed?.Invoke();
        }
            

        if (inputActions.Player.Attack.WasPressedThisFrame())
        {
            AttackPressed?.Invoke();
        }
            

        if (inputActions.Player.SecondaryAttack.WasPressedThisFrame())
            SecondaryAttackPressed?.Invoke();

        if (inputActions.Player.Heal.WasPressedThisFrame())
        {
            Heal?.Invoke();
        }

        if (inputActions.Player.Evade.WasPressedThisFrame())
        {
            Dash?.Invoke();
        }

        
        UpdateFishingRodInput();
    }

    private void UpdateRestSpotInputs()
    {
        if (GameManager.Instance.CurrentState == GameState.RestSpot)
        {
            if (isBuyPressed)
            {
                BuyTimePressed += Time.deltaTime;
                BuyTimePressedChanged?.Invoke(BuyTimePressed);
            }
            else
            {
                BuyTimePressed = 0;
                BuyTimePressedChanged?.Invoke(BuyTimePressed);
            }

            if (inputActions.Menus.Confirm.WasPressedThisFrame())
            {
                isBuyPressed = true;
                BuyPressed?.Invoke();
            } else if (inputActions.Menus.Confirm.WasReleasedThisFrame())
            {
                isBuyPressed = false;
                BuyReleased?.Invoke();
            }

            if (inputActions.Menus.Confirm.WasPressedThisFrame())
            {
                OpenUpgradeMenuPressed?.Invoke();
            }

            if (inputActions.Menus.Back.WasPressedThisFrame())
            {
                CloseUpgradeMenuPressed?.Invoke();
                SavepointExitPressed?.Invoke();
            }

            if (inputActions.Menus.Expand.WasPressedThisFrame())
            {
                ToggleDescriptionPressed?.Invoke();
            }

            if (inputActions.Menus.MenuUp.WasPressedThisFrame())
            {
                YDirectionalInputPressed?.Invoke(1);
            }

            if (inputActions.Menus.MenuDown.WasPressedThisFrame())
            {
                YDirectionalInputPressed?.Invoke(-1);
            }
        }
    }

    private void UpdateFishingRodInput()
    {
        if (fishingRodPressed)
        {
            FishingRodTimePressed += Time.deltaTime;
        }
        else
        {
            FishingRodTimePressed = 0;
        }
        
        if ((controlScheme == ControlScheme.KeyboardMouse && inputActions.Player.UtilityAttack.WasPressedThisFrame())
            ||  (controlScheme != ControlScheme.KeyboardMouse && RightStickInput != Vector2.zero))
        {
            UtilityPressed?.Invoke();
            fishingRodPressed = true;
        }
        
        if ((controlScheme == ControlScheme.KeyboardMouse && inputActions.Player.UtilityAttack.WasReleasedThisFrame()) 
            || (controlScheme != ControlScheme.KeyboardMouse && RightStickInput == Vector2.zero) 
            && fishingRodPressed
            )
        {
            UtilityReleased?.Invoke();
            fishingRodPressed = false;
        }
    }

    private void UpdateComicInputs()
    {
        if (GameManager.Instance.CurrentState == GameState.Comic)
        {
            if (inputActions.InputScheme.EVERYFUCKINGBUTTON.WasPressedThisFrame())
            {
                ComicNext?.Invoke();
            }
        }
    }
    
    public InputActions GetInputActions()
    {
        return inputActions;
    }

    public ControlScheme GetControlScheme()
    {
        return controlScheme;
    }

    public void CallUpdate()
    {
        Update();
    }

    private Vector3 GetCameraRelativeDirection(Vector2 input)
    {
        if (!camera)
        {
            Debug.LogWarning("No camera assigned inside PlayerInputHandler in GetCameraRelativeDirection method");
            return Vector3.zero;
        }

        if (input.sqrMagnitude < 0.0001f)
        {
            return Vector3.zero;
        }
        
        Vector3 cameraForward = Vector3.ProjectOnPlane(camera.transform.forward, Vector3.up);
        Vector3 cameraRight = Vector3.ProjectOnPlane(camera.transform.right, Vector3.up);
        
        Vector3 direction = cameraRight * input.x + cameraForward * input.y;
        
        return direction;
    }
}