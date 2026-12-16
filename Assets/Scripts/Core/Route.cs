using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Represents a route composed of an ordered sequence of waypoints.
/// A vehicle can follow this route by reaching each waypoint
/// sequentially.
/// </summary>
[System.Serializable]
public class Route
{
    // --------------------------------------------------
    // WAYPOINTS
    // --------------------------------------------------

    // Stores the ordered list of waypoints composing the route.
    //
    // List<Waypoint> is a generic collection:
    // it stores objects of type Waypoint and allows the list
    // to grow or shrink dynamically.
    //
    // The order of the elements is important:
    // the vehicle is expected to reach waypoint 0 first,
    // then waypoint 1, and so on.
    //
    // [SerializeField] allows Unity to display and serialize
    // this private field in the Inspector.
    [SerializeField]
    private List<Waypoint> waypoints = new List<Waypoint>();


    // --------------------------------------------------
    // CONSTRUCTOR
    // --------------------------------------------------

    // Initializes a route with an optional list of waypoints.
    //
    // If no list is provided, an empty route is created.
    //
    // The constructor creates a copy of the provided list
    // to avoid sharing the same list instance with external code.
    public Route(List<Waypoint> waypoints = null)
    {
        this.waypoints = waypoints != null
            ? new List<Waypoint>(waypoints)
            : new List<Waypoint>();

        ValidateWaypoints();
    }


    // --------------------------------------------------
    // PROPERTIES
    // --------------------------------------------------

    // Returns the number of waypoints contained in the route.
    public int Count => waypoints.Count;


    // Indicates whether the route contains no waypoints.
    //
    // This property is useful to check whether a route
    // can be followed by a vehicle.
    public bool IsEmpty => waypoints.Count == 0;


    // --------------------------------------------------
    // METHODS
    // --------------------------------------------------

    /// <summary>
    /// Returns the waypoint at the specified index.
    /// </summary>
    /// <param name="index">
    /// The position of the waypoint in the list.
    /// </param>
    /// <returns>
    /// The waypoint at the specified index.
    /// </returns>
    public Waypoint GetWaypoint(int index)
    {
        // PRECONDITION:
        // The index must correspond to an existing waypoint.
        if (index < 0 || index >= waypoints.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }

        return waypoints[index];
    }


    /// <summary>
    /// Adds a new waypoint at the end of the route.
    /// </summary>
    /// <param name="waypoint">
    /// The waypoint to add.
    /// </param>
    public void AddWaypoint(Waypoint waypoint)
    {
        // PRECONDITION:
        // A null waypoint cannot be added to the route.
        if (waypoint == null)
        {
            throw new ArgumentNullException(nameof(waypoint));
        }

        waypoints.Add(waypoint);
    }


    /// <summary>
    /// Removes the waypoint at the specified index.
    /// </summary>
    /// <param name="index">
    /// The index of the waypoint to remove.
    /// </param>
    public void RemoveWaypoint(int index)
    {
        // PRECONDITION:
        // The index must correspond to an existing waypoint.
        if (index < 0 || index >= waypoints.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }

        waypoints.RemoveAt(index);
    }


    /// <summary>
    /// Checks whether the route contains at least one waypoint.
    /// </summary>
    /// <returns>
    /// True if the route contains at least one waypoint,
    /// otherwise false.
    /// </returns>
    public bool IsValid()
    {
        return waypoints.Count > 0;
    }


    // --------------------------------------------------
    // VALIDATION
    // --------------------------------------------------

    // Checks the validity of the waypoint list.
    //
    // This method is called by the constructor to ensure
    // that the initial list does not contain null elements.
    private void ValidateWaypoints()
    {
        for (int i = 0; i < waypoints.Count; i++)
        {
            if (waypoints[i] == null)
            {
                throw new ArgumentException(
                    $"Waypoint at index {i} cannot be null."
                );
            }
        }
    }
}
