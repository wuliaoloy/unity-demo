using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI_ToolTip : MonoBehaviour
{
    [SerializeField] private float xLimit = 960;
    [SerializeField] private float yLimit = 540;

    [SerializeField] private float xOffset = 150;
    [SerializeField] private float yOffset = 150;

    public virtual void AdjustPostion()
    {
        Vector2 mousePosition = Input.mousePosition;

        float _xOffset = 0;
        float _yOffset = 0;
        if (mousePosition.x > xLimit)
            _xOffset = -xOffset;
        else
            _xOffset = xOffset;

        if (mousePosition.y > yLimit)
            _yOffset = -yOffset;
        else
            _yOffset = yOffset;
        transform.position = new Vector2(mousePosition.x + _xOffset, mousePosition.y + _yOffset);
    }

    public void AdjustFontSize(TextMeshProUGUI _text)
    {
        if (_text.text.Length > 12)
            _text.fontSize = _text.fontSize * .8f;
    }
}
