#define IDLEANIM
using System;
using System.Collections;
using System.Collections.Generic;
using SinexProgs.Helpers;
using UnityEngine;
using TMPro;
using UnityEngine.UIElements;
using UnityEngine.Events;
using static UnityEngine.ParticleSystem;

public class ColumnData : MonoBehaviour
{
    public enum LoadSelectionMode { Set, Add, Subtract, Intersect }
    
    public CellData cellData;
    public Renderer columnRenderer;
    public TextMeshPro heightText;
    [Space]
    public GameObject stairs1Prefab;
    public GameObject stairs2Prefab;
    public GameObject jumpPadPrefab;
    public GameObject meleePrefab;
    public GameObject projectilePrefab;
    public GameObject hideousPrefab;

    private MaterialPropertyBlock propertyBlock;
    private Transform cTransform;

    private Transform heightTextTransform;

    private Renderer stairs1Renderer;
    private Renderer stairs2Renderer;
    private Renderer meleeRenderer;
    private Renderer meleeBoundsRenderer;
    private Renderer projectileRenderer;
    private Renderer projectileBoundsRenderer;
    private Renderer hideousRenderer;
    private Renderer hideousBoundsRenderer;
    private Renderer jumpPadRenderer;
    private Renderer jumpPadGlowRenderer;
    private Renderer jumpPadBoundsRenderer;
    //private ParticleSystem jumpPadParticle;
    private ParticleSystemRenderer jumpPadParticleRenderer;
    private LightColorer jumpPadLight;
    //private Gradient jumpPadParticleOrigGradient;

    private static UnityAction synchronizeAll;

    private static UnityAction onSaveSelection;
    private static UnityAction<LoadSelectionMode> onLoadSelection;

    void Start()
    {
        propertyBlock = new MaterialPropertyBlock();
        cTransform = transform;
        columnRenderer.SetPropertyBlock(propertyBlock);
        heightTextTransform = heightText.transform;
        SettingsManager.onSettingsLoaded.AddListener(UpdateColors);
        ViewportUI.instance.onModeChanged += UpdateHeightText;

        stairs1Renderer = stairs1Prefab.GetComponentInChildren<Renderer>();
        stairs2Renderer = stairs2Prefab.GetComponentInChildren<Renderer>();
        var tempRenderers = meleePrefab.GetComponentsInChildren<Renderer>();
        meleeRenderer = tempRenderers[0];
        meleeBoundsRenderer = tempRenderers[1];
        tempRenderers = projectilePrefab.GetComponentsInChildren<Renderer>();
        projectileRenderer = tempRenderers[0];
        projectileBoundsRenderer = tempRenderers[1];
        tempRenderers = hideousPrefab.GetComponentsInChildren<Renderer>();
        hideousRenderer = tempRenderers[0];
        hideousBoundsRenderer = tempRenderers[1];
        tempRenderers = jumpPadPrefab.GetComponentsInChildren<MeshRenderer>();
        jumpPadRenderer = tempRenderers[0];
        jumpPadGlowRenderer = tempRenderers[1];
        jumpPadParticleRenderer = jumpPadPrefab.GetComponentInChildren<ParticleSystemRenderer>();
        jumpPadBoundsRenderer = tempRenderers[2];
        tempRenderers = null;
        jumpPadLight = jumpPadPrefab.GetComponentInChildren<LightColorer>();
        /*(jumpPadRenderer = jumpPadPrefab.GetComponentInChildren<Renderer>();
        jumpPadParticle = jumpPadPrefab.GetComponentInChildren<ParticleSystem>();
        jumpPadParticleOrigGradient = jumpPadParticle.colorOverLifetime.color.gradient;
        if (hoveredParticleGradient == null)
        {
            hoveredParticleGradient = Instantiate<Gradient>(jumpPadParticleOrigGradient);
            selectedParticleGradient = new Gradient();
            selectedParticleGradient.SetKeys(jumpPadParticleOrigGradient.colorKeys, jumpPadParticleOrigGradient.alphaKeys);
            negSelectedParticleGradient = new Gradient();
            negSelectedParticleGradient.SetKeys(jumpPadParticleOrigGradient.colorKeys, jumpPadParticleOrigGradient.alphaKeys);
        }*/

        onSaveSelection += SaveThisSelection;
        onLoadSelection += LoadThisSelection;
        
        ViewportUI.instance.onDragSelChanged += OnDragChanged;
        ViewportUI.instance.onDragSelValidate += OnDragValidate;
        ViewportUI.instance.onDragSelEnded += OnDragEnd;
        synchronizeAll += Synchronize;
        Synchronize();
        //UpdateColors();
    }

