using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

/// <summary>
/// Original UNDERGROUND KINGS front-end and fight HUD.
/// Runtime-built UI keeps the first milestone usable before final art assets arrive.
/// </summary>
[DisallowMultipleComponent]
public sealed class UndergroundKingsUI : MonoBehaviour
{
    [Header("Brand")]
    public string gameTitle = "UNDERGROUND KINGS";
    public Color bloodRed = new Color(0.78f, 0.055f, 0.045f);
    public Color ink = new Color(0.025f, 0.028f, 0.032f, 0.96f);
    public Color steel = new Color(0.11f, 0.12f, 0.13f, 0.96f);
    public Color paper = new Color(0.91f, 0.90f, 0.86f);
    public bool showMainMenuOnStart = true;

    private Canvas canvas;
    private Font font;
    private RectTransform pageRoot;
    private Text status;
    private readonly List<GameObject> pages = new List<GameObject>();
    private GameObject hudRoot;
    private Text timerText;
    private Image reignHealth;
    private Image jawHealth;

    private void Start()
    {
        BuildInterface();
        if (showMainMenuOnStart) ShowPage(0);
        else ShowFightHUD();
    }

    private void BuildInterface()
    {
        font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        var canvasGo = new GameObject("UNDERGROUND KINGS - UI Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.transform.SetParent(transform, false);
        canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = .5f;
        if (FindObjectOfType<EventSystem>() == null)
            new GameObject("UI EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        BuildMainMenu();
        BuildFightHud();
    }

    private void BuildMainMenu()
    {
        var page = NewPage("MAIN MENU");
        Panel(page.transform, "Smoked black backdrop", new Vector2(.0f, .0f), new Vector2(1f, 1f), ink);
        // Asymmetric red identity stripe and industrial panel seams.
        Panel(page.transform, "Red edge", new Vector2(.035f, .08f), new Vector2(.043f, .92f), bloodRed);
        Panel(page.transform, "Top rule", new Vector2(.075f, .875f), new Vector2(.94f, .879f), bloodRed);
        Panel(page.transform, "Bottom rule", new Vector2(.075f, .105f), new Vector2(.94f, .109f), new Color(.35f,.35f,.35f));
        Label(page.transform, "KICKER", "THE STREETS HAVE A NEW KING.", new Vector2(.085f,.79f), new Vector2(.62f,.84f), 22, bloodRed, FontStyle.Bold, TextAnchor.MiddleLeft);
        Label(page.transform, "Logo", "UNDERGROUND\nKINGS", new Vector2(.08f,.48f), new Vector2(.68f,.79f), 82, paper, FontStyle.Bold, TextAnchor.MiddleLeft);
        Label(page.transform, "Tagline", "NO REFEREE. NO MERCY. JUST RESPECT.", new Vector2(.085f,.425f), new Vector2(.7f,.475f), 21, new Color(.68f,.68f,.65f), FontStyle.Bold, TextAnchor.MiddleLeft);

        var menu = new GameObject("Main Navigation", typeof(RectTransform));
        menu.transform.SetParent(page.transform, false);
        SetRect(menu.GetComponent<RectTransform>(), new Vector2(.70f,.30f), new Vector2(.93f,.77f));
        string[] names = { "FIGHT", "ONLINE", "FIGHTERS", "OPTIONS", "CREDITS" };
        for (int i=0;i<names.Length;i++)
        {
            int index=i;
            var b=Button(menu.transform,names[i],i==0?bloodRed:steel);
            var rt=b.GetComponent<RectTransform>();
            rt.anchorMin=new Vector2(0,1); rt.anchorMax=new Vector2(1,1);
            rt.pivot=new Vector2(.5f,1); rt.anchoredPosition=new Vector2(0,-i*76); rt.sizeDelta=new Vector2(0,58);
            b.onClick.AddListener(()=>OpenMenuItem(index));
        }
        Label(page.transform, "Build", "WAREHOUSE ARENA 01  /  DEVELOPMENT BUILD", new Vector2(.08f,.055f), new Vector2(.7f,.095f), 14, new Color(.5f,.5f,.5f), FontStyle.Normal, TextAnchor.MiddleLeft);
        Label(page.transform, "Version", "PC  •  CONSOLE  •  MOBILE", new Vector2(.72f,.055f), new Vector2(.94f,.095f), 14, paper, FontStyle.Bold, TextAnchor.MiddleRight);
    }

    private void OpenMenuItem(int index)
    {
        if(index==0) ShowPage(1);
        else if(index==1) ShowMessagePage("ONLINE", "ONLINE FIGHTS\nMATCHMAKING AND PRIVATE ROOMS ARE COMING ONLINE.");
        else if(index==2) ShowMessagePage("FIGHTER ROSTER", "REIGN  /  FAST STREET BOXING\nIRON JAW  /  HEAVY POWER");
        else if(index==3) ShowMessagePage("OPTIONS", "AUDIO  •  CONTROLS  •  DISPLAY\nSETTINGS MENU IN DEVELOPMENT");
        else ShowMessagePage("CREDITS", "AN ORIGINAL UNDERGROUND KINGS PRODUCTION.");
    }

    private void BuildFightSelect()
    {
        var page=NewPage("FIGHT SELECT");
        Panel(page.transform,"Backdrop",Vector2.zero,Vector2.one,ink);
        Label(page.transform,"Heading","CHOOSE YOUR FIGHT.",new Vector2(.07f,.78f),new Vector2(.9f,.9f),48,paper,FontStyle.Bold,TextAnchor.MiddleLeft);
        Label(page.transform,"Subheading","WAREHOUSE ARENA 01  /  ONE ON ONE",new Vector2(.075f,.72f),new Vector2(.9f,.78f),17,bloodRed,FontStyle.Bold,TextAnchor.MiddleLeft);
        FighterTile(page.transform,"01  /  REIGN","FAST HANDS  •  COUNTERS  •  FOOTWORK",new Vector2(.08f,.30f),new Vector2(.47f,.65f),new Color(.07f,.12f,.17f));
        FighterTile(page.transform,"02  /  IRON JAW","HEAVY HITS  •  PRESSURE  •  POWER",new Vector2(.53f,.30f),new Vector2(.92f,.65f),new Color(.18f,.075f,.06f));
        var start=Button(page.transform,"ENTER WAREHOUSE",bloodRed);
        SetRect(start.GetComponent<RectTransform>(),new Vector2(.61f,.13f),new Vector2(.92f,.22f));
        start.onClick.AddListener(()=>ShowFightHUD());
        var back=Button(page.transform,"BACK",steel);
        SetRect(back.GetComponent<RectTransform>(),new Vector2(.08f,.13f),new Vector2(.25f,.22f));
        back.onClick.AddListener(()=>ShowPage(0));
    }

    private void FighterTile(Transform parent,string title,string sub,Vector2 min,Vector2 max,Color tint)
    {
        Panel(parent,title+" card",min,max,tint);
        Label(parent,title,title,new Vector2(min.x+.02f,min.y+.10f),new Vector2(max.x-.02f,min.y+.24f),34,paper,FontStyle.Bold,TextAnchor.MiddleLeft);
        Label(parent,title+" traits",sub,new Vector2(min.x+.02f,min.y+.035f),new Vector2(max.x-.02f,min.y+.10f),14,new Color(.8f,.8f,.78f),FontStyle.Bold,TextAnchor.MiddleLeft);
        Label(parent,title+" art note","FIGHTER PORTRAIT / 3D RENDER SLOT",new Vector2(min.x+.02f,min.y+.25f),new Vector2(max.x-.02f,max.y-.03f),16,new Color(.55f,.55f,.55f),FontStyle.Normal,TextAnchor.MiddleCenter);
    }

    private void BuildFightHud()
    {
        hudRoot=new GameObject("Fight HUD",typeof(RectTransform));
        hudRoot.transform.SetParent(canvas.transform,false);
        SetRect(hudRoot.GetComponent<RectTransform>(),Vector2.zero,Vector2.one);
        Panel(hudRoot.transform,"HUD top shade",new Vector2(0,.84f),new Vector2(1,1),new Color(0,0,0,.72f));
        Label(hudRoot.transform,"REIGN name","REIGN",new Vector2(.055f,.925f),new Vector2(.22f,.98f),24,paper,FontStyle.Bold,TextAnchor.MiddleLeft);
        Label(hudRoot.transform,"IRON JAW name","IRON JAW",new Vector2(.78f,.925f),new Vector2(.945f,.98f),24,paper,FontStyle.Bold,TextAnchor.MiddleRight);
        reignHealth=HealthBar(hudRoot.transform,new Vector2(.055f,.89f),new Vector2(.44f,.92f),new Color(.78f,.055f,.045f));
        jawHealth=HealthBar(hudRoot.transform,new Vector2(.56f,.89f),new Vector2(.945f,.92f),new Color(.78f,.055f,.045f));
        timerText=Label(hudRoot.transform,"Round timer","ROUND 01   99",new Vector2(.43f,.91f),new Vector2(.57f,.98f),24,paper,FontStyle.Bold,TextAnchor.MiddleCenter);
        Label(hudRoot.transform,"HUD footer","UNDERGROUND KINGS  /  WAREHOUSE ARENA 01",new Vector2(.03f,.025f),new Vector2(.5f,.06f),12,new Color(.7f,.7f,.7f),FontStyle.Bold,TextAnchor.MiddleLeft);
        var pause=Button(hudRoot.transform,"PAUSE",steel);
        SetRect(pause.GetComponent<RectTransform>(),new Vector2(.88f,.035f),new Vector2(.97f,.085f));
        pause.onClick.AddListener(()=>ShowPage(0));
        hudRoot.SetActive(false);
    }

    public void ShowFightHUD()
    {
        HidePages();
        if(hudRoot!=null) hudRoot.SetActive(true);
    }

    public void SetHealth(float reign,float ironJaw)
    {
        if(reignHealth!=null) reignHealth.fillAmount=Mathf.Clamp01(reign);
        if(jawHealth!=null) jawHealth.fillAmount=Mathf.Clamp01(ironJaw);
    }

    public void SetRoundTimer(string value)
    {
        if(timerText!=null) timerText.text=value;
    }

    private void ShowMessagePage(string title,string message)
    {
        var page=NewPage(title);
        Panel(page.transform,"Backdrop",Vector2.zero,Vector2.one,ink);
        Label(page.transform,"Heading",title,new Vector2(.08f,.68f),new Vector2(.9f,.82f),48,paper,FontStyle.Bold,TextAnchor.MiddleLeft);
        Label(page.transform,"Message",message,new Vector2(.08f,.38f),new Vector2(.9f,.65f),23,new Color(.75f,.75f,.72f),FontStyle.Bold,TextAnchor.MiddleLeft);
        var back=Button(page.transform,"BACK",bloodRed);
        SetRect(back.GetComponent<RectTransform>(),new Vector2(.08f,.12f),new Vector2(.28f,.21f));
        back.onClick.AddListener(()=>ShowPage(0));
    }

    private void ShowPage(int index)
    {
        HidePages();
        if(index==1)
        {
            if(pages.Count<2) BuildFightSelect();
            pages[1].SetActive(true);
        }
        else if(pages.Count>0) pages[0].SetActive(true);
        if(hudRoot!=null) hudRoot.SetActive(false);
    }

    private GameObject NewPage(string name)
    {
        var go=new GameObject(name,typeof(RectTransform));
        go.transform.SetParent(canvas.transform,false);
        SetRect(go.GetComponent<RectTransform>(),Vector2.zero,Vector2.one);
        pages.Add(go);
        return go;
    }

    private void HidePages(){foreach(var p in pages) if(p!=null)p.SetActive(false);}

    private Image HealthBar(Transform parent,Vector2 min,Vector2 max,Color color)
    {
        Panel(parent,"Health track",min,max,new Color(.22f,.22f,.22f));
        var fill=Panel(parent,"Health fill",min,max,color);
        fill.type=Image.Type.Filled; fill.fillMethod=Image.FillMethod.Horizontal; fill.fillAmount=1;
        return fill;
    }

    private Image Panel(Transform parent,string name,Vector2 min,Vector2 max,Color color)
    {
        var go=new GameObject(name,typeof(RectTransform),typeof(Image));
        go.transform.SetParent(parent,false);
        SetRect(go.GetComponent<RectTransform>(),min,max);
        var image=go.GetComponent<Image>(); image.color=color;
        return image;
    }

    private Text Label(Transform parent,string name,string value,Vector2 min,Vector2 max,int size,Color color,FontStyle style,TextAnchor anchor)
    {
        var go=new GameObject(name,typeof(RectTransform),typeof(Text));
        go.transform.SetParent(parent,false);
        SetRect(go.GetComponent<RectTransform>(),min,max);
        var t=go.GetComponent<Text>(); t.font=font; t.text=value; t.fontSize=size; t.color=color;
        t.fontStyle=style; t.alignment=anchor; t.horizontalOverflow=HorizontalWrapMode.Wrap;
        t.verticalOverflow=VerticalWrapMode.Overflow; t.resizeTextForBestFit=true;
        t.resizeTextMinSize=Mathf.Max(10,size-12); t.resizeTextMaxSize=size;
        return t;
    }

    private Button Button(Transform parent,string label,Color color)
    {
        var go=new GameObject(label+" Button",typeof(RectTransform),typeof(Image),typeof(Button));
        go.transform.SetParent(parent,false);
        var image=go.GetComponent<Image>(); image.color=color;
        var button=go.GetComponent<Button>();
        var colors=button.colors; colors.normalColor=color; colors.highlightedColor=Color.Lerp(color,Color.white,.18f);
        colors.pressedColor=Color.Lerp(color,Color.black,.25f); button.colors=colors;
        var textGo=new GameObject("Label",typeof(RectTransform),typeof(Text));
        textGo.transform.SetParent(go.transform,false);
        SetRect(textGo.GetComponent<RectTransform>(),Vector2.zero,Vector2.one);
        var text=textGo.GetComponent<Text>(); text.font=font; text.text=label; text.fontSize=22;
        text.fontStyle=FontStyle.Bold; text.color=paper; text.alignment=TextAnchor.MiddleLeft;
        text.margin=new RectOffset(22,12,0,0);
        return button;
    }

    private static void SetRect(RectTransform rt,Vector2 min,Vector2 max)
    {
        rt.anchorMin=min; rt.anchorMax=max; rt.offsetMin=Vector2.zero; rt.offsetMax=Vector2.zero;
    }
}
