using Microsoft.Unity.VisualStudio.Editor;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

// i decided to give this its own script because the tilemap handler is already getting crowded anyway.
// this will also handle the arrow effect when using Move
[RequireComponent(typeof(TilemapUtil))]
public class HighlightsHandler : MonoBehaviour
{
    [SerializeField]
    private Tilemap _highlightMap;
    [SerializeField]
    private TileBase _highlightTile;
    private Vector3Int _oldLocation = new Vector3Int(0, 0, 0);

    [SerializeField]
    private TilemapUtil _tilemapUtil;
    [SerializeField]
    private TilemapHandler _tilemapHandler;




    [SerializeField]
    private GameObject _tooltipObject;
    [SerializeField]
    private TextMeshProUGUI _costCountText;
    [SerializeField]
    private Vector3 _tooltipOffset;


    public void HandleHoverEffects(ModeType mode, Vector2 MousePosition, Vector3Int PlayerPos)
    {
        Vector3Int CellPos = getCellTileByMousePos(MousePosition);

        handleCostToolTip( mode == ModeType.PLACE ? true : false, CellPos);
        if (!_tilemapUtil.checkInBounds(CellPos))
        {
            _highlightMap.SetTile(_oldLocation, null);
            return;
        }
        if (CellPos == _oldLocation)
        {
            return;
        }


        // 

        if (mode == ModeType.PLACE)
        {
            _highlightMap.SetTile(_oldLocation, null);
            _highlightMap.SetTile(CellPos, _highlightTile);

            _oldLocation = CellPos;
        }
    }

    private void handleCostToolTip(bool isVisible, Vector3Int cellpos)
    {
        bool isInBounds = _tilemapUtil.checkInBounds(cellpos);

        if (!isVisible || !isInBounds)
        {
            if (_tooltipObject.activeSelf) _tooltipObject.SetActive(false);

            return;
        }

        if (!_tooltipObject.activeSelf)
            _tooltipObject.SetActive(true);

        int costValue = _tilemapHandler.getTileCost(cellpos);

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        Vector3 target = new Vector3(mousePos.x, mousePos.y, 0) + _tooltipOffset;

        _costCountText.text = $"{costValue}";
        _tooltipObject.transform.position = target;
    }

    public enum ModeType
    {
        PLACE,
        MOVE
    }

    private Vector3Int getCellTileByMousePos(Vector2 mousepos)
    {
        Vector3Int cell = _highlightMap.WorldToCell(
            Camera.main.ScreenToWorldPoint(mousepos)
        );
        return cell;
    }

    void Update()
    {
        if (!TilemapHandler.isPlayer1Alive)
        {
            if (_tooltipObject.activeSelf) _tooltipObject.SetActive(false);
        }
    }
}


