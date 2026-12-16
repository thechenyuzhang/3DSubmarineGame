using UnityEngine;

// Use the original one degree per frame at 60 fps as the default speed.
public class rotate_X : MonoBehaviour {
    [SerializeField] private float degreesPerSecond = 60f;

    void Update() {
        transform.Rotate(degreesPerSecond * Time.deltaTime, 0f, 0f);
    }
}
