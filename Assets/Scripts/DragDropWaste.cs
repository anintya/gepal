using UnityEngine;

[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(WasteItem))]
public class DragDropWaste : MonoBehaviour
{
    private Camera mainCamera;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;

    private Vector3 startPosition;
    private Vector3 dragOffset;

    private bool isDragging;
    private int originalSortingOrder;

    private WasteItem wasteItem;

    private void Awake()
    {
        mainCamera = Camera.main;
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        wasteItem = GetComponent<WasteItem>();

        if (spriteRenderer != null)
            originalSortingOrder = spriteRenderer.sortingOrder;
    }

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        // Jika game tiba-tiba di-pause atau selesai saat sampah sedang di-drag, batalkan drag
        if (isDragging && IsInteractionLocked())
        {
            CancelDrag();
        }
    }

    private bool IsInteractionLocked()
    {
        // Terkunci jika game sedang di-pause (Time.timeScale == 0) atau game sudah selesai
        if (Time.timeScale <= 0f)
            return true;

        if (GameManager.instance != null && GameManager.instance.gameSelesai)
            return true;

        return false;
    }

    private void CancelDrag()
    {
        isDragging = false;

        if (GameManager.instance != null)
        {
            GameManager.instance.SelesaiSentuhSampah();
        }

        if (spriteRenderer != null)
            spriteRenderer.sortingOrder = originalSortingOrder;

        ReturnToStart();
    }

    private void OnMouseDown()
    {
        // JIKA GAME SEDANG PAUSE ATAU SUDAH SELESAI, sampah tidak bisa diambil/diklik!
        if (IsInteractionLocked())
            return;

        if (mainCamera == null) return;

        Vector3 pointerWorld = GetPointerWorldPosition();
        dragOffset = transform.position - pointerWorld;
        isDragging = true;

        if (GameManager.instance != null)
        {
            GameManager.instance.MulaiSentuhSampah();
        }

        if (spriteRenderer != null)
            spriteRenderer.sortingOrder = 100;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }
    }

    private void OnMouseDrag()
    {
        // JIKA GAME SEDANG PAUSE ATAU SUDAH SELESAI, sampah tidak bisa digeser!
        if (IsInteractionLocked())
        {
            if (isDragging)
                CancelDrag();
            return;
        }

        if (!isDragging || mainCamera == null) return;

        transform.position = GetPointerWorldPosition() + dragOffset;
    }

    private void OnMouseUp()
    {
        // JIKA GAME SEDANG PAUSE ATAU SUDAH SELESAI, sampah tidak bisa dimasukkan ke tong sampah!
        if (IsInteractionLocked())
        {
            if (isDragging)
                CancelDrag();
            return;
        }

        if (!isDragging) return;

        isDragging = false;

        if (GameManager.instance != null)
        {
            GameManager.instance.SelesaiSentuhSampah();
        }

        if (spriteRenderer != null)
            spriteRenderer.sortingOrder = originalSortingOrder;

        if (rb != null)
            rb.simulated = true;

        Vector3 dropPosition = GetPointerWorldPosition();
        Collider2D[] hitColliders = Physics2D.OverlapPointAll(dropPosition);

        WasteBin targetBin = null;

        foreach (Collider2D hit in hitColliders)
        {
            if (hit == null) continue;

            targetBin = hit.GetComponent<WasteBin>();
            if (targetBin == null)
                targetBin = hit.GetComponentInParent<WasteBin>();

            if (targetBin != null) break;
        }

        if (targetBin == null)
        {
            ReturnToStart();
            return;
        }

        // JIKA MASUK TONG YANG BENAR (+10 Skor & Ekspresi Hore)
        if (targetBin.Accepts(wasteItem))
        {
            if (GameManager.instance != null)
            {
                GameManager.instance.TambahSkor(10);
                GameManager.instance.TampilkanEkspresiHore();
            }

            Destroy(gameObject);
        }
        // JIKA SALAH MASUK TONG (-10 Skor, -1 Nyawa, & Ekspresi Nangis)
        else
        {
            if (GameManager.instance != null)
            {
                GameManager.instance.KurangiSkor(10);
                GameManager.instance.KurangNyawa();
                GameManager.instance.TampilkanEkspresiNangis();
            }

            ReturnToStart();
        }
    }

    private Vector3 GetPointerWorldPosition()
    {
        Vector3 pointerPosition = Input.mousePosition;
        pointerPosition.z = Mathf.Abs(mainCamera.transform.position.z);
        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(pointerPosition);
        worldPosition.z = transform.position.z;
        return worldPosition;
    }

    private void ReturnToStart()
    {
        transform.position = startPosition;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = true;
        }
    }
}