    void OnDestroy()
    {
        SettingsManager.onSettingsLoaded.RemoveListener(UpdateColors);
        ViewportUI.instance.onModeChanged -= UpdateHeightText;
        ViewportUI.instance.onDragSelChanged -= OnDragChanged;
        ViewportUI.instance.onDragSelValidate -= OnDragValidate;
        ViewportUI.instance.onDragSelEnded -= OnDragEnd;
        synchronizeAll -= Synchronize;
    }

#if IDLEANIM
    bool prevOpened = true;
    const string spreadWord = "CYBERGRINDBUILDR";
#endif
    void Update()
    {
#if IDLEANIM
        bool opened = SessionManager.instance.patternOpened;
        if (!opened)
        {
            cTransform.position = GetRandPos();
        }
        if (opened != prevOpened)
        {
            prevOpened = opened;
            if (!opened)
            {
                var position = cTransform.position;
                int index = Mathf.RoundToInt(position.x);
                int shift = Mathf.RoundToInt(position.z);
                int actualIndex = (index + shift) % spreadWord.Length;
                heightText.text = spreadWord[actualIndex].ToString();
            }
        }
        Vector3 GetRandPos()
        {
            Vector3 pos = cTransform.position;
            float step1PosMult = 0.25f;
            float height = Mathf.PerlinNoise(pos.x * step1PosMult + (Time.time * 0.25f), pos.z * step1PosMult + Mathf.PerlinNoise(Time.time * 0.25f, 16f)) * 10f - 5f;
            pos.y = height / 2f;
            return pos;
        }
#endif
        bool showGhosted = hovered && SettingsManager.values.editorMode == EditorMode.Prefab;
        if (showGhosted != prevShowGhosted)
        {
            prevShowGhosted = showGhosted;
            propertyBlock.SetFloat(isGhostingProperty, showGhosted ? 1f : 0f);
            UpdatePropertyBlock();
            SetPrefab(GetPrefabToShow(showGhosted));
        }
    }
    bool prevShowGhosted = false;

    void LateUpdate()
    {
        //should i even say that this sucks fucking ass?
        //i tried to do it with shaders, but it just looked awful and was unoptimized in general
        heightTextTransform.rotation = Camera3DController.flatRotation;
    }

    public void Synchronize()
    {
        int height = cellData.GetHeight();
        UpdateHeightText();
        Vector3 pos = transform.position;
        pos.y = height / 2f;
        cTransform.position = pos;
        SetPrefab(GetPrefabToShow());
    }

    CellPrefab GetPrefabToShow()
    {
        if (hovered && SettingsManager.values.editorMode == EditorMode.Prefab)
            return SettingsManager.values.selectedPrefab;
        if (fakePrefab)
            return fakePrefabVal;
        return cellData.prefab;
    }
    CellPrefab GetPrefabToShow(bool ghosted)
    {
        if (ghosted)
            return SettingsManager.values.selectedPrefab;
        if (fakePrefab)
            return fakePrefabVal;
        return cellData.prefab;
    }

    int realX, realY;
    public void SetXYPos(int x, int y)
    {
        realX = x; realY = y;
    }
    public Vector2Int GetPos()
    {
        return new Vector2Int(realX, realY);
    }
    public int GetPosComp(int component)
    {
        switch (component)
        {
            case 0: return realX;
            case 1: return realY;
        }

        return -1;
    }

    void UpdateHeightText() => UpdateHeightText(SettingsManager.values.editorMode);
    void UpdateHeightText(EditorMode mode)
    {
        switch (mode)
        {
            case EditorMode.Height:
                heightText.text = cellData.GetHeight().ToString();
                break;
            case EditorMode.Prefab:
                heightText.text = ((char)GetPrefabToShowNoGhost()).ToString();
                break;
        }
        CellPrefab GetPrefabToShowNoGhost()
        {
            if (fakePrefab)
                return fakePrefabVal;
            return cellData.prefab;
        }
    }

