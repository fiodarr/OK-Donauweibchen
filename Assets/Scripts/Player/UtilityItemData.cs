using System;
using UnityEngine;

//TODO: [TODO-3D-023] Replace `Collider2D lookupTriangleArea` with a 3D `Collider` (or remove `UtilityItemData` if confirmed unused).
// Why: `Collider2D` cannot represent a 3D hook selection volume or detect 3D `IHookable` colliders.
// Approach: Switch to `Collider` (e.g., convex cone/wedge `MeshCollider` trigger) if `UtilityItemData` is retained, or remove this class if
// `TargetChooseUtility` trigger children on `UtilityItem.prefab` have fully superseded it.
// Dependencies: UtilityItem, TargetChooseUtility, UtilityItem.prefab.
[Serializable]
public class UtilityItemData
{
    public enum TargetPriority
    {
        Default
    }
    
    public TargetPriority priority;
    public Collider2D lookupTriangleArea;
}
