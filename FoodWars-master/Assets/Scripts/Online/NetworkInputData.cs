using Fusion;
using UnityEngine;

public struct NetworkInputData : INetworkInput
{
    public Vector2 Move;
    public NetworkButtons Buttons;
}

public enum InputButtons
{
    Jump,
    Attack,
    Drop
}