    void SetPrefab(CellPrefab prefab)
    {
        if (prefab != CellPrefab.Stairs)
        {
            stairs1Prefab.SetActive(false);
            stairs2Prefab.SetActive(false);
        }
        else
        {
            PlaceStairs();
        }
        jumpPadPrefab.SetActive(prefab == CellPrefab.JumpPad);
        meleePrefab.SetActive(prefab == CellPrefab.Melee);
        projectilePrefab.SetActive(prefab == CellPrefab.Projectile);
        hideousPrefab.SetActive(prefab == CellPrefab.Hideous);

        Vector3 textPos = new Vector3(0, 0.0125f, 0);
        switch (prefab)
        {
            case CellPrefab.Melee:
                break;
            case CellPrefab.Projectile:
                break;
            case CellPrefab.JumpPad:
                if (SettingsManager.settings.showPrefabMesh)
                    textPos = new Vector3(0, 0.25f, 0);
                break;
            case CellPrefab.Stairs:
                if (stairs1Prefab.activeSelf)
                    textPos = new Vector3(0, 0.0125f + stairs1Prefab.transform.localScale.y / 2f, 0);
                break;
            case CellPrefab.Hideous:
                break;
        }
        heightTextTransform.localPosition = textPos;
    }

    void PlaceStairs()
    {
        SessionManager session = SessionManager.instance;
        int myX = cellData.x;
        int myY = cellData.y;
        CellData[] cellDatas = new CellData[4];
        int[] heights = new int[4];
        if (myY < 15)
            cellDatas[0] = (session.currentPattern[myX, myY + 1]);
        if (myY > 0)
            cellDatas[1] = (session.currentPattern[myX, myY - 1]);
        if (myX > 0)
            cellDatas[2] = (session.currentPattern[myX - 1, myY]);
        if (myX < 15)
            cellDatas[3] = (session.currentPattern[myX + 1, myY]);

        for (int i = 0; i < 4; i++)
        {
            if (cellDatas[i] != null)
                heights[i] = GetRelativeHeight(cellDatas[i]);
        }

        if ((heights[0] + heights[1] + heights[2] + heights[3]) == 0) { Fail(); return; }
        (int, int) stairsFacing = GetStairsFacing();
        SetStairsTransform(0, stairsFacing.Item1);
        SetStairsTransform(1, stairsFacing.Item2);
        return; // just to be safe

        // Local Funcs (man, i fucking love them)
        int GetRelativeHeight(CellData cell)
        {
            int height = cell.height - cellData.height;
            if (height < 0) return 0;
            if (height > 2) return 0;
            return height;
        }
        void Fail() { stairs1Prefab.SetActive(false); stairs2Prefab.SetActive(false); }
        (int, int) GetStairsFacing()
        {
            int Oppos(int i)
            {
                if (i < 2) return 1 - i;
                if (i >= 2) return 5 - i;
                return -1;
            }
            int Neigh(int i)
            {
                return 3 - i;
            }
            for (int i = 0; i < 4; i++)
            {
                if (heights[i] > 0)
                {
                    int neigh = Neigh(i);
                    int oneigh = Oppos(neigh);
                    int oppos = Oppos(i);

                    if (heights[oppos] == 0 && heights[neigh] == 0 && heights[oneigh] == 0) return (i, -1);
                    if (heights[oppos] > 0)
                    {
                        if (heights[neigh] > 0 && heights[oneigh] == 0) return (neigh, -1);
                        else if (heights[oneigh] > 0 && heights[neigh] == 0) return (oneigh, -1);
                        else return (-1, -1);
                    }
                    else
                    {
                        int selNeigh = -1;
                        if (heights[neigh] > 0 && heights[oneigh] == 0) selNeigh = neigh;
                        else if (heights[oneigh] > 0 && heights[neigh] == 0) selNeigh = oneigh;
                        if (selNeigh > -1)
                        {
                            int h1 = heights[i];
                            int h2 = heights[selNeigh];
                            if (h1 == h2)
                            {
                                return (i, selNeigh);
                            }
                            else
                            {
                                if (h1 < h2) return (i, -1);
                                else return (selNeigh, -1);
                            }
                        }
                    }
                }
            }
            return (-1, -1);
        }
        void SetStairsTransform(int stairs, int facing)
        {
            GameObject curStairs = stairs == 0 ? stairs1Prefab : stairs2Prefab;
            if (facing == -1) { curStairs.SetActive(false); return; }
            curStairs.SetActive(true);
            Transform curStairsT = curStairs.transform;
            Vector3 forward = Vector3.zero;
            forward.x = cellDatas[facing].x - myX;
            forward.z = myY - cellDatas[facing].y;
            curStairsT.forward = forward;
            curStairsT.localScale = new Vector3(1, heights[facing], 1);
        }
    }

