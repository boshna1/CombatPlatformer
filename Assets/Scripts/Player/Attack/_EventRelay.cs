using UnityEngine;
using UnityEngine.VFX;

public class _EventRelay : MonoBehaviour
{
    _PlayerBaseClass pbc;
    [SerializeField] VisualEffect fx;

    private void Start()
    {
        pbc = GetComponentInParent<_PlayerBaseClass>();
    }
    public void Relay()
    {
        pbc.EnableAttack();
    }

    public void PlayFX()
    {
        fx.Play();
    }
}
