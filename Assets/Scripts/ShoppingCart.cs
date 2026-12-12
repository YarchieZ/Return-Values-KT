using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShoppingCart : MonoBehaviour
{
    [SerializeField] private string[] productNames;
    [SerializeField] private float[] prices;
    [SerializeField] private Transform rows;
    [SerializeField] private Text totalField;
    [SerializeField] private Button nextDayButton;
    [SerializeField] private TextMeshProUGUI nameField;
    [SerializeField] private TextMeshProUGUI priceField;

    void Start()
    {
        nextDayButton.onClick.AddListener(NextDay);
        ShowCart(productNames, prices);
    }

    void ShowCart(string[] names, float[] costs)
    {
        if (names.Length != costs.Length)
        {
            Debug.LogError("колво названий и цен должно совпадать");
            return;
        }

        Transform template = rows.GetChild(0);
        float total = 0f;
        for (int i = 0; i < names.Length; i++)
        {
            if (rows.childCount <= i + 1)
            {
                Instantiate(template, rows);
            }

            Transform row = rows.GetChild(i + 1);
            row.gameObject.SetActive(true);
            nameField = row.GetChild(0).GetComponent<TextMeshProUGUI>();
            priceField = row.GetChild(1).GetComponent<TextMeshProUGUI>();
            ShowField(names[i]);
            ShowField(price: costs[i]);
            total += costs[i];
        }
        for (int i = names.Length + 1; i < rows.childCount; i++)
        {
            rows.GetChild(i).gameObject.SetActive(false);
        }

        totalField.text = "Итого: " + total.ToString("0.##") + " руб.";
        Debug.Log(totalField.text);
    }

    void ShowField(string productName = null, float price = 0f)
    {
        if (productName != null)
        {
            nameField.text = productName;
        }
        else
        {
            priceField.text = price.ToString("0.##") + " руб.";
            Debug.Log(priceField.text);
        }
    }

    void NextDay()
    {
        for (int i = 0; i < prices.Length; i++)
        {
            prices[i] *= 2f;
        }
        ShowCart(productNames, prices);
    }
}