    public bool CleanupUnusedStairs()
    {
        if (cellData.prefab != CellPrefab.Stairs) return false;
        PlaceStairs();
        if (!stairs1Prefab.activeSelf && !stairs2Prefab.activeSelf)
        {
            //cellData.prefab = CellPrefab.None;
            ApplyChange(CellChange.PrefabChange(CellPrefab.None));
            return true;
        }
        else return false;
    }
    public static void SynchronizeAll()
    {
        synchronizeAll.Invoke();
    }

    static int isHoveredProperty = Shader.PropertyToID("_Hovered");
    static int isSelectedProperty = Shader.PropertyToID("_Selected");
    static int isNegSelectedProperty = Shader.PropertyToID("_NegSelected");
    static int isGhostingProperty = Shader.PropertyToID("_Ghosting");

    bool fakeSelected = false;
    bool fakeSelectionVal = true;
    static bool allFakeSelectedSelected = true;
    bool selected = false;
    bool hovered = false;
    bool savedSelection = false;
    public static bool HasSavedSelection = false;

    bool fakePrefab = false;
    CellPrefab fakePrefabVal = CellPrefab.None;
    
    int prevHeight;
    bool heightModified;
    CellPrefab prevPrefab;
    bool prefabModified;
    bool prevSelected;
    bool selectedModified;
    bool subscribedToUndoRecord = false;
    static bool anySubscribedToUndoRecord = false;

    bool subscribedToChanges = false;

    public static int AmountOfSubscribedForChanges { get; private set; }
    public static ColumnData FirstSelected { get; private set; }
    public static ColumnData HoveredColumn { get; private set; }

    public void UserHovered() { hovered = true; HoveredColumn = this; propertyBlock.SetFloat(isHoveredProperty, 1f); UpdatePropertyBlock(); UpdateTextColor(); }
    public void UserUnhovered() { hovered = false; if (HoveredColumn == this) HoveredColumn = null; propertyBlock.SetFloat(isHoveredProperty, 0f); UpdatePropertyBlock(); UpdateTextColor(); }
    public void ToggleSelectedIf(bool predicate) { if (predicate) ToggleSelected(); }
    public void ToggleSelectedIfHeight(int height) { if (cellData.height == height) ToggleSelected(); }
    public void ToggleSelected(bool recordChange = true)
    {
        selected = !selected;

        if (selected && FirstSelected == null)
            FirstSelected = this;
        else if (!selected && FirstSelected == this)
            FirstSelected = null;

        propertyBlock.SetFloat(isSelectedProperty, (selected ^ (fakeSelected && selected != fakeSelectionVal)) ? 1f : 0f);
        //propertyBlock.SetFloat(isSelectedProperty, (selected) ? 1f : 0f);
        SelectedChanged(recordChange);
    }
    void SelectedChanged(bool actuallyChanged = true)
    {
        UpdatePropertyBlock();
        UpdateTextColor();
        if (selected)
        {
            if (!subscribedToChanges)
            {
                SessionManager.instance.cellChangeAction += ApplyChange;
                AmountOfSubscribedForChanges++;
            }
            subscribedToChanges = true;
        }
        else
        {
            if (subscribedToChanges)
            {
                SessionManager.instance.cellChangeAction -= ApplyChange;
                AmountOfSubscribedForChanges--;
            }
            subscribedToChanges = false;
        }
        if (actuallyChanged && !selectedModified && SettingsManager.settings.undoRecordSelectionChanges)
        {
            prevSelected = !selected;
            selectedModified = true;
            if (!subscribedToUndoRecord)
                UndoSystem.onUndoRecord += RecordUndoData;
            subscribedToUndoRecord = true;
            anySubscribedToUndoRecord = true;
        }
    }
    
