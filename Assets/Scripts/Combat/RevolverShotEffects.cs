using System.Collections;
using UnityEngine;

public class RevolverShotEffects : MonoBehaviour
{
    [Header("Shot Visual")]
    [SerializeField] private Transform shootingPoint;
    [SerializeField] private Vector3 cameraOffset = new Vector3(0.35f, -0.3f, 0.65f);
    [SerializeField] private Color shotColor = new Color(1f, 0.8f, 0.35f, 1f);
    [SerializeField] private float shotWidth = 0.035f;
    [SerializeField] private float shotDuration = 0.08f;
    [SerializeField] private Material shotMaterial;

    [Header("Recoil")]
    [SerializeField] private float recoilAngle = 8f;
    [SerializeField] private float recoilReturnSpeed = 40f;

    private Quaternion startingRotation;
    private float currentRecoil;
    private LineRenderer shotLine;
    private Material generatedMaterial;
    private Coroutine hideShotRoutine;

    private void Awake()
    {
        startingRotation = transform.localRotation;

        GameObject lineObject = new GameObject("Revolver Shot Visual");
        lineObject.transform.SetParent(transform, false);
        shotLine = lineObject.AddComponent<LineRenderer>();
        shotLine.useWorldSpace = true;
        shotLine.positionCount = 2;
        shotLine.numCapVertices = 4;
        shotLine.enabled = false;

        if (shotMaterial == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null) shader = Shader.Find("Sprites/Default");

            if (shader != null)
            {
                generatedMaterial = new Material(shader);
                shotMaterial = generatedMaterial;
            }
        }

        if (shotMaterial != null)
        {
            shotLine.sharedMaterial = shotMaterial;
        }
    }

    private void Update()
    {
        currentRecoil = Mathf.MoveTowards(currentRecoil, 0f, recoilReturnSpeed * Time.deltaTime);
        ApplyRecoil();
    }

    public Vector3 GetShotStart(Camera playerCamera)
    {
        return shootingPoint != null
            ? shootingPoint.position
            : playerCamera.transform.TransformPoint(cameraOffset);
    }

    public void PlayShot(Vector3 start, Vector3 hitPoint)
    {
        currentRecoil = recoilAngle;
        ApplyRecoil();

        if (shotMaterial == null) return;

        if (generatedMaterial != null && generatedMaterial.HasProperty("_BaseColor"))
        {
            generatedMaterial.SetColor("_BaseColor", shotColor);
        }

        shotLine.startWidth = shotWidth;
        shotLine.endWidth = shotWidth * 0.3f;
        shotLine.startColor = shotColor;
        shotLine.endColor = shotColor;
        shotLine.SetPosition(0, start);
        shotLine.SetPosition(1, hitPoint);
        shotLine.enabled = true;

        if (hideShotRoutine != null) StopCoroutine(hideShotRoutine);
        hideShotRoutine = StartCoroutine(HideShot());
    }

    private void ApplyRecoil()
    {
        transform.localRotation = Quaternion.Euler(-currentRecoil, 0f, 0f) * startingRotation;
    }

    private IEnumerator HideShot()
    {
        yield return new WaitForSeconds(shotDuration);
        shotLine.enabled = false;
        hideShotRoutine = null;
    }

    private void OnDisable()
    {
        if (shotLine != null) shotLine.enabled = false;
        if (hideShotRoutine != null) StopCoroutine(hideShotRoutine);
        hideShotRoutine = null;
        transform.localRotation = startingRotation;
        currentRecoil = 0f;
    }

    private void OnDestroy()
    {
        if (generatedMaterial != null) Destroy(generatedMaterial);
    }
}
