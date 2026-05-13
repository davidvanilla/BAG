using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    private CinemachineCamera virtualCamera;
    private CinemachineOrbitalFollow cameraOrbitalFollow;
    private GameObject mobileUICanvas;
    [SerializeField] private int prologdDelaySeconds;
    private GameObject player;
    private Animator playerAnimator;
    private Player playerScript;
    private AudioSource audioSource;
    [SerializeField] private AudioClip prologClip;
    public bool isSkipped;
    private void Awake()
    {
        virtualCamera = FindFirstObjectByType<CinemachineCamera>();
        cameraOrbitalFollow = virtualCamera.GetComponent<CinemachineOrbitalFollow>();

        mobileUICanvas = GameObject.FindWithTag("MobileUI");
        player = GameObject.FindWithTag("Player");
        playerAnimator = player.GetComponentInChildren<Animator>();
        playerScript = player.GetComponent<Player>();
        audioSource = player.GetComponentInChildren<AudioSource>();


    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DoProlog();
      
    }

    private void DoProlog()
    {
        if (isSkipped)
        {
            return;
        }
        cameraOrbitalFollow.Radius = 15;
        mobileUICanvas.SetActive(false);
        playerScript.enabled = false;
        playerAnimator.SetBool("CircleWalking", true);
        StartCoroutine(ActivateCanvasAfterDelay(prologdDelaySeconds));
    }

    IEnumerator ActivateCanvasAfterDelay(float delaySeconds)
    {
        audioSource.clip = prologClip;
        audioSource.Play();
        yield return new WaitForSeconds(delaySeconds);
        mobileUICanvas.SetActive(true);

        playerAnimator.SetBool("CircleWalking", false);
        playerScript.enabled =true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