    void SaveThisSelection() => savedSelection = selected;
    void LoadThisSelection(LoadSelectionMode mode)
    {
        switch (mode)
        {
            case LoadSelectionMode.Set:
                SetSelected(savedSelection);
                break;
            case LoadSelectionMode.Add:
                if (savedSelection) SetSelectedOn();
                break;
            case LoadSelectionMode.Subtract:
                if (savedSelection) SetSelectedOff();
                break;
            case LoadSelectionMode.Intersect:
                if (!savedSelection) SetSelectedOff();
                break;
        }
    }
    public static void SaveSelection()
    {
        HasSavedSelection = true;
        onSaveSelection?.Invoke();
    }
    public static void LoadSelection(LoadSelectionMode mode) => onLoadSelection?.Invoke(mode);
    
    public void SetSelectedOn()
    {
        if (selected) return;
        ToggleSelected();
    }
    public void SetSelectedOff()
    {
        if (!selected) return;
        ToggleSelected();
    }
    public void SetSelected(bool value, bool isUndoAction = false)
    {
        if (value == selected) return;
        ToggleSelected(!isUndoAction);
    }
    public bool GetSelected() => selected;
    public void FloodFillSelect(ref ColumnData[,] columns, int height, bool select)
    {
        if (cellData.height != height || selected == select) return;
        int x = realX;
        int y = realY;
        ToggleSelected();
        //print($"{x}, {y} = {transform.position}");
        if (x > 0) columns[x - 1, y].FloodFillSelect(ref columns, height, select);
        if (x < 15) columns[x + 1, y].FloodFillSelect(ref columns, height, select);
        if (y > 0) columns[x, y - 1].FloodFillSelect(ref columns, height, select);
        if (y < 15) columns[x, y + 1].FloodFillSelect(ref columns, height, select);
    }
    public void FloodFillPrefab(ref ColumnData[,] columns, int height, CellPrefab prefab, CellPrefab setPrefab)
    {
        if (cellData.height != height || cellData.prefab != prefab) return;
        int x = realX;
        int y = realY;
        ApplyChange(CellChange.PrefabChange(setPrefab));
        //print($"{x}, {y} = {transform.position}");
        if (x > 0) columns[x - 1, y].FloodFillPrefab(ref columns, height, prefab, setPrefab);
        if (x < 15) columns[x + 1, y].FloodFillPrefab(ref columns, height, prefab, setPrefab);
        if (y > 0) columns[x, y - 1].FloodFillPrefab(ref columns, height, prefab, setPrefab);
        if (y < 15) columns[x, y + 1].FloodFillPrefab(ref columns, height, prefab, setPrefab);
    }
    public void ApplyChange(CellChange change)
    {
        switch (change.type)
        {
            case CellChange.ChangeType.HeightSet:
                HeightChanged();
                cellData.SetHeight(change.heightValue);
                break;
            case CellChange.ChangeType.HeightAdd:
                HeightChanged();
                cellData.SetHeight(cellData.height + change.heightValue);
                break;
            case CellChange.ChangeType.Prefab:
                PrefabChanged();
                cellData.prefab = change.prefabValue;
                break;
            case CellChange.ChangeType.Unselect:
                ToggleSelected();
                break;
        }
        void HeightChanged()
        {
            if (!heightModified)
            {
                prevHeight = cellData.GetHeight();
                heightModified = true;
                if (!subscribedToUndoRecord)
                    UndoSystem.onUndoRecord += RecordUndoData;
                subscribedToUndoRecord = true;
                anySubscribedToUndoRecord = true;
            }
        }
        void PrefabChanged()
        {
            if (!prefabModified)
            {
                prevPrefab = cellData.prefab;
                prefabModified = true;
                if (!subscribedToUndoRecord)
                    UndoSystem.onUndoRecord += RecordUndoData;
                subscribedToUndoRecord = true;
                anySubscribedToUndoRecord = true;
            }
        }
        //Synchronize();
    }

