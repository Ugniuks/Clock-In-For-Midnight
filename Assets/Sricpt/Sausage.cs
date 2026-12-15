using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class Sausage : MonoBehaviour
{
    public enum State { Raw, Cooked }
    public State state = State.Raw;

    [SerializeField] float cookTime = 8f;
    [SerializeField] Renderer rend;
    [SerializeField] Material rawMat, cookedMat;

    XRGrabInteractable grab;
    float cookProgress;
    bool onStove;

    [SerializeField] private AudioClip cookSound;
    [SerializeField, Range(0f, 1f)] private float volume = 1f;
    AudioSource audioSource;


    void Awake()
    {
        rend = GetComponent<Renderer>();
        grab = GetComponent<XRGrabInteractable>();

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = cookSound;
        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f;  
        audioSource.volume = volume;
    }
    public void SetOnStove(bool value)
    {
        onStove = value;

        if (state == State.Cooked) return;

        if (onStove)
        {
            if (!audioSource.isPlaying) audioSource.Play();
        }
        else
        {
            audioSource.Stop();
        }
    }
    void Update()
    {
        if (!onStove || state == State.Cooked) return;

        cookProgress += Time.deltaTime;

        if (cookProgress >= cookTime)
        {
            state = State.Cooked;
            rend.material = cookedMat;
            audioSource.Stop();

            grab.interactionLayers = grab.interactionLayers.value | InteractionLayerMask.GetMask("HotDogSocket");
        }
    }

}
