using UnityEngine;
using UnityEngine.UI;

public class ButtonColorizer : MonoBehaviour
{
    private int _stringToHush = Animator.StringToHash("Click");

    [SerializeField] private Button _button;
    [SerializeField] private Animator _animator;

    public void SetAllColorsRed()
    {
        ColorBlock colors = _button.colors;
        colors.pressedColor = Color.red;
        colors.selectedColor = Color.red;
        _button.colors = colors;

        _animator.SetTrigger(_stringToHush);
    }
}