    public void TogglePrefab(CellPrefab prefab)
    {
        if (cellData.prefab == prefab)
            ApplyChange(CellChange.PrefabChange(CellPrefab.None));
        else
            ApplyChange(CellChange.PrefabChange(prefab));

        UpdateHeightText();
    }

    public void OnDragChanged(DragSelection selection, bool prefabMode)
    {
        if (prefabMode)
            SetFakePrefab(selection);
        else
            SetFakeSelection(selection);
    }
    public static void ResetAllFakeSelectedSelected() => allFakeSelectedSelected = true;
    public void OnDragValidate(bool prefabMode)
    {
        if (!allFakeSelectedSelected) return;
        if (prefabMode)
        {
            if (fakePrefab)
            {
                fakePrefabVal = CellPrefab.None;
                propertyBlock.SetFloat(isGhostingProperty, fakePrefab ? 1f : 0f);
                propertyBlock.SetFloat(isSelectedProperty, fakePrefab ? 1f : 0f);
                propertyBlock.SetFloat(isNegSelectedProperty, (fakePrefab) ? 1f : 0f);
                UpdatePropertyBlock();
                UpdateTextColor();
            }
        }
        else
        {
            if (fakeSelected)
            {
                fakeSelectionVal = false;
                propertyBlock.SetFloat(isSelectedProperty, (selected ^ (fakeSelected && selected != fakeSelectionVal)) ? 1f : 0f);
                //propertyBlock.SetFloat(isSelectedProperty, (selected) ? 1f : 0f);
                propertyBlock.SetFloat(isNegSelectedProperty, (fakeSelected && !fakeSelectionVal) ? 1f : 0f);
                UpdatePropertyBlock();
                UpdateTextColor();
            }
        }
    }
    
    public void OnDragEnd(bool prefabMode)
    {
        if (prefabMode)
            TransferFakeToPrefab();
        else
            TransferFakeToSeletion();
    }
    
    public void SetFakeSelection(DragSelection selection)
    {
        fakeSelectionVal = selection.turnToSelection;
        fakeSelected = selection.IsSelected(cTransform);
        if (fakeSelected) allFakeSelectedSelected &= selected;
        propertyBlock.SetFloat(isSelectedProperty, (selected ^ (fakeSelected && selected != fakeSelectionVal)) ? 1f : 0f);
        //propertyBlock.SetFloat(isSelectedProperty, (selected) ? 1f : 0f);
        propertyBlock.SetFloat(isNegSelectedProperty, (fakeSelected && !fakeSelectionVal) ? 1f : 0f);
        UpdatePropertyBlock();
        UpdateTextColor();
    }
    public void SetFakeSelection(bool select)
    {
        fakeSelectionVal = select;
        fakeSelected = true;
        propertyBlock.SetFloat(isSelectedProperty, (selected ^ (fakeSelected && selected != fakeSelectionVal)) ? 1f : 0f);
        //propertyBlock.SetFloat(isSelectedProperty, (selected) ? 1f : 0f);
        propertyBlock.SetFloat(isNegSelectedProperty, (fakeSelected && !fakeSelectionVal) ? 1f : 0f);
        UpdatePropertyBlock();
        UpdateTextColor();
    }
    public void SetFakeSelection()
    {
        if (!fakeSelected && fakeSelectionVal != selected) fakeSelectionVal = selected;
        fakeSelectionVal = !fakeSelectionVal;
        fakeSelected = true;
        propertyBlock.SetFloat(isSelectedProperty, (selected ^ (fakeSelected && selected != fakeSelectionVal)) ? 1f : 0f);
        //propertyBlock.SetFloat(isSelectedProperty, (selected) ? 1f : 0f);
        propertyBlock.SetFloat(isNegSelectedProperty, (fakeSelected && !fakeSelectionVal) ? 1f : 0f);
        UpdatePropertyBlock();
        UpdateTextColor();
    }
    public void TransferFakeToSeletion()
    {
        if (fakeSelected)
        {
            fakeSelected = false;
            propertyBlock.SetFloat(isNegSelectedProperty, 0f);
            if (selected != fakeSelectionVal) ToggleSelected();
            else SelectedChanged(false);
        }
        //selected = fakeSelectionVal;
        //fakeSelected = false;
        //propertyBlock.SetFloat(isSelectedProperty, (selected ^ (fakeSelected && selected != fakeSelectionVal)) ? 1f : 0f);
        //propertyBlock.SetFloat(isSelectedProperty, (selected) ? 1f : 0f);
        //UpdatePropertyBlock();
        //UpdateTextColor();
        /*if (selected)
        {
            if (!subscribedToChanges) {
                SessionManager.instance.cellChangeAction += ApplyChange;
                AmountOfSubscribedForChanges++;
            }
            subscribedToChanges = true;
        }
        else
        {
            if (subscribedToChanges) {
                SessionManager.instance.cellChangeAction -= ApplyChange;
                AmountOfSubscribedForChanges--;
            }
            subscribedToChanges = false;
        }*/
    }

