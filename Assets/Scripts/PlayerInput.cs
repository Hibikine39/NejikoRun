using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    // プレイヤーの入力を受け取るスクリプト
    private InputAction jumpAction;
    private InputAction moveAction;
    // 左右のキーがどのくらい押されているかの値
    public Vector2 MoveKeyVector2 = Vector2.zero;

    public bool IsJumpActionTriggered => jumpAction.triggered;

    private void Start()
    {
        jumpAction = InputSystem.actions.FindAction("Jump");
        moveAction = InputSystem.actions.FindAction("Move");
    }

    // Update() -> 1f毎に処理を行う関数
    private void Update()
    {
        MoveKeyVector2 = moveAction.ReadValue<Vector2>();
    }
}
