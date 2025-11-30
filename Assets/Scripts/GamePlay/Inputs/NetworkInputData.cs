using Fusion;
using UnityEngine;

public enum InputButtons
{
    Attack
}

public struct NetworkInputData : INetworkInput
{
    public NetworkButtons Buttons;
    public Vector2 Direction;
    public Vector2 LookDelta;
    
}
