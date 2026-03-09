using StretchHelper.Classes;

namespace StretchHelper.Views;

public partial class Model : ContentView
{
    private bool m_isHighlighted = false;
    private bool m_svgLoaded = false;
    private bool m_webViewReady = false;
    private bool m_tappingEnabled = false;
    private bool m_pendingTapping = false;

    // Fired when the user taps a muscle group — passes the muscle group name.
    public event Action<string>? MuscleGroupTapped;

    // Reverse map: SVG element ID → muscle group name.
    private static readonly Dictionary<string, string> s_elementToMuscle = new()
    {
        { "neck",      "Neck" },
        { "rightArm",  "Arms" },
        { "leftArm",   "Arms" },
        { "torso",     "Torso" },
        { "upperLegF", "Upper Leg F" },
        { "rightLeg",  "Lower Leg" },
        { "leftLeg",   "Lower Leg" },
    };

    // Stored when ApplyColors is called before the WebView has finished loading.
    private Body? m_pendingBody = null;
    private PointPeriod m_pendingPeriod;

    // Maps each muscle group name to the SVG element IDs it controls.
    // No current rendering of Upper Leg Rear and Back.
    private static readonly Dictionary<string, string[]> s_muscleToElements = new()
    {
        { "Neck", new[] { "neck" } },
        { "Arms", new[] { "rightArm", "leftArm" } },
        { "Torso", new[] { "torso" } },
        { "Upper Leg F", new[] { "upperLegF" } },
        { "Lower Leg", new[] { "rightLeg", "leftLeg" } },
        { "Upper Leg R", new string[] { } },
        { "Back", new string[] { } },
    };

    public Model()
    {
        InitializeComponent();
    }

    // Called in OnAppearing() to load the SVG into the WebView.
    public void LoadSVG()
    {
        //SVG Only renders once for most pages, saves time
        if (m_svgLoaded) return;
        m_svgLoaded = true;

        //First step in guarding against applying colors on an svg not rendered
        SVG_Image.Navigated += OnWebViewNavigated;
        SVG_Image.Source = new HtmlWebViewSource { Html = html };
    }

    // Fires once when the WebView finishes loading the HTML for the first time.
    private async void OnWebViewNavigated(object? sender, WebNavigatedEventArgs e)
    {
        //Takes off the guard as it should only execute once.
        SVG_Image.Navigated -= OnWebViewNavigated;
        m_webViewReady = true;

        //Guard against a no body to update
        if (m_pendingBody != null)
        {
            await ApplyColorsInternal(m_pendingBody, m_pendingPeriod);
            m_pendingBody = null;
        }

        if (m_pendingTapping)
        {
            m_pendingTapping = false;
            await InjectTapListener();
        }
    }

    // Called in OnAppearing() of all pages to color each muscle group from Body's point data.
    public async Task ApplyColors(Body body, PointPeriod period)
    {
        if (!m_webViewReady)
        {
            // WebView is still loading — store and apply once it's ready.
            m_pendingBody   = body;
            m_pendingPeriod = period;
            return;
        }
        await ApplyColorsInternal(body, period);
    }

    //Helper function that actually applies colors
    private async Task ApplyColorsInternal(Body body, PointPeriod period)
    {
        foreach (var entry in s_muscleToElements)
        {
            string color = body.GetColor(entry.Key, period);
            foreach (string id in entry.Value)
                await SetBodyColor(id, color);
        }
    }

    //Injects a JS click listener so tapping a muscle group fires MuscleGroupTapped.
    //Only runs once — safe to call from OnAppearing on a singleton page.
    public async Task EnableMuscleGroupTapping()
    {
        if (m_tappingEnabled) return;
        m_tappingEnabled = true;
        SVG_Image.Navigating += OnSvgNavigating;

        if (!m_webViewReady)
        {
            // WebView still loading — defer JS injection until OnWebViewNavigated fires.
            m_pendingTapping = true;
            return;
        }
        await InjectTapListener();
    }

    private async Task InjectTapListener()
    {
        await SVG_Image.EvaluateJavaScriptAsync(
            "document.getElementById('allParts').addEventListener('click', function(e) {" +
            "  if (e.target.id) window.location = 'app://muscle/' + e.target.id;" +
            "});");
    }

    private void OnSvgNavigating(object? sender, WebNavigatingEventArgs e)
    {
        if (!e.Url.StartsWith("app://muscle/")) return;
        e.Cancel = true;
        string elementId = e.Url.Replace("app://muscle/", "");
        if (s_elementToMuscle.TryGetValue(elementId, out string? muscleName))
            MuscleGroupTapped?.Invoke(muscleName);
    }

