using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


public class GameManager : MonoBehaviour
{
    public SpawnerManager spawner;
    public BoardManager board;
    private ShapeManager aktifSekil;
    public ScoreManager scoreManager;
    public TakipShapeManager takipShape;
    [Header("Sayaçlar")]
    [Range(0.02f, 1f)]
    [SerializeField] private float asagiInmeSuresi = .5f;
    private float asagiInmeSayac;
    private float asagiInmeLevelSayac;

    [Range(0.02f, 1f)]
    [SerializeField] float sagSolTusaBasmaSuresi = 0.25f;
    private float sagSolTusaBasmaSayac;

    [Range(0.02f, 1f)]
    [SerializeField] float sagSolDonmeSuresi = 0.25f;
    private float sagSolDonmeSayac;

    [Range(0.02f, 1f)]
    [SerializeField] float asagiTusaBasmaSuresi = 0.25f;
    private float asagiTusaBasmaSayac;

    public bool gameOver = false;
    public bool saatYonuMu=true;

    public IconAcKapaManager rotateIcon;

    public GameObject gameOverPanel;

    //private TakipShapeManager takipShape;

    private ShapeManager eldekiSekil;

    public Image eldekiSekilImg;

    private bool eldekiDegistirilebilirMi=true;

    //private void Awake()
    //{
    //    takipShape = GameObject.FindFirstObjectByType<TakipShapeManager>();

    //}

    //private void Start()
    //{
    //    OyunaBaslaFNC();
    //}
    public void OyunaBaslaFNC()
    {

        if (spawner)
        {
            spawner.HepesiniNullYapFNC();

            if (aktifSekil == null)
            {

                aktifSekil = spawner.SekilOlusturFNC();
                Debug.Log("Aktif þekil: " + (aktifSekil ? "Var" : "Yok"));

                if (aktifSekil == null)
                {

                    Debug.LogError("Aktif þekil oluþturulamadý!");  // Þekil oluþturulamadýysa hata mesajý
                    return;
                }
                aktifSekil.transform.position = VectoruIntYapFNC(aktifSekil.transform.position);
            }

            if(eldekiSekil==null)
            {
                eldekiSekil = spawner.EldekiShapeOlusturFNC();

                if(eldekiSekil.name == aktifSekil.name)
                {
                    Destroy(eldekiSekil.gameObject);
                    eldekiSekil = spawner.EldekiShapeOlusturFNC();

                    eldekiSekilImg.sprite = eldekiSekil.shapeSekil;
                    eldekiSekil.gameObject.SetActive(false);
                }
                else
                {
                    eldekiSekilImg.sprite = eldekiSekil.shapeSekil;
                    eldekiSekil.gameObject.SetActive(false);
                }

            }


        }
        if (gameOverPanel)
        {
            gameOverPanel.SetActive(false);
        }

        asagiInmeLevelSayac = asagiInmeSuresi;
  

    }
    private void Update()
    {
        if (!board || !spawner || !aktifSekil || gameOver||!scoreManager)
        {
            return;
        }

        GirisKontrolFNC();



    }

    private void LateUpdate()
    {
        if (!board || !spawner || !aktifSekil || gameOver || !scoreManager||!takipShape)
        {
            return;
        }
        if (takipShape)
        {
            takipShape.TakipShapeOlusturFNC(aktifSekil, board);
        }
    }

