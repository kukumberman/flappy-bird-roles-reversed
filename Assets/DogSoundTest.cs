using UnityEngine;

public class DogSoundTest : MonoBehaviour
{
    [SerializeField]
    private Animator _animator;

    [SerializeField]
    private AudioSource sours;

    [SerializeField]
    private AudioClip laughSound,
        bushOutSound,
        bushInSound;

#if UNITY_EDITOR
    [EasyButtons.Button]
#endif
    public void Play()
    {
        _animator.SetTrigger("standUp");
    }

    private void CallSound()
    {
        sours.PlayOneShot(laughSound);
    }

    private void BushOutSound()
    {
        sours.PlayOneShot(bushOutSound);
    }

    private void BushInSound()
    {
        sours.PlayOneShot(bushInSound);
    }
}
