using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI.Table;

public class BattleHud : MonoBehaviour
{
    [SerializeField] Text nameText;
    [SerializeField] Text levelText;
    [SerializeField] HPBar hpBar;

    Pow _pow;

    public void SetData(Pow pow)
    {
        _pow = pow;

        nameText.text = pow.Base.name;
        levelText.text = "Lvl " + pow.Level;
        hpBar.SetHP((float)pow.HP / pow.MaxHP);
    }

    public IEnumerator UpdateHP()
    {
        yield return hpBar.SetHPSmooth((float)_pow.HP / _pow.MaxHP);
    }
}