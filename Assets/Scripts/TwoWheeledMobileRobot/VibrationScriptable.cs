using UnityEngine;

[CreateAssetMenu(fileName = "VibrationController", menuName = "ScriptableObjects/VibrationController", order = 1)]
public class VibrationScriptable : ScriptableObject
{
    public float intensity = 0.5f;
    public float duration = 1f;
}