    public void SetFakePrefab(DragSelection selection)
    {
        fakePrefabVal = selection.turnToPrefab;
        fakePrefab = selection.IsSelected(cTransform);
        if (fakePrefab) allFakeSelectedSelected &= cellData.prefab == selection.turnToPrefab && !selection.negPrefab;
        propertyBlock.SetFloat(isGhostingProperty, fakePrefab ? 1f : 0f);
        propertyBlock.SetFloat(isSelectedProperty, fakePrefab ? 1f : 0f);
        propertyBlock.SetFloat(isNegSelectedProperty, (fakePrefab && selection.negPrefab) ? 1f : 0f);
        UpdatePropertyBlock();
        UpdateTextColor();
        //UpdateHeightText();
    }
    public void SetFakePrefab(CellPrefab prefab, bool resetPrefab)
    {
        fakePrefabVal = resetPrefab ? CellPrefab.None : prefab;
        fakePrefab = true;
        propertyBlock.SetFloat(isGhostingProperty, fakePrefab ? 1f : 0f);
        propertyBlock.SetFloat(isSelectedProperty, fakePrefab ? 1f : 0f);
        propertyBlock.SetFloat(isNegSelectedProperty, (fakePrefab && resetPrefab) ? 1f : 0f);
        UpdatePropertyBlock();
        UpdateTextColor();
        //UpdateHeightText();
    }
    public void SetFakePrefab(CellPrefab prefab)
    {
        bool resetPrefab = cellData.prefab == prefab;
        fakePrefabVal = resetPrefab ? CellPrefab.None : prefab;
        fakePrefab = true;
        propertyBlock.SetFloat(isGhostingProperty, fakePrefab ? 1f : 0f);
        propertyBlock.SetFloat(isSelectedProperty, fakePrefab ? 1f : 0f);
        propertyBlock.SetFloat(isNegSelectedProperty, (fakePrefab && resetPrefab) ? 1f : 0f);
        UpdatePropertyBlock();
        UpdateTextColor();
        //UpdateHeightText();
    }
    public void TransferFakeToPrefab()
    {
        if (fakePrefab)
        {
            fakePrefab = false;
            propertyBlock.SetFloat(isSelectedProperty, 0f);
            propertyBlock.SetFloat(isNegSelectedProperty, 0f);
            prevShowGhosted.Invert();
            ApplyChange(CellChange.PrefabChange(fakePrefabVal));
            UpdatePropertyBlock();
            UpdateTextColor();
            //UpdateHeightText();
        }
    }

    void RecordUndoData()
    {
        if (heightModified)
        {
            UndoSystem.AddChangeToCurRecord(UndoCellData.FromHeightChange(this, prevHeight));
            prevHeight = cellData.GetHeight();
            heightModified = false;
        }
        if (prefabModified)
        {
            UndoSystem.AddChangeToCurRecord(UndoCellData.FromPrefabChange(this, prevPrefab));
            prevPrefab = cellData.prefab;
            prefabModified = false;
        }
        if (selectedModified && SettingsManager.settings.undoRecordSelectionChanges)
        {
            UndoSystem.AddChangeToCurRecord(UndoCellData.FromSelectionChange(this, prevSelected));
            prevSelected = selected;
            selectedModified = false;
        }
        UndoSystem.onUndoRecord -= RecordUndoData;
        subscribedToUndoRecord = false;
        anySubscribedToUndoRecord = false;
    }

