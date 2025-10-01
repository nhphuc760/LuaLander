using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
public class Lander : MonoBehaviour
{
    public static Lander Ins { get; private set; }
    public float FuelAmount { get => fuelAmount;  }

    [SerializeField] Rigidbody2D m_rb;
    const float GRAVITY_NORMAL = 0.7f;
    public event EventHandler OnUpForce;
    public event EventHandler OnLeftForce;
    public event EventHandler OnRightForce;
    public event EventHandler OnBeforeForce;
    public event EventHandler<OnCoinPickupEventArgs> OnCoinPickup;
    public event EventHandler<OnLandedEventArgs> OnLanded;
    public event EventHandler<OnStateChangedEventArgs> OnStateChanged;
    public event EventHandler OnFuelPickup;
    public class OnStateChangedEventArgs : EventArgs
    {
        public State State;
        public OnStateChangedEventArgs(State state) { State = state; }
    }
    public class OnLandedEventArgs
    {
        public LandingType type;
        public int score;
        public float dotVector;
        public float landingSpeed;
        public int scoreMultiplier;
        public OnLandedEventArgs(LandingType type, int score, float dotVector, float landingSpeed, int scoreMultiplier)
        {
            this.type = type;
            this.score = score;
            this.dotVector = dotVector;
            this.landingSpeed = landingSpeed;
            this.scoreMultiplier = scoreMultiplier;
        }
    }
    public class OnCoinPickupEventArgs : EventArgs
    {
        
        public int price;
        
        
    }
    public enum LandingType
    {
        Success,
        WrongLanding,
        TooSteepAngle,
        TooFastLanding
    }

    public enum State
    {
        WaitingToStart,
        Normal,
        GameOver
    }
    [SerializeField] float fuelAmountMax = 10f;
    [SerializeField] float fuelAmount;
    State state;

    private void Awake()
    {
        if(Ins == null)
        {
            Ins = this;
        }
        else
        {
            Destroy(gameObject);
        }
        if (m_rb == null)
        {
            m_rb = GetComponent<Rigidbody2D>();
        }
        state = State.WaitingToStart;
    }

    private void Start()
    {
        fuelAmount = fuelAmountMax;
        m_rb.gravityScale = 0f;
    }
    private void Update()
    {
       
       
        
    }
    private void FixedUpdate()
    {
        OnBeforeForce?.Invoke(this, EventArgs.Empty);

        switch (state)
        {
            default:
            case State.WaitingToStart:
                if (GameInput.Ins.IsUpActionPress() ||GameInput.Ins.IsLeftActionPress() || GameInput.Ins.IsRightActionPress() || GameInput.Ins.GetInputJoystickNormalized() != Vector2.zero)
                {
                    ConsumpFuel();
                    m_rb.gravityScale = GRAVITY_NORMAL;
                    SetState(State.Normal);
                }
                break;
            case State.Normal:
                if (fuelAmount <= 0)
                {
                    //No fuel
                    return;
                }

                if (GameInput.Ins.IsUpActionPress() || GameInput.Ins.IsLeftActionPress() || GameInput.Ins.IsRightActionPress() || GameInput.Ins.GetInputJoystickNormalized() != Vector2.zero)
                {
                    ConsumpFuel();
                }

                float gamepadDeadzone = .2f;
                    if (Keyboard.current.wKey.isPressed || GameInput.Ins.GetInputJoystickNormalized().y > gamepadDeadzone)
                {
                    OnUpForce?.Invoke(this, EventArgs.Empty);
                    float force = 700f;
                    m_rb.AddForce(transform.up * force * Time.deltaTime);
                }

                if (Keyboard.current.aKey.isPressed || GameInput.Ins.GetInputJoystickNormalized().x < -gamepadDeadzone)
                {
                    OnLeftForce?.Invoke(this, EventArgs.Empty);
                    float turnSpeed = 100f;
                    m_rb.AddTorque(turnSpeed * Time.deltaTime);
                    //m_rb.AddTorque();
                }
                if (Keyboard.current.dKey.isPressed || GameInput.Ins.GetInputJoystickNormalized().x > gamepadDeadzone)
                {
                    OnRightForce?.Invoke(this, EventArgs.Empty);
                    float turnSpeed = -100f;
                    m_rb.AddTorque(turnSpeed * Time.deltaTime);
                }
                if(GameInput.Ins.GetInputJoystickNormalized() != Vector2.zero)
                {
                    
                }
                break;
            case State.GameOver:
                
                break;

        }

        
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
       
        if (!collision.gameObject.TryGetComponent<LandingPad>(out LandingPad landing))
        {
            OnLanded?.Invoke(this, new OnLandedEventArgs(LandingType.WrongLanding, 0,0, 0, 0));
            SetState(State.GameOver);
            return;
        }
        float softLandingMagnitude = 4f;
        float dotVector = Vector2.Dot(Vector2.up, transform.up);
        float minDot = .90f;
        float relativeVelocity = collision.relativeVelocity.magnitude;
        if ( relativeVelocity > softLandingMagnitude)
        {
            OnLanded?.Invoke(this, new OnLandedEventArgs(LandingType.TooFastLanding, 0, dotVector, relativeVelocity, landing.ScoreMultiplier));
            SetState(State.GameOver);
            return;
        }
        if (dotVector < minDot)
        {
            OnLanded?.Invoke(this, new OnLandedEventArgs(LandingType.TooSteepAngle, 0, dotVector, relativeVelocity, landing.ScoreMultiplier));
            SetState(State.GameOver);
            return;
        }
        
        

        float maxScoreLandingAngle = 100f;
        float scoreDotVectorMultiplier = 10f;
        float landingAngleScore = maxScoreLandingAngle - Mathf.Abs(dotVector - 1f) * scoreDotVectorMultiplier * maxScoreLandingAngle;
        float maxScoreLandingSpeed = 100f;
        float  landingSpeedScore =( softLandingMagnitude - relativeVelocity) * maxScoreLandingSpeed;
        int score = Mathf.RoundToInt( (landingAngleScore + landingSpeedScore) * landing.ScoreMultiplier);
       
        OnLanded?.Invoke(this, new OnLandedEventArgs(LandingType.Success, score, dotVector, relativeVelocity, landing.ScoreMultiplier));
    }
    void ConsumpFuel()
    {
        float fuelConsumption = 1f;
        fuelAmount -= fuelConsumption * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<FuelPickup>(out FuelPickup fuel))
        {
            fuelAmount += fuel.FuelAmout;
            fuelAmount = Mathf.Min(fuelAmount, fuelAmountMax);
            OnFuelPickup?.Invoke(this, EventArgs.Empty);
            fuel.DestroySelf();
        }
        if (collision.gameObject.TryGetComponent<CoinPickup>(out CoinPickup coin))
        {
            OnCoinPickup?.Invoke(this, new OnCoinPickupEventArgs{ price = coin.Price});
            coin.DestroySelf();
        }
    }

    public float GetSpeedX()
    {
        return m_rb.velocity.x;
    }

    public float GetSpeedY()
    {
        return m_rb.velocity.y;
    }
    public float GetFuelAmountNormalize()
    {
        return fuelAmount / fuelAmountMax;
    }
    void SetState(State state)
    {
        this.state = state;
        OnStateChanged?.Invoke(this, new OnStateChangedEventArgs(state));
    }
}