    // Toggles the whole body between red and green.
    public async Task ToggleColor()
    {
        m_isHighlighted = !m_isHighlighted;
        string color = m_isHighlighted ? "#C62828" : "#2E7D32";
        await SetBodyColor("allParts", color);
    }

    // Change the fill color of any SVG element by its id.
    public async Task SetBodyColor(string elementId, string hexColor)
    {
        await SVG_Image.EvaluateJavaScriptAsync(
            $"document.getElementById('{elementId}').setAttribute('fill','{hexColor}')");
    }

    private static string html = @"<!DOCTYPE html>
<html>
    <head>
        <meta name='viewport' content='width=device-width, initial-scale=1.0, user-scalable=no'/>
        <style>
            html, body { margin:0; padding:0; background:#F5F5F5; width:100%; height:100%;
            display:flex; justify-content:center; align-items:center; overflow:hidden; }
            svg { width:100%; height:100%; }
        </style>
    </head>
    <body>
        <svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 103.16299 206.326'>
        <g id='allParts' fill='black' stroke='#000000' stroke-width='1.5'>
            <path id='neck' style='opacity:1;stroke-width:0.257908'
                d='M 51.781609,3.0951911 C 46.155142,3.130138 39.453868,6.9378959 41.236052,16.104469 c 0.02029,0.707324 -0.867017,0.601603 -0.867017,0.601603 -1.60545,0.442087 -0.167112,3.741339 1.344758,4.488427 0.233598,1.427001 1.159954,3.851436 2.164591,4.346873 1.667417,9.534054 -4.283446,9.8433 -11.21222,11.247609 l 38.026855,-0.02116 c -7.60465,-1.769774 -12.01572,-1.679011 -10.75807,-11.229915 1.31843,-1.108958 1.76842,-2.677049 2.12219,-4.306406 1.71668,-0.814824 2.87833,-4.243242 1.29422,-4.530136 -0.62113,0.03274 -0.81042,-0.248183 -0.80189,-0.650107 1.39801,-8.660712 -4.06124,-12.9977259 -10.76786,-12.9560699 z'/>
            <path id='rightArm' style='opacity:1;stroke-width:0.257908'
                d='m 32.67321,36.786257 c -6.111717,0.758309 -8.987908,6.036399 -9.341087,11.073904 0,0 -0.124933,10.848687 -0.225669,16.248172 0.07571,4.809118 -2.954866,13.824526 -3.965328,14.700728 -2.654662,5.719847 -2.161346,12.696745 -3.513991,19.278585 -3.865242,5.193784 -10.7385041,14.201214 -8.0596081,14.507304 1.8395346,0.86436 2.8737661,-2.43201 4.2554731,-3.93309 -0.984602,3.81529 -3.9459711,10.28509 -2.2566905,10.50973 1.6123435,0.2815 2.5026035,-3.0474 3.5462275,-5.60949 0.149243,2.73236 -0.896544,8.28157 0.451338,8.18856 1.704215,0.23643 1.461653,-5.54446 2.192214,-8.31751 0.792761,2.39016 0.113218,8.72425 1.45073,8.09184 1.985726,0.48866 1.049258,-5.61023 1.192823,-7.96289 0.737431,1.87794 0.623933,5.78011 2.385645,5.60949 0.992112,-0.65731 0.139076,-3.87538 0.257907,-5.80292 0.25888,-1.75906 0.602178,-3.2311 0.451338,-6.38321 l -0.128954,-4.25548 c 0.807382,-2.983374 2.370584,-5.714806 3.93309,-8.446469 2.884052,-4.840606 5.806853,-9.647845 5.673965,-17.086372 0.386606,-3.912005 0.840577,-7.821943 2.488589,-9.715698 C 33.112699,57.284335 32.45341,46.94429 32.67321,36.786257 Z'/>
            <path id='leftArm' style='opacity:1;stroke-width:0.257908'
                d='m 70.691569,36.767944 c 6.11172,0.758309 8.98791,6.036399 9.34109,11.073904 0,0 0.12493,10.848687 0.22567,16.248172 -0.0757,4.809118 2.95486,13.824526 3.96532,14.700728 2.65466,5.719847 2.16135,12.696745 3.51399,19.278585 3.86525,5.193787 10.73851,14.201217 8.05961,14.507307 -1.83953,0.86436 -2.87376,-2.43201 -4.25547,-3.93309 0.9846,3.81529 3.94597,10.28509 2.25669,10.50973 -1.61234,0.2815 -2.5026,-3.0474 -3.54623,-5.60949 -0.14924,2.73236 0.89655,8.28157 -0.45134,8.18856 -1.70421,0.23643 -1.46165,-5.54446 -2.19221,-8.31751 -0.79276,2.39016 -0.11322,8.72425 -1.45073,8.09184 -1.98572,0.48866 -1.04926,-5.61023 -1.19282,-7.96289 -0.73743,1.87794 -0.62393,5.78011 -2.38565,5.60949 -0.99211,-0.65731 -0.13907,-3.87538 -0.2579,-5.80292 -0.25888,-1.75906 -0.60218,-3.2311 -0.45134,-6.38321 l 0.12895,-4.25548 c -0.80738,-2.983377 -2.37058,-5.714809 -3.93309,-8.446472 -2.88405,-4.840606 -5.80685,-9.647845 -5.67396,-17.086372 -0.38661,-3.912005 -0.80211,-7.777776 -2.45012,-9.671531 0.2498,-10.24645 0.97067,-20.788515 0.74954,-30.739351 z'/>
            <path id='torso' style='opacity:1;stroke-width:0.257908'
                d='m 34.020173,90.277885 35.667446,-0.04559 c -0.57444,-10.754461 1.35656,-37.756454 1.0199,-53.454096 l -38.009122,0.01612 c -0.699967,19.243846 2.421233,47.235926 1.321776,53.483568 z'/>
            <path id='upperLegF' style='opacity:1;stroke-width:0.257908'
                d='m 34.149127,90.148931 c -3.440964,9.587758 -4.59324,16.886829 -4.255474,22.695859 1.081273,10.6206 2.166159,22.37002 4.513381,27.98296 0.300715,4.34251 0.254277,10.76794 0.902676,13.02434 l 10.3163,0.51581 c 3.379231,-13.51 4.076177,-23.05446 5.287109,-36.236 l 1.03163,0.64477 1.03163,-0.51582 c 0.43333,12.4208 2.41643,24.06672 4.90024,35.46228 l 10.57421,0.25791 0.38686,-2.57907 0.51581,-10.18735 c 2.47551,-7.87653 4.35151,-19.6264 4.90024,-32.88321 -0.68557,-8.97671 -3.04216,-12.383379 -4.64233,-18.311433 z'/>
            <path id='rightLeg' style='opacity:1;stroke-width:0.257908'
                d='m 35.301345,153.84494 c -6.970854,14.35934 6.485101,30.51509 4.331243,41.53435 -1.629695,2.88779 -2.931453,7.4387 -1.766692,7.68225 0.440142,0.36237 0.912427,0.43545 1.413354,0.25076 0.800024,0.80605 2.043958,1.15882 3.054666,0.47872 0.790262,0.89749 1.580525,0.7036 2.370787,0.18236 0.643005,0.56329 1.335886,0.91213 2.2796,0.18237 0.899151,0.51463 1.790874,1.05117 3.282626,-0.18237 0.28474,-2.46662 -1.158418,-5.06657 -1.823679,-7.3859 -0.688465,-3.82973 -1.046301,-7.65947 -2.46197,-11.4892 -0.787937,-5.03868 0.132531,-10.20703 0.444523,-15.33032 0.13856,-3.77986 -0.0362,-7.54596 -0.991628,-11.29543 l 0.205163,-4.12608 z'/>
            <path id='leftLeg' style='opacity:1;stroke-width:0.257908'
                d='m 68.413919,153.96491 c 6.97085,14.35934 -6.53346,30.2733 -4.3796,41.29257 1.62969,2.88779 2.93145,7.4387 1.76669,7.68225 -0.44014,0.36237 -0.91243,0.43545 -1.41336,0.25076 -0.80002,0.80605 -2.04395,1.15882 -3.05466,0.47872 -0.79026,0.89749 -1.58053,0.7036 -2.37079,0.18236 -0.643,0.56329 -1.33589,0.91213 -2.2796,0.18237 -0.89915,0.51463 -1.79087,1.05117 -3.28263,-0.18237 -0.28474,-2.46662 1.15842,-5.06657 1.82368,-7.3859 0.68847,-3.82973 1.0463,-7.65947 2.46197,-11.4892 0.78794,-5.03868 -0.13253,-10.20703 -0.44452,-15.33032 -0.13856,-3.77986 0.0362,-7.54596 0.99163,-11.29543 l -0.33411,-4.62578 z'/>
        </g>
        </svg>
    </body>
</html>";
}