using System.Collections.Generic;
using UnityEngine;

public class Burger : MonoBehaviour
{
    [SerializeField] private string[] cheeseburger;
    [SerializeField] private string[] bigMac;
    [SerializeField] private string[] thirdOrder;

    void Start()
    {
        ShowOrder(cheeseburger);
        ShowOrder(bigMac);
        ShowOrder(thirdOrder);
    }

    void ShowOrder(string[] order)
    {
        if (order == null || order.Length != 4)
        {
            return;
        }
        MakeBurger(order[0], order[1], order[2], order[3], out string result);
        Debug.Log(result);
    }

    public void MakeBurger(string first, string second, string third, string fourth, out string result)
    {
        string[] ingredients = { first, second, third, fourth };
        if (Matches(ingredients, cheeseburger))
        {
            result = "чизбургер";
        }
        else if (Matches(ingredients, bigMac))
        {
            result = "биг мак";
        }
        else
        {
            result = "рецепт не найден";
        }
    }

    bool Matches(string[] ingredients, string[] recipe)
    {
        if (recipe == null || recipe.Length != ingredients.Length)
        {
            return false;
        }
        List<string> remaining = new List<string>(recipe);
        foreach (string ingredient in ingredients)
        {
            if (!remaining.Remove(ingredient))
            {
                return false;
            }
        }
        return remaining.Count == 0;
    }
}
