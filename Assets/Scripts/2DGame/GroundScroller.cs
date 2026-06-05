using UnityEngine;

public class GroundScroller : MonoBehaviour
{
    [SerializeField] private Transform[] groundObjects;
    [SerializeField] private float groundWidth = 10f;

    private float _speed;

    public void SetSpeed(float speed) => _speed = speed;

    // Update is called once per frame
    void Update()
    {
        if (_speed < 0) return;
        if (GameManager.Instance == null) return;
        if (GameManager.Instance.State != GameManager.PlayerState.Playing) return;

        foreach (var g in groundObjects)
        {
            g.Translate(Vector3.left * _speed * Time.deltaTime);

            // 画面外に出たら右端に移動
            if (g.position.x <= -groundWidth -5f)
            {
                g.position += Vector3.right * groundWidth * groundObjects.Length;
            }
        }
    }
}
