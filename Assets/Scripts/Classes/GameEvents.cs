using System;
using UnityEngine;
public static class GameEvents
{
    public static Action OnPlayerCaught;
    public static Action<Vector3> OnSoundEmitted;
    public static Action OnPlayerEscaped;
}