    public void SwapDataWith(ColumnData other)
    {
        int heightBuf = cellData.height;
        CellPrefab prefabBuf = cellData.prefab;
        bool selectedBuf = selected;
        
        ApplyChange(CellChange.HeightSetChange(other.cellData.height));
        ApplyChange(CellChange.PrefabChange(other.cellData.prefab));
        SetSelected(other.GetSelected());
        
        other.ApplyChange(CellChange.HeightSetChange(heightBuf));
        other.ApplyChange(CellChange.PrefabChange(prefabBuf));
        other.SetSelected(selectedBuf);
    }
    public void CopyDataTo(ColumnData destination)
    {
        destination.ApplyChange(CellChange.HeightSetChange(cellData.height));
        destination.ApplyChange(CellChange.PrefabChange(cellData.prefab));
        destination.SetSelected(selected);
    }

    public static bool AnyModified() => anySubscribedToUndoRecord;

    //static Gradient hoveredParticleGradient;
    //static Gradient selectedParticleGradient;
    //static Gradient negSelectedParticleGradient;

    void UpdateColors() => UpdateColors(SettingsManager.settings);
    void UpdateColors(SettingsContainer settings)
    {
        UpdateTextColor(settings);
        //hoveredParticleGradient.colorKeys[0].color = settings.hoveredColor3D;
        //selectedParticleGradient.colorKeys[0].color = settings.selectColor3D;
        //negSelectedParticleGradient.colorKeys[0].color = settings.negSelectColor3D;
    }
    void UpdateTextColor() => UpdateTextColor(SettingsManager.settings);
    void UpdateTextColor(SettingsContainer settings)
    {
        //var colorOverLifetime = jumpPadParticle.colorOverLifetime;
        if ((selected ^ (fakeSelected && selected != fakeSelectionVal)) || (fakePrefab))
        {
            heightText.faceColor = MakeBrighter(settings.selectColor3D);
            //colorOverLifetime.color = selectedParticleGradient;
        }
        else if (fakeSelected && !fakeSelectionVal)
        {
            heightText.faceColor = MakeBrighter(settings.negSelectColor3D);
            //colorOverLifetime.color = negSelectedParticleGradient;
        }
        else if (hovered)
        {
            heightText.faceColor = MakeBrighter(settings.hoveredColor3D);
            //colorOverLifetime.color = hoveredParticleGradient;
        }
        else
        {
            heightText.faceColor = Color.white;
            //colorOverLifetime.color = jumpPadParticleOrigGradient;
        }
    }

    void UpdatePropertyBlock()
    {
        columnRenderer.SetPropertyBlock(propertyBlock);
        stairs1Renderer.SetPropertyBlock(propertyBlock);
        stairs2Renderer.SetPropertyBlock(propertyBlock);
        meleeRenderer.SetPropertyBlock(propertyBlock);
        meleeBoundsRenderer.SetPropertyBlock(propertyBlock);
        projectileRenderer.SetPropertyBlock(propertyBlock);
        projectileBoundsRenderer.SetPropertyBlock(propertyBlock);
        hideousRenderer.SetPropertyBlock(propertyBlock);
        hideousBoundsRenderer.SetPropertyBlock(propertyBlock);
        jumpPadRenderer.SetPropertyBlock(propertyBlock);
        jumpPadGlowRenderer.SetPropertyBlock(propertyBlock);
        jumpPadParticleRenderer.SetPropertyBlock(propertyBlock);
        jumpPadBoundsRenderer.SetPropertyBlock(propertyBlock);
        jumpPadLight.SetPropertyBlock(propertyBlock);
    }

    Color MakeBrighter(Color color, float brightness = 0.125f)
    {
        return Color.Lerp(color, Color.white, brightness);
    }
}
