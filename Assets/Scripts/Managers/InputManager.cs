using UnityEngine;

public class InputManager : MonoBehaviour
{
    #region InputManager单例
    private static InputManager instance;
    public static InputManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindObjectOfType<InputManager>();
                if (instance == null)
                {
                    GameObject obj = new GameObject("InputManager");
                    instance = obj.AddComponent<InputManager>();
                }
            }
            return instance;
        }
    }
    #endregion

    [Header("玩家移动相关")]
    public KeyCode moveForward = KeyCode.W;
    public KeyCode moveBackward = KeyCode.S;
    public KeyCode moveLeft = KeyCode.A;
    public KeyCode moveRight = KeyCode.D;
    public KeyCode jump = KeyCode.Space;
    public KeyCode sprint = KeyCode.LeftShift;
    public KeyCode sneak = KeyCode.LeftControl;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
            Destroy(gameObject);
    }

    void Start()
    {

    }

    void Update()
    {

    }

    public Vector3 GetMovementInput()
    {
        float horizontal = 0f;
        float vertical = 0f;

        if (Input.GetKey(moveForward)) horizontal += 1f;
        if (Input.GetKey(moveBackward)) horizontal -= 1f;
        if (Input.GetKey(moveLeft)) vertical += 1f;
        if (Input.GetKey(moveRight)) vertical -= 1f;

        return new Vector3(horizontal, 0f, vertical).normalized;
    }

}
