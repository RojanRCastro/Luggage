using UnityEngine;
using System.Collections;

/// <summary>
/// Controls luggage movement through conveyors,
/// free paths, teleporters and goals.
/// </summary>
public class Luggage : MonoBehaviour
{
    private Vector2Int moveDirection;

    public float moveSpeed = 3f;
    public LuggageColor luggageColor;

    private ConveyorTile currentTile;
    private ConveyorTile targetTile;
    private GoalTile targetGoal;
    private bool movingToGoal;

    private Coroutine pathCoroutine;
    private bool isFollowingPath;

    private bool justTeleported;

    private SpriteRenderer spriteRenderer;

    /// <summary>
    /// Sets luggage color when spawned.
    /// </summary>
    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        spriteRenderer.color = luggageColor switch
        {
            LuggageColor.Red => Color.red,
            LuggageColor.Yellow => Color.yellow,
            LuggageColor.Purple => new Color(0.6f, 0f, 1f),
            _ => Color.white
        };
    }

    /// <summary>
    /// Handles luggage movement every frame.
    /// </summary>
    private void Update()
    {
        if (movingToGoal)
        {
            if (targetGoal == null)
            {
                movingToGoal = false;
                return;
            }

            transform.position = Vector3.MoveTowards(
                transform.position,
                targetGoal.transform.position,
                moveSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, targetGoal.transform.position) < 0.01f)
            {
                movingToGoal = false;

                if (targetGoal.goalColor == luggageColor)
                {
                    GameManager.Instance.LuggageDelivered();
                    Destroy(gameObject);
                }
                else
                {
                    GameManager.Instance.GameOver();
                }
            }

            return;
        }

        if (isFollowingPath)
            return;

        if (targetTile == null)
        {
            TryFindNextTile();
            return;
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetTile.transform.position,
            moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetTile.transform.position) < 0.01f)
        {
            currentTile = targetTile;
            targetTile = null;
            TryFindNextTile();
        }
    }

    /// <summary>
    /// Finds the next destination tile
    /// based on the current conveyor direction.
    /// </summary>
    private void TryFindNextTile()
    {
        if (justTeleported)
        {
            justTeleported = false;

            if (currentTile != null)
                targetTile = currentTile;

            return;
        }

        if (currentTile == null)
            return;

        moveDirection = currentTile.GetDirectionVector();

        ConveyorTile next = currentTile.GetNextTile();

        if (next != null)
        {
            targetTile = next;
            return;
        }

        Vector2Int nextPos = currentTile.gridPos + currentTile.GetDirectionVector();

        FreePathTile path = GridManager.Instance.GetFreePath(nextPos);
        if (path != null)
        {
            if (pathCoroutine != null)
                StopCoroutine(pathCoroutine);

            isFollowingPath = true;
            pathCoroutine = StartCoroutine(MoveThroughPath(path));
            return;
        }

        TeleporterTile teleporter = GridManager.Instance.GetTeleporter(nextPos);
        if (teleporter != null)
        {
            Teleport(teleporter);
            return;
        }

        GoalTile goal = GridManager.Instance.GetGoal(nextPos);
        if (goal != null)
        {
            targetGoal = goal;
            movingToGoal = true;
            return;
        }
    }

    /// <summary>
    /// Starts movement from the spawn conveyor.
    /// </summary>
    public void StartMoving(ConveyorTile startTile)
    {
        currentTile = startTile;
        transform.position = startTile.transform.position;
        targetTile = null;
        targetGoal = null;

        TryFindNextTile();
    }

    /// <summary>
    /// Teleports luggage to the linked teleporter
    /// and places it on the exit conveyor.
    /// </summary>
    private void Teleport(TeleporterTile teleporter)
    {
        if (teleporter == null ||
            teleporter.linkedTeleporter == null)
            return;

        TeleporterTile destination =
            teleporter.linkedTeleporter;

        transform.position =
            destination.transform.position;

        ConveyorTile exitConveyor =
            destination.GetExitConveyor();

        if (exitConveyor != null)
        {
            currentTile = exitConveyor;
            targetTile = null;
            justTeleported = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Hit: " + other.name);

        BlockerTile blocker =
            other.GetComponent<BlockerTile>();

        if (blocker == null)
            return;

        if (blocker.IsOpen)
            return;

        moveDirection = -moveDirection;

        targetTile = null;

        TryFindNextTile();
    }

    /// <summary>
    /// Moves luggage through FreePath tiles
    /// until a conveyor, goal or dead end is reached.
    /// </summary>
    private IEnumerator MoveThroughPath(FreePathTile startPath)
    {
        Vector2Int currentPos = startPath.gridPos;

        while (true)
        {
            Vector3 targetPosition = startPath.transform.position;

            while (Vector3.Distance(transform.position, targetPosition) > 0.01f)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    targetPosition,
                    moveSpeed * Time.deltaTime);

                yield return null;
            }

            transform.position = targetPosition;

            Vector2Int nextPos = currentPos + moveDirection;

            ConveyorTile conveyor = GridManager.Instance.GetTile(nextPos);

            if (conveyor != null)
            {
                while (
                    Vector3.Distance(
                    transform.position,
                    conveyor.transform.position) > 0.01f)
                {
                    transform.position =
                        Vector3.MoveTowards(
                            transform.position,
                            conveyor.transform.position,
                            moveSpeed * Time.deltaTime);

                    yield return null;
                }

                transform.position =
                    conveyor.transform.position;

                currentTile = conveyor;
                targetTile = null;

                isFollowingPath = false;
                pathCoroutine = null;
                yield break;
            }

            GoalTile goal = GridManager.Instance.GetGoal(nextPos);
            if (goal != null)
            {
                targetGoal = goal;
                movingToGoal = true;

                isFollowingPath = false;
                pathCoroutine = null;
                yield break;
            }

            FreePathTile nextPath = GridManager.Instance.GetFreePath(nextPos);
            if (nextPath == null)
            {
                Debug.Log("Path ended");
                isFollowingPath = false;
                pathCoroutine = null;
                yield break;
            }

            currentPos = nextPath.gridPos;
            startPath = nextPath;
        }
    }
}


