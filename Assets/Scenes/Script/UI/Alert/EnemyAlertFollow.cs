using UnityEngine;

public class EnemyAlertFollow : MonoBehaviour
{
 public Transform target_;
 [SerializeField] float yOffSet;


    private void Update()
    {
        if (target_ != null)
        {
            Vector3 followPos = target_.position + Vector3.up * yOffSet;
            transform.position = followPos;
            transform.forward = Camera.main.transform.forward;
        }
    }


}
