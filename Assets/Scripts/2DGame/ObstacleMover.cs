using UnityEngine;

public class ObstacleMover : MonoBehaviour
{
    [SerializeField] private float destroyX = -14f;

    // Update is called once per frame
    void Update()
    {
        if (GameManager.Instance == null) return;
        if (GameManager.Instance.State != GameManager.PlayerState.Playing) return;

        float speed = GameManager.Instance.CurrentSpeed;
        transform.Translate(Vector3.left * speed * Time.deltaTime);

        if (transform.position.x < destroyX)
        {
            Destroy(gameObject);
        }
    }
}
