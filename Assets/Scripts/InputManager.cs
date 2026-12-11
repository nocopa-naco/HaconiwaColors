using UnityEngine;

public class InputManager : MonoBehaviour
{
    // どこからでもアクセスできるようにする（簡易的なシングルトン例）
    public static InputManager Instance { get; private set; }

    // 自動生成されたC#クラスのインスタンスを公開
    public InputSystem_Actions Actions { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // インスタンス生成
        Actions = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        // 入力を有効化
        Actions?.Enable();
    }

    private void OnDisable()
    {
        // 入力を無効化
        Actions?.Disable();
    }

    private void OnDestroy()
    {
        // メモリリーク防止のため破棄
        Actions?.Dispose();
    }
}
