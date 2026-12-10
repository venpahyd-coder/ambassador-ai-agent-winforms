private void btnAsk_Click(object sender, EventArgs e)
{
    string q = txtQuestion.Text.ToLower().Trim();

    // --- DIESEL ENGINES (WITH HEATER PLUG) ---
    if (q.Contains("matador"))
    {
        lblResult.Text = "Ambassador MK1 to MK4\nDiesel Modified Matador Engine\nPre-Heat (Heater Plug) Type | Classic Heavy-Duty Torque";
    }
    else if (q.Contains("bmc"))
    {
        lblResult.Text = "Ambassador BMC Diesel\nPre-Heat (Heater Plug) Type\nVintage Diesel Engine | Classic Heavy Engine Sound";
    }
    // --- DIESEL ENGINES (DIRECT-START / NO HEATER PLUG) ---
    else if (q.Contains("isuzu") && q.Contains("diesel"))
    {
        lblResult.Text = "Ambassador Isuzu Diesel\nDirect-Start (No Heater Plug)\nSmooth Performance & Low Engine Noise";
    }
    else if (q.Contains("nissan") && q.Contains("diesel"))
    {
        lblResult.Text = "Ambassador Nissan Diesel\nDirect-Start (No Heater Plug)\nHigh Pulling Power & Strong Fuel Mileage";
    }
    // --- PETROL ENGINES ---
    else if (q.Contains("ohv"))
    {
        lblResult.Text = "Ambassador Petrol OHV (1489cc)\nClassic Petrol Engine\nSignature Vintage Exhaust Note";
    }
    else if (q.Contains("isuzu") && q.Contains("petrol"))
    {
        lblResult.Text = "Ambassador Isuzu Petrol (1800cc ISZ)\nModern Petrol Engine\nSmooth Acceleration & High Highway Speed";
    }
    else if (q.Contains("isuzu"))
    {
        lblResult.Text = "Ambassador Isuzu Variant Detected\nPlease specify: Isuzu Petrol (1800cc) or Isuzu Diesel?";
    }
    // --- BODY GENERATIONS & MODELS ---
    else if (q.Contains("classic"))
    {
        lblResult.Text = "Ambassador Classic\nRefined Traditional Body Styling";
    }
    else if (q.Contains("avigo"))
    {
        lblResult.Text = "Ambassador Avigo\nRetro-Modern Redesigned Body & Interior";
    }
    else if (q.Contains("grand"))
    {
        lblResult.Text = "Ambassador Grand\nExtended Wheelbase / Spacious Body Variant";
    }
    else if (q.Contains("nova"))
    {
        lblResult.Text = "Ambassador Nova\n1990s Redesigned Body & Dashboard";
    }
    else if (q.Contains("mk1") || q.Contains("mk2") || q.Contains("mk3") || q.Contains("mk4"))
    {
        lblResult.Text = "Ambassador MK1 to MK4\nClassic Heritage Body\nPlease specify engine type: Matador / BMC / Isuzu / Nissan?";
    }
    else if (q.Contains("ambassador"))
    {
        lblResult.Text = "Ambassador AI Agent Ready!\nPlease enter an engine or model: Matador / BMC / Isuzu Diesel / Nissan Diesel / OHV / Isuzu Petrol";
    }
    else
    {
        lblResult.Text = "Please enter 'Ambassador' followed by an engine or model:\nMatador, BMC, Isuzu, Nissan, OHV, Nova, Classic, Avigo, or Grand";
    }
}

