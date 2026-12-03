using UnityEngine;

public class CameraMove : MonoBehaviour
{
    // ねじこのTransform情報
    [SerializeField]
    private Transform playerTransform;
    // Cameraの画角の保存
    private Vector3 cameraSetPosition;

    void Start()
    {
        // 自身のカメラの位置情報を代入
        cameraSetPosition = this.transform.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        // ねじこのZ情報を自分の座標に加える
        // Vector3(X = ねじこのXと同じ,Y = 自分のカメラの高さ,Z = ねじこのZ座標 + cameraSetPosition.z)
        this.transform.localPosition = new Vector3( this.transform.localPosition.x,
                                                    this.transform.localPosition.y,
                                                    playerTransform.localPosition.z + cameraSetPosition.z);
    }
}
