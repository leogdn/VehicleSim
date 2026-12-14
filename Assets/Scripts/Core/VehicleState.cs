
using UnityEngine;

/// <summary>
/// Représente l'état actuel d'un véhicule dans la simulation.
///
/// Cette classe stocke les informations nécessaires pour connaître
/// la position, la vitesse et l'orientation du véhicule.
/// Elle ne calcule pas elle-même son déplacement.
/// </summary>
public class VehicleState
{
    // --------------------------------------------------
    // PROPRIÉTÉS
    // --------------------------------------------------

    /// <summary>
    /// Position actuelle du véhicule dans l'espace 3D.
    ///
    /// Vector3 représente un vecteur à trois coordonnées :
    /// X : axe horizontal
    /// Y : axe vertical
    /// Z : profondeur
    ///
    /// La position est exprimée dans le repère du monde Unity.
    /// </summary>
    public Vector3 Position { get; set; }


    /// <summary>
    /// Vitesse actuelle du véhicule.
    ///
    /// Exprimée en unités Unity par seconde.
    /// Par convention, elle doit être positive ou nulle.
    /// </summary>
    public float Speed { get; set; }


    /// <summary>
    /// Orientation horizontale du véhicule.
    ///
    /// Exprimée en degrés autour de l'axe vertical Y.
    /// Convention utilisée :
    /// 0 degré   : direction +Z
    /// 90 degrés : direction +X
    /// 180 degrés : direction -Z
    /// </summary>
    public float Heading { get; set; }


    // --------------------------------------------------
    // CONSTRUCTEUR
    // --------------------------------------------------

    /// <summary>
    /// Initialise un véhicule dans son état initial.
    ///
    /// Par défaut :
    /// - Position à l'origine (0, 0, 0)
    /// - Vitesse nulle
    /// - Orientation à 0 degré
    /// </summary>
    public VehicleState()
    {
        Position = Vector3.zero;
        Speed = 0f;
        Heading = 0f;
    }
}
