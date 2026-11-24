//TODO: Opret og brug SpecialSpace

namespace cs.Environment;

public class SpecialSpace : Space
{
    //Metoder,
    public string EventType { get; set; }

    public SpecialSpace(string name, string eventType) : base(name)
    {
        EventType = eventType;
    }
}
/* Eksempel på hvordan SpecialSpace kunne implementeres er at vi kan overskrive Welcome-metoden, hvis special-rum skal have et unikt udseende i terminalen
   public override void Welcome(Context context) {
       base.Welcome(context); // Vis den normale statusbar først
       Console.WriteLine($"!!! ADVARSEL: Du er trådt ind i et specialområde af typen: {EventType} !!!");}*/

/* NDP: Tænker vi gør det ligesom i World.cs, definerer alle special rooms i constructoren
    SpecialSpace slaveri            = new SpecialSpace("Slaveri", placeHolder);
    SpecialSpace greenwashing       = new SpecialSpace("Greenwashing", placeHolder);
    SpecialSpace skat               = new SpecialSpace("Skat", placeHolder);
    SpecialSpace blackmarket        = new SpecialSpace("Blackmarket", placeHolder);
    SpecialSpace sabotage           = new SpecialSpace("Sabotage", placeHolder);
    SpecialSpace konkurs            = new SpecialSpace("Konkurs", placeHolder);
    SpecialSpace madspild           = new SpecialSpace("Madspild", placeHolder);
    SpecialSpace børsen             = new SpecialSpace("Børsen", placeHolder);
    SpecialSpace nobelPris          = new SpecialSpace("Nobel Pris", placeHolder);
    SpecialSpace salmonella         = new SpecialSpace("Salmonella", placeHolder);
    SpecialSpace viralTrend         = new SpecialSpace("Viral Trend", placeHolder);
    SpecialSpace fairtradeTilbud    = new SpecialSpace("Fairtrade-Tilbud", placeHolder);
    SpecialSpace høstsvigt          = new SpecialSpace("Høstsvigt", placeHolder);
    SpecialSpace emballageskandale  = new SpecialSpace("Emballageskandale", placeHolder);
    SpecialSpace opkøbstilbud       = new SpecialSpace("Opkøbstilbud", placeHolder); */