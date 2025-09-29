using UnityEditor.Search;
using UnityEngine;
using UnityEngine.InputSystem;

public class LanderVisuals : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private ParticleSystem leftParticleSystem;
    [SerializeField] private ParticleSystem middleParticleSystem;
    [SerializeField] private ParticleSystem rightParticleSystem;

    // Update is called once per frame
    void Update()
    {
        // if (Keyboard.current.upArrowKey.isPressed)
        // {
        //     gameObject.SetActive(true);
        // }
    }
}
