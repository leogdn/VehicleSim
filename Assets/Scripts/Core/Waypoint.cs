
using UnityEngine;

/// <summary>
/// Represents a waypoint in the 3D environment.
/// A waypoint defines a position that the vehicle must reach
/// when following a route.
/// </summary>
[System.Serializable]
public class Waypoint
{
    // --------------------------------------------------
    // POSITION
    // --------------------------------------------------

    // The position of the waypoint in the 3D world.
    //
    // Vector3 is a Unity structure (struct) representing
    // a three-dimensional vector with three components:
    // X, Y and Z.
    //
    // In Unity:
    // - X represents the horizontal axis.
    // - Y represents the vertical axis.
    // - Z represents the depth axis.
    //
    // A waypoint at (10, 0, 20) is located 10 units
    // along X and 20 units along Z, at ground level.
    //
    // [SerializeField] allows Unity to serialize and display
    // this private field in the Inspector.
    [SerializeField]
    private Vector3 position;


    // --------------------------------------------------
    // WAYPOINT PARAMETERS
    // --------------------------------------------------

    // Defines the distance from the waypoint at which
    // the vehicle is considered to have reached it.
    //
    // Expressed in Unity world units (typically meters).
    //
    // For example, with a value of 2:
    // the vehicle reaches the waypoint when its distance
    // from the waypoint is less than or equal to 2 units.
    //
    // [Min(0f)] prevents negative values through the Inspector.
    [SerializeField]
    [Min(0f)]
    private float arrivalRadius = 2f;


    // --------------------------------------------------
    // CONSTRUCTOR
    // --------------------------------------------------

    // Constructor used to create a waypoint programmatically.
    //
    // The position parameter defines the waypoint's location.
    // The arrivalRadius parameter defines its arrival tolerance.
    //
    // Optional parameters (= 2f) allow the constructor to be
    // called without explicitly specifying an arrival radius.
    public Waypoint(Vector3 position, float arrivalRadius = 2f)
    {
        // PRECONDITION:
        // The arrival radius must not be negative.
        if (arrivalRadius < 0f)
        {
            throw new System.ArgumentOutOfRangeException(
                nameof(arrivalRadius),
                "Arrival radius cannot be negative."
            );
        }

        this.position = position;
        this.arrivalRadius = arrivalRadius;
    }


    // --------------------------------------------------
    // PROPERTIES
    // --------------------------------------------------

    // Provides read-only access to the waypoint position.
    //
    // Other classes can retrieve the position using:
    // waypoint.Position
    //
    // However, they cannot modify it directly.
    public Vector3 Position => position;


    // Provides read-only access to the arrival radius.
    public float ArrivalRadius => arrivalRadius;


    // --------------------------------------------------
    // METHODS
    // --------------------------------------------------

    /// <summary>
    /// Calculates the distance between the waypoint
    /// and a given position in the 3D environment.
    /// </summary>
    /// <param name="currentPosition">
    /// The position from which the distance is calculated.
    /// </param>
    /// <returns>
    /// The Euclidean distance between both positions.
    /// </returns>
    public float GetDistance(Vector3 currentPosition)
    {
        return Vector3.Distance(currentPosition, position);
    }


    /// <summary>
    /// Determines whether a given position is close enough
    /// to the waypoint to be considered as having reached it.
    /// </summary>
    /// <param name="currentPosition">
    /// The current position of the vehicle.
    /// </param>
    /// <returns>
    /// True if the vehicle is within the arrival radius,
    /// otherwise false.
    /// </returns>
    public bool IsReached(Vector3 currentPosition)
    {
        return GetDistance(currentPosition) <= arrivalRadius;
    }
}
