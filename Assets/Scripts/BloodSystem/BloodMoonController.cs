using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class BloodMoonController : MonoBehaviour
{

    [SerializeField] private CanvasGroup FaintBloodMoonCanvasGroup;
    [SerializeField] private RectMask2D BloodMoonGlowMask;
    PlayerController pc;
    private bool bloodMoonFullTest = false;

    Vector4 maskPaddingVector = new Vector4(
        0f,
        0f,
        0f,
        316f); // top

    // Update is called once per frame
    void Update()
    {
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "BossTestScene")
            return;

        if (Input.GetKeyDown(KeyCode.Alpha9) || Input.GetKeyDown(KeyCode.Keypad9))
        {
            bloodMoonFullTest = !bloodMoonFullTest;

            if (bloodMoonFullTest)
            {
                BloodMoonGlowMask.padding = Vector4.zero;
                FaintBloodMoonCanvasGroup.alpha = 1.0f;
                pc.SetMoonLightIntensityTest(2.5f);
            }
          
                UpdateBloodMoon();
            

            Debug.Log("DEV: Force Full Blood Moon = " + bloodMoonFullTest);
        }
    }

    public void Initialize()
    {

        BloodMoonGlowMask.padding = maskPaddingVector;
        FaintBloodMoonCanvasGroup.alpha = 0f;
        pc = FindAnyObjectByType<PlayerController>();
        BloodSystem.Instance.OnBloodCollected += UpdateBloodMoon;
    }

    private void UpdateBloodMoon()
    {

        float total = BloodSystem.Instance.TotalBloodCollected;
        float quotaFirst = BloodSystem.Instance.BloodMoonVisibleQuota;


        float FaintMoonAlpha =
            (BloodSystem.Instance.TotalBloodCollected / BloodSystem.Instance.BloodMoonVisibleQuota)
        *0.5f; // for normalizing the alpha to 0.5f;

        FaintBloodMoonCanvasGroup.alpha =
            Mathf.Lerp(0f, 0.5f, FaintMoonAlpha);

        if (total <= quotaFirst) return;

        float quotaSecond = BloodSystem.Instance.BloodMoonFullQuota;

        float paddingMod = bloodMoonFullTest
        ? 1f
        : BloodSystem.Instance.TotalBloodCollected / BloodSystem.Instance.BloodMoonFullQuota;
        if (bloodMoonFullTest) pc.SetMoonLightIntensityTest(2.5f);
        paddingMod = Mathf.Min(1.0f, paddingMod);
        
        BloodMoonGlowMask.padding =
        new Vector4(
            0f,
            0f,
            0f,
            (316f - 316f * paddingMod));

        
    }


}
