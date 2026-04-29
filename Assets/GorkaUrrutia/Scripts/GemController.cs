using Unity.VisualScripting;
using UnityEngine;

public class GemController : MonoBehaviour
{
    [SerializeField]  AudioClip sound;
    private void OnTriggerEnter(Collider other)
    {
        AudioSource.PlayClipAtPoint(sound, transform.position);
        GameManager.instance.AddGem();
        Destroy(this.gameObject);
    }
}
