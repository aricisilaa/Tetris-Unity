using System.Collections;
using UnityEngine;
using UnityEngine.UI;


public class ShapeManager : MonoBehaviour
{
    [SerializeField] private bool donebilirmi = true;

    public Sprite shapeSekil;
    public void SolaHareketFNC()
    {
        transform.Translate(Vector3.left, Space.World);
    }
    public void SagaHareketFNC()
    {
        transform.Translate(Vector3.right, Space.World);
    }
    public void AsagiHareketFNC()
    {
        print("Þekil aþaðýya hareket ediyor...");
        transform.Translate(Vector3.down, Space.World);
    }
    public void YukarýHareketFNC()
    {
        transform.Translate(Vector3.up, Space.World);
    }
    public void SagaDonFNC()
    {
        if (donebilirmi)
        {
            transform.Rotate(0, 0, -90);
        }
    }
    public void SolaDonFNC()
    {
        if (donebilirmi)
        {
            transform.Rotate(0, 0, 90);
        }
    }


    public void SaatYonundeDonsunFNC(bool saatYonuMu)
    {
        if (saatYonuMu)
        {
            SagaDonFNC();
        }
        else
        {
            SolaDonFNC();
        }
    }
}