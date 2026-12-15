
using UnityEngine;

// [System.Serializable] tells Unity that this class can be serialized.
// This allows Unity to save and restore its values and display its fields
// in the Inspector when the class is used as a field in a MonoBehaviour.
[System.Serializable]
public class VehicleConfig
{
    // [Header] creates a visual section in the Unity Inspector.
    // It helps organize configuration parameters into logical groups.
    [Header("Movement")]

    // [Min(0f)] specifies that the value should not be negative
    // when modified through the Unity Inspector.
    // It does not replace runtime validation in C# code.

    // Maximum speed the vehicle can reach, expressed in meters per second (m/s).
    // The simulator should ensure that the vehicle's speed never exceeds this value.
    [Min(0f)]
    public float maxSpeed = 20f;

    // Maximum rate at which the vehicle's speed can increase.
    // Expressed in meters per second squared (m/s²).
    // For example, 2 m/s² means that speed increases by 2 m/s every second.
    [Min(0f)]
    public float acceleration = 2f;

    // Maximum rate at which the vehicle's speed can decrease.
    // Expressed in meters per second squared (m/s²).
    // This parameter determines how quickly the vehicle can slow down.
    [Min(0f)]
    public float deceleration = 4f;


    // A new visual section dedicated to turning parameters.
    [Header("Turning")]

    // Maximum angular velocity of the vehicle when turning.
    // Expressed in degrees per second (°/s).
    // For example, 90°/s means that the vehicle can rotate by 90 degrees in one second.
    [Min(0f)]
    public float turnSpeed = 90f;


    // A new visual section dedicated to the physical dimensions of the vehicle.
    [Header("Dimensions")]

    // Vehicle length, expressed in meters.
    // Can be used to represent the vehicle's dimensions in the 3D environment
    // or to calculate spatial constraints.
    [Min(0f)]
    public float length = 4f;

    // Vehicle width, expressed in meters.
    // Can be used for collision detection or spatial representation.
    [Min(0f)]
    public float width = 2f;

    // Vehicle height, expressed in meters.
    // Can be used to define the vehicle's 3D bounding volume.
    [Min(0f)]
    public float height = 1.5f;
}
