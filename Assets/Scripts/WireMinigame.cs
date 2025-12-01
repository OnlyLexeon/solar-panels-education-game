using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class WireMinigame : MonoBehaviour
{
    public GameObject minigameUI;
    public Transform leftContainer;
    public Transform rightContainer;

    public GameObject wireNodePrefab;
    public UILine wireLinePrefab;

    private List<WireNode> leftNodes = new List<WireNode>();
    private List<WireNode> rightNodes = new List<WireNode>();
    private List<UILine> spawnedLines = new List<UILine>();

    private WireNode activeNode;
    private UILine activeUILine;

    private int completedWires = 0;
    private int totalWires = 3;

    private Camera cam;

    public static WireMinigame instance;
    public SolarPanel currentlyFixing;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        cam = Camera.main;
    }

    public void StartMinigame(SolarPanel target)
    {
        currentlyFixing = target;

        minigameUI.SetActive(true);
        InitializeWires();
    }

    void InitializeWires()
    {
        CleanUI();

        leftNodes.Clear();
        rightNodes.Clear();
        completedWires = 0;

        List<string> wireIDs = new List<string> { "Red", "Blue", "Yellow" };
        Shuffle(wireIDs);

        foreach (string id in wireIDs)
        {
            var go = Instantiate(wireNodePrefab, leftContainer);
            var node = go.GetComponent<WireNode>();
            node.wireID = id;
            SetColor(node, id);
            leftNodes.Add(node);
        }

        Shuffle(wireIDs);

        foreach (string id in wireIDs)
        {
            var go = Instantiate(wireNodePrefab, rightContainer);
            var node = go.GetComponent<WireNode>();
            node.wireID = id;
            node.isRightSide = true;
            SetColor(node, id);
            rightNodes.Add(node);
        }
    }

    public void BeginDrag(WireNode node)
    {
        if (node.isConnected || node.isRightSide) return;

        activeNode = node;
        activeUILine = Instantiate(wireLinePrefab, minigameUI.transform);
        activeUILine.lineImage.color = node.wireImage.color;
        spawnedLines.Add(activeUILine);
    }

    public void DuringDrag()
    {
        if (activeUILine == null) return;

        Vector3 start = activeNode.transform.position;
        Vector3 end = Input.mousePosition;

        activeUILine.SetPoints(start, end);
    }

    public void EndDrag()
    {
        if (activeUILine == null) return;

        WireNode target = GetNodeUnderCursor(rightNodes);

        if (target != null && target.wireID == activeNode.wireID)
        {
            activeUILine.SetPoints(activeNode.transform.position, target.transform.position);
            activeNode.isConnected = true;
            target.isConnected = true;

            completedWires++;

            if (completedWires >= totalWires)
                WinMinigame();
        }
        else
        {
            Destroy(activeUILine.gameObject);
        }

        activeUILine = null;
        activeNode = null;
    }

    WireNode GetNodeUnderCursor(List<WireNode> nodes)
    {
        Vector2 mousePos = Input.mousePosition;

        foreach (var n in nodes)
        {
            if (Vector2.Distance(mousePos, n.transform.position) < 80f)
                return n;
        }

        return null;
    }

    void WinMinigame()
    {
        CleanUI();

        currentlyFixing.FixSolarPanelMaintanence();
        currentlyFixing = null;
        AudioManager.Instance.PlaySFX("levelUp");
        minigameUI.SetActive(false);

        PlayerStatsManager.Instance.AddWiresFixed();
    }

    public void CloseMinigame()
    {
        minigameUI.SetActive(false);

        CleanUI();

        currentlyFixing = null;
    }

    public void CleanUI()
    {
        foreach (Transform child in leftContainer)
            Destroy(child.gameObject);

        foreach (Transform child in rightContainer)
            Destroy(child.gameObject);

        foreach (var line in spawnedLines)
        {
            if (line != null)
                Destroy(line.gameObject);
        }
        spawnedLines.Clear();

        if (activeUILine)
            Destroy(activeUILine.gameObject);

        activeUILine = null;
    }

    void Shuffle(List<string> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int rand = Random.Range(i, list.Count);
            (list[i], list[rand]) = (list[rand], list[i]);
        }
    }

    void SetColor(WireNode node, string id)
    {
        switch (id)
        {
            case "Red": node.wireImage.color = Color.red; break;
            case "Blue": node.wireImage.color = Color.blue; break;
            case "Yellow": node.wireImage.color = Color.yellow; break;
        }
    }
}
