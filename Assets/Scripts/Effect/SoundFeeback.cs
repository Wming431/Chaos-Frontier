using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundFeeback : MonoBehaviour
{
    [SerializeField]
    private AudioClip clickSound, PlaceSound, removeSound, wrongPlacementSound, cancel;
    [SerializeField]
    private AudioSource audioSource;
    public void PlaySound(SoundType soundType)
    {
        switch (soundType)
        {
            case SoundType.Click:
                audioSource.PlayOneShot(clickSound);
                break;
            case SoundType.Place:
                audioSource.PlayOneShot(PlaceSound);
                break;
            case SoundType.Remove:
                audioSource.PlayOneShot(removeSound);
                break;
            case SoundType.WrongPlacement:
                audioSource.PlayOneShot(wrongPlacementSound);
                break;
            case SoundType.Cancel:
                audioSource.PlayOneShot(cancel);
                break;
            default:
                break;
        }
    }
}
public enum SoundType
{
    Click,
    Place,
    Remove,
    WrongPlacement,
    Cancel
}