    void GirisKontrolFNC()
    {
        if ((Input.GetKey("right") && Time.time > sagSolTusaBasmaSayac) || Input.GetKeyDown("right"))
        {
            aktifSekil.SagaHareketFNC();
            sagSolTusaBasmaSayac = Time.time + sagSolTusaBasmaSuresi;

            if (!board.GecerliPozisyondaMÝ(aktifSekil))
            {
                SoundManager.instance.SesEfektiCikar(3);
                aktifSekil.SolaHareketFNC();
            }

            else
            {
                SoundManager.instance.SesEfektiCikar(0);

            }


        }

        else if ((Input.GetKey("left") && Time.time > sagSolTusaBasmaSayac) || Input.GetKeyDown("left"))
        {
            aktifSekil.SolaHareketFNC();
            sagSolTusaBasmaSayac = Time.time + sagSolTusaBasmaSuresi;

            if (!board.GecerliPozisyondaMÝ(aktifSekil))
            {
                SoundManager.instance.SesEfektiCikar(3);
                aktifSekil.SagaHareketFNC();
            }
            else
            {
                SoundManager.instance.SesEfektiCikar(0);

            }




        }
        else if ((Input.GetKeyDown("up") && Time.time > sagSolDonmeSayac))
        {
            aktifSekil.SagaDonFNC();
            sagSolDonmeSayac = Time.time + sagSolDonmeSuresi;

            if (!board.GecerliPozisyondaMÝ(aktifSekil))
            {
                SoundManager.instance.SesEfektiCikar(3);
                aktifSekil.SolaHareketFNC();
            }
            else
            {
                saatYonuMu = !saatYonuMu;

                if (rotateIcon)
                {
                    rotateIcon.IconAcKapatFNC(saatYonuMu);
                }
                SoundManager.instance.SesEfektiCikar(0);

            }


        }
        else if (((Input.GetKey("down") && Time.time > asagiTusaBasmaSayac)) || Time.time > asagiInmeSayac)
        {
            asagiInmeSayac = Time.time + asagiInmeLevelSayac;
            asagiTusaBasmaSayac = Time.time + asagiTusaBasmaSuresi;

            if (aktifSekil)
            {


                aktifSekil.AsagiHareketFNC();

                if (!board.GecerliPozisyondaMÝ(aktifSekil))
                {

                    if (board.DisariTastiMiFNC(aktifSekil))
                    {
                        aktifSekil.YukarýHareketFNC();
                        gameOver = true;
                        if (gameOverPanel)
                        {
                            gameOverPanel.SetActive(true);
                            SoundManager.instance.SesEfektiCikar(6);

                        }
                        SoundManager.instance.SesEfektiCikar(5);

                    }
                    else
                    {
                        YerlestirFNC();
                    }
                }

            }
        }




        //else
        //{

        //    Debug.LogError("Aktif þekil null!");  // Eðer aktifSekil null ise, hata mesajý
        //}






    }

    private void YerlestirFNC()
    {
        sagSolTusaBasmaSayac = Time.time;
        asagiTusaBasmaSayac = Time.time;
        sagSolDonmeSayac = Time.time;

        aktifSekil.YukarýHareketFNC();
        board.SekliIzgaraIcineAlFNC(aktifSekil);
        SoundManager.instance.SesEfektiCikar(2);

        eldekiDegistirilebilirMi = true;

        if (spawner)
        {
            aktifSekil = spawner.SekilOlusturFNC();

            eldekiSekil = spawner.EldekiShapeOlusturFNC();

            if (eldekiSekil.name == aktifSekil.name)
            {
                Destroy(eldekiSekil.gameObject);
                eldekiSekil = spawner.EldekiShapeOlusturFNC();

                eldekiSekilImg.sprite = eldekiSekil.shapeSekil;
                eldekiSekil.gameObject.SetActive(false);
            }
            else
            {
                eldekiSekilImg.sprite = eldekiSekil.shapeSekil;
                eldekiSekil.gameObject.SetActive(false);
            }
        }

        if (takipShape)
        {
            takipShape.ResetFNC();
        }



        board.TumSatirlariTemizleFNC();

        if (board.tamamlananSatir>0) 
        {

            scoreManager.SatirSkoru(board.tamamlananSatir);

            if (scoreManager.levelGecildiMi)
            {
                SoundManager.instance.SesEfektiCikar(7);
                asagiInmeLevelSayac = asagiInmeSuresi - Mathf.Clamp(((float)scoreManager.level - 1) * 0.1f,0.05f,1f);

            }
            else
            {
                if (board.tamamlananSatir > 1)
                {
                    SoundManager.instance.VocalSesiCikar();
                }

            }


           
            SoundManager.instance.SesEfektiCikar(1);
        }
    }

    Vector2 VectoruIntYapFNC(Vector2 vector)
    {
        return new Vector2(Mathf.Round(vector.x), Mathf.Round(vector.y));
    }
    public void RotationIconYonuFNC()
    {
        saatYonuMu = !saatYonuMu;

        aktifSekil.SaatYonundeDonsunFNC(saatYonuMu);

        if (!board.GecerliPozisyondaMÝ(aktifSekil)) 
        {
            aktifSekil.SaatYonundeDonsunFNC(!saatYonuMu);
            SoundManager.instance.SesEfektiCikar(0);


        }

        else
        {
            if (rotateIcon)
            {
                rotateIcon.IconAcKapatFNC(saatYonuMu);
            }
            SoundManager.instance.SesEfektiCikar(3);


        }
    }

    public void EldekiSekliDegistirFNC()
    {

        if (eldekiDegistirilebilirMi)
        {
            eldekiDegistirilebilirMi = false;

            aktifSekil.gameObject.SetActive(false);
            eldekiSekil.gameObject.SetActive(true);

            eldekiSekil.transform.position = aktifSekil.transform.position;

            aktifSekil=eldekiSekil;
        }

        if (takipShape)
        {

            takipShape.ResetFNC();

        }

    }

}