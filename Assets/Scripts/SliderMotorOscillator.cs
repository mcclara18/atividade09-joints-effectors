using UnityEngine;

/// <summary>
/// Faz o SliderJoint2D oscilar continuamente entre seus limites inferior e superior,
/// simulando um elevador / pistão automático.
/// </summary>
[RequireComponent(typeof(SliderJoint2D))]
public class SliderMotorOscillator : MonoBehaviour
{
    public float motorSpeed = 2.4f;
    public float maxMotorForce = 1000f;
    public float edgeMargin = 0.12f;

    private SliderJoint2D slider;
    private float flipCooldown;

    private void Awake()
    {
        slider = GetComponent<SliderJoint2D>();
    }

    private void Start()
    {
        JointMotor2D motor = slider.motor;
        motor.motorSpeed = motorSpeed;
        motor.maxMotorTorque = maxMotorForce;
        slider.motor = motor;
        slider.useMotor = true;
    }

    private void FixedUpdate()
    {
        if (!slider.useLimits) return;

        if (flipCooldown > 0f)
        {
            flipCooldown -= Time.fixedDeltaTime;
            return;
        }

        float pos = slider.jointTranslation;
        JointTranslationLimits2D limits = slider.limits;

        if (pos >= limits.max - edgeMargin || pos <= limits.min + edgeMargin)
        {
            JointMotor2D motor = slider.motor;
            motor.motorSpeed = -motor.motorSpeed;
            motor.maxMotorTorque = maxMotorForce;
            slider.motor = motor;
            flipCooldown = 0.35f;
        }
    }
}
