using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DogSoundTest : MonoBehaviour
{
    [SerializeField] AudioSource sours;
    [SerializeField] AudioClip laughSound, bushOutSound, bushInSound;
    private void CallSound()
    {
        sours.clip = laughSound;
        sours.Play();
    }

    private void BushOutSound()
    {
        sours.clip = bushOutSound;
        sours.Play();
    }

    private void BushInSound()
    {
        sours.clip = bushInSound;
        sours.Play();
    }
}
