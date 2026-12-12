using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

public static class BuildHomework
{
    static RectTransform Box(string name, Transform parent, float x, float y, float w, float h)
    {
        RectTransform r = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        r.SetParent(parent, false);
        r.anchorMin = r.anchorMax = r.pivot = new Vector2(0, 1);
        r.anchoredPosition = new Vector2(x, -y);
        r.sizeDelta = new Vector2(w, h);
        return r;
    }

    static Text Label(string name, string value, Transform parent, float x, float y, float w)
    {
        Text t = Box(name, parent, x, y, w, 32).gameObject.AddComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.fontSize = 20;
        t.text = value;
        t.alignment = TextAnchor.MiddleLeft;
        t.raycastTarget = false;
        return t;
    }

    [InitializeOnLoadMethod]
    static void Schedule()
    {
        if (!Application.isBatchMode)
        {
            EditorApplication.delayCall += Verify;
        }
    }

    static void Verify()
    {
        if (!System.IO.File.Exists("Temp/homework-pending"))
        {
            return;
        }

        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorApplication.update += CheckCart;
            return;
        }

        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().path != "Assets/Scenes/SampleScene.unity")
        {
            return;
        }
        Build();
        EditorApplication.EnterPlaymode();
    }

    static void CheckCart()
    {
        if (!EditorApplication.isPlaying)
        {
            return;
        }
        var cart = Object.FindFirstObjectByType<ShoppingCart>();
        if (cart == null)
        {
            return;
        }
        var settings = new SerializedObject(cart);
        var total = (Text)settings.FindProperty("totalField").objectReferenceValue;
        var button = (Button)settings.FindProperty("nextDayButton").objectReferenceValue;
        if (total.text != "Итого: 190 руб.")
        {
            return;
        }
        EditorApplication.update -= CheckCart;
        button.onClick.Invoke();
        string first = total.text;
        button.onClick.Invoke();
        System.IO.File.WriteAllText("Temp/homework-check.txt", first + "\n" + total.text);
        System.IO.File.Delete("Temp/homework-pending");
        EditorApplication.ExitPlaymode();
    }

    static void SetStrings(SerializedProperty property, params string[] values)
    {
        property.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++)
        {
            property.GetArrayElementAtIndex(i).stringValue = values[i];
        }
    }

    public static void Build()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        if (Object.FindFirstObjectByType<ShoppingCart>() != null)
        {
            return;
        }
        var burger = new SerializedObject(new GameObject("Бургер").AddComponent<Burger>());
        SetStrings(burger.FindProperty("cheeseburger"), "огурец", "сыр", "котлета", "кетчуп");
        SetStrings(burger.FindProperty("bigMac"), "две котлеты", "", "специальный соус", "булочка с кунжутом");
        SetStrings(burger.FindProperty("thirdOrder"), "огурцы", "салат", "лук", "сыр");
        burger.ApplyModifiedPropertiesWithoutUndo();
        var canvas = new GameObject("Корзина", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(640, 480);
        scaler.matchWidthOrHeight = 0.5f;
        var cart = canvas.AddComponent<ShoppingCart>();
        var panel = Box("Панель", canvas.transform, 16, 16, 340, 310);
        panel.gameObject.AddComponent<Image>().color = Color.gray * new Color(.55f,.55f,.55f,1);
        Label("Название", "Товар", panel, 12, 4, 176);
        Label("Стоимость", "Стоимость", panel, 194, 4, 134);
        var viewport = Box("Список", panel, 12, 40, 316, 180);
        viewport.gameObject.AddComponent<Image>().color = Color.clear;
        viewport.gameObject.AddComponent<RectMask2D>();
        var scroll = viewport.gameObject.AddComponent<ScrollRect>();
        var rows = Box("Строки", viewport, 0, 0, 316, 0);
        scroll.content = rows;
        scroll.viewport = viewport;
        scroll.horizontal = false;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 28;
        var layout = rows.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.childControlHeight = false;
        layout.childForceExpandHeight = false;
        rows.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        var row = Box("Строка товара", rows, 0, 0, 316, 32);
        Label("Название", "", row, 0, 0, 174);
        Label("Цена", "", row, 182, 0, 134);
        row.gameObject.SetActive(false);
        var settings = new SerializedObject(cart);
        var names = settings.FindProperty("productNames");
        var prices = settings.FindProperty("prices");
        SetStrings(names, "Хлеб", "Молоко", "Яблоки");
        float[] initialPrices = { 45f, 80f, 65f };

        prices.arraySize = initialPrices.Length;
        for (int i = 0; i < initialPrices.Length; i++)
        {

            prices.GetArrayElementAtIndex(i).floatValue = initialPrices[i];
        }
        settings.FindProperty("rows").objectReferenceValue = rows;
        settings.FindProperty("totalField").objectReferenceValue = Label("Сумма", "Итого", panel, 12, 224, 316);
        var button = Box("Следующий день", panel, 12, 264, 210, 34);
        var background = button.gameObject.AddComponent<Image>();
        var nextDayButton = button.gameObject.AddComponent<Button>();
        nextDayButton.targetGraphic = background;
        settings.FindProperty("nextDayButton").objectReferenceValue = nextDayButton;
        settings.ApplyModifiedPropertiesWithoutUndo();
        var caption = Label("Текст", "Следующий день", button, 0, 0, 210);
        caption.color = Color.black;
        caption.alignment = TextAnchor.MiddleCenter;
        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }
}


