using UnityEngine;

//TODO: [TODO-3D-040] Migrate `KickTrajectoryVisual` from 2D `SpriteRenderer` markers and `Physics2D.Raycast` to 3D XZ ground raycasting and 3D ground markers/line visuals.
// Why: Beyond the existing disabled early-return bug (`offset by 90 fkng degree`), `Physics2D.Raycast` cannot detect 3D `obstacleLayers`, `Vector2` positions
// strip world `.z` to `0f`, and upright 2D `SpriteRenderer` circles appear edge-on or clip into 3D ground meshes.
// Approach: Change `Draw` signature to `Draw(Vector3 origin, Vector3 direction, float maxDistance)` on the horizontal XZ plane, cast `Physics.Raycast` slightly
// above floor height against 3D `obstacleLayers` (`Layers.Walls | Layers.Enemy`), and render trajectory markers using ground-parallel 3D quads/meshes
// (`Quaternion.Euler(90f, 0f, 0f)` lifted `+0.05f` above ground Y), URP `DecalProjector`s, or a flat 3D `LineRenderer`, then remove the `return;` guard.
// Dependencies: BaseEnemy.TryDrawKickTrajectory, PlayerCombat.UpdateNearestEnemy, KickTrajectoryVisual.prefab, TrajectoryCircleVisual.prefab, TrajectoryImpactVisual.prefab.
public class KickTrajectoryVisual : MonoBehaviour
{
    [SerializeField] private SpriteRenderer circlePrefab;
    [SerializeField] private SpriteRenderer impactPrefab;

    [SerializeField] private float circleSpacing = 0.25f;
    [SerializeField] private int maxCircles = 30;
    [SerializeField] private float startSize = 0.18f;
    [SerializeField] private float endSize = 0.06f;
    [SerializeField] private float impactSize = 0.3f;

    [SerializeField] private LayerMask obstacleLayers;

    private SpriteRenderer[] circles;
    private SpriteRenderer impactCircle;

    private void Awake()
    {
        circles = new SpriteRenderer[maxCircles];

        for (int i = 0; i < maxCircles; i++)
        {
            circles[i] = Instantiate(circlePrefab, transform);
            circles[i].gameObject.SetActive(false);
        }

        impactCircle = Instantiate(impactPrefab, transform);
        impactCircle.gameObject.SetActive(false);
    }

    public void Draw(Vector2 origin, Vector2 direction, float maxDistance)
    {
        return; //TODO: investigate offset by 90 fkng degree
        direction.Normalize();

        RaycastHit2D hit = Physics2D.Raycast(
            origin,
            direction,
            maxDistance,
            obstacleLayers
        );

        bool blocked = hit.collider != null;

        float drawDistance = blocked ? hit.distance : maxDistance;

        int visibleCircles = Mathf.Min(
            Mathf.FloorToInt(drawDistance / circleSpacing),
            maxCircles
        );

        for (int i = 0; i < maxCircles; i++)
        {
            if (i >= visibleCircles)
            {
                circles[i].gameObject.SetActive(false);
                continue;
            }

            float t = (float)i / Mathf.Max(visibleCircles - 1, 1);

            float currentDistance = (i + 1) * circleSpacing;
            float size = Mathf.Lerp(startSize, endSize, t);

            circles[i].transform.position =
                origin + direction * currentDistance;

            circles[i].transform.localScale = Vector3.one * size;
            circles[i].gameObject.SetActive(true);
        }

        impactCircle.gameObject.SetActive(blocked);

        if (blocked)
        {
            impactCircle.transform.position = hit.point;
            impactCircle.transform.localScale = Vector3.one * impactSize;
        }
    }

    public void Hide()
    {
        foreach (SpriteRenderer circle in circles)
            circle.gameObject.SetActive(false);

        impactCircle.gameObject.SetActive(false);
    }
}