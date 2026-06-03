using UnityEngine;

public class particleManager : MonoBehaviour
{
    public ParticleSystem[] tumEfectler;
    private void Start()
    {
        tumEfectler = GetComponentsInChildren<ParticleSystem>();
    }

    public void EfectPlayFNC()
    {
        foreach( ParticleSystem efect in tumEfectler)
        {
            efect.Stop();
            efect.Play();
        }
    }

}
