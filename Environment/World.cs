using System.Diagnostics.CodeAnalysis;
using cs.Entities;

namespace cs.Environment;

class World
{
    // Felter
    readonly Dictionary<string, Space> spaces = new();
    readonly Space start;
    readonly Space bankruptcy;
    readonly StatThresholds day3Thresholds = new(Stat.Ansvarlighed, 30, 0);

    readonly StatThresholds day4Thresholds = new(Stat.Ansvarlighed, 45, 15);

    readonly StatThresholds day5Thresholds = new(Stat.Ansvarlighed, 70, 35);

    readonly StatThresholds endThresholdAnsvarlighed = new(Stat.Ansvarlighed, 70, 35);
    readonly StatThresholds endThresholdOmdømme = new(Stat.Omdømme, 60, 40);
    readonly StatThresholds endThresholdKapital = new(Stat.Kapital, 150, 50);

    // Konstruktør
    public World()
    {
        // RUM DAG 1
        start = AddSpace("Start");
        Space investorConglomerate = AddSpace("Investor");
        investorConglomerate.SetEffect(100, 5, -10);
        investorConglomerate.SetLore(Path.Combine("1st-day", "investor-conglomerate.txt"));
        Space investorFamily = AddSpace("Mor og Far");
        investorFamily.SetEffect(50, 0, 10);
        investorFamily.SetLore(Path.Combine("1st-day", "investor-family.txt"));
        Space investorCrowdfunding = AddSpace("Crowdfunding");
        investorCrowdfunding.SetEffect(70, 10, 5);
        investorCrowdfunding.SetLore(Path.Combine("1st-day", "investor-crowdfunding.txt"));
        Space officeRundown = AddSpace("Slidt kontor");
        officeRundown.SetEffect(-20, 0, 0);
        officeRundown.SetLore(Path.Combine("1st-day", "office-rundown.txt"));
        Space officeGarage = AddSpace("Mors garage");
        officeGarage.SetEffect(0, -5, -5);
        officeGarage.SetLore(Path.Combine("1st-day", "office-garage.txt"));
        Space officeFancy = AddSpace("Fancy kontor");
        officeFancy.SetEffect(-40, 10, 5);
        officeFancy.SetLore(Path.Combine("1st-day", "office-fancy.txt"));
        Space office1 = AddSpace("Kontor (dag 1)");
        office1.SetLore(Path.Combine("1st-day", "1-office.txt"));

        // RUM DAG 2
        Space cacaoCertified = AddSpace("Certificeret kakao");
        cacaoCertified.SetEffect(-40, 15, 10);
        cacaoCertified.SetLore(Path.Combine("2nd-day", "cacao-certified.txt"));
        Space cacaoEthicallySourced = AddSpace("Direkte handel med producent");
        cacaoEthicallySourced.SetEffect(-50, 5, 20);
        cacaoEthicallySourced.SetLore(Path.Combine("2nd-day", "cacao-ethically-sourced.txt"));
        Space cacaoConventionallySourced = AddSpace("Multinational koncern");
        cacaoConventionallySourced.SetEffect(-20, 0, -20);
        cacaoConventionallySourced.SetLore(Path.Combine("2nd-day", "cacao-conventionally-sourced.txt"));
        Space palmOilFree = AddSpace("Fri for palmeolie");
        palmOilFree.SetEffect(-30, 10, 5);
        palmOilFree.SetLore(Path.Combine("2nd-day", "palm-oil-free.txt"));
        Space palmOilCertified = AddSpace("Certificeret palmeolie");
        palmOilCertified.SetEffect(-20, 5, 15);
        palmOilCertified.SetLore(Path.Combine("2nd-day", "palm-oil-certified.txt"));
        Space palmOilSourceUnknown = AddSpace("Palmeolie med ukendt oprindelse");
        palmOilSourceUnknown.SetEffect(-10, -5, -15);
        palmOilSourceUnknown.SetLore(Path.Combine("2nd-day", "palm-oil-source-unknown.txt"));
        Space packagingPlastic = AddSpace("Emballage plastik");
        packagingPlastic.SetEffect(-10, -10, -10);
        packagingPlastic.SetLore(Path.Combine("2nd-day", "packaging-plastic.txt"));
        Space packagingPaper = AddSpace("Emballage papir");
        packagingPaper.SetEffect(-20, 5, 10);
        packagingPaper.SetLore(Path.Combine("2nd-day", "packaging-paper.txt"));
        Space packagingCompostable = AddSpace("Emballage komposterbar");
        packagingCompostable.SetEffect(-30, 10, 5);
        packagingCompostable.SetLore(Path.Combine("2nd-day", "packaging-compostable.txt"));
        Space office2 = AddSpace("Kontor (dag 2)");
        office2.SetLore(Path.Combine("2nd-day", "2-office.txt"));

        // RUM DAG 3
        Space distributionSupermarket = AddSpace("Supermarkedskæde");
        distributionSupermarket.SetEffect(40, 5, -5);
        distributionSupermarket.SetLore(Path.Combine("3rd-day", "distribution-supermarket.txt"));
        Space distributionWebshop = AddSpace("Webshop");
        distributionWebshop.SetEffect(30, 0, 0);
        distributionWebshop.SetLore(Path.Combine("3rd-day", "distribution-webshop.txt"));
        Space distributionBoutique = AddSpace("Specialbutik");
        distributionBoutique.SetEffect(20, 5, 10);
        distributionBoutique.SetLore(Path.Combine("3rd-day", "distribution-boutique.txt"));
        Space marketingSome = AddSpace("Sociale medier");
        marketingSome.SetEffect(-5, 5, 0);
        marketingSome.SetLore(Path.Combine("3rd-day", "marketing-some.txt"));
        Space marketingCacao = AddSpace("Storytelling om kakaobønderne");
        marketingCacao.SetEffect(-15, 15, 10);
        marketingCacao.SetLore(Path.Combine("3rd-day", "marketing-cacao.txt"));
        Space marketingResponsibility = AddSpace("Storytelling om ansvarlig handel");
        marketingResponsibility.SetEffect(-10, 10, 10);
        marketingResponsibility.SetLore(Path.Combine("3rd-day", "marketing-responsibility.txt"));
        Space office3 = AddSpace("Kontor (dag 3)");
        office3.SetLore(Path.Combine("3rd-day", "3-office.txt"));

        // RUM DAG 4
        Space experience = AddSpace(new NiveauSpace("Besøg på plantagen", day4Thresholds,
            Path.Combine("4th-day", "experience-bad.txt"),
            Path.Combine("4th-day", "experience-mid.txt"),
            Path.Combine("4th-day", "experience-good.txt")));
        Space consequenceNon = AddSpace("Consequence non");
        consequenceNon.SetEffect(0, 0, -5);
        consequenceNon.SetLore(Path.Combine("4th-day", "consequence-non.txt"));
        Space consequenceSocialInvestment = AddSpace("Consequence good");
        consequenceSocialInvestment.SetEffect(-20, 10, 20);
        consequenceSocialInvestment.SetLore(Path.Combine("4th-day", "consequence-social-investment.txt"));
        Space consequenceStartOver = AddSpace("Consequence start over");
        consequenceStartOver.SetLore(Path.Combine("4th-day", "consequence-start-over.txt"));
        Space office4 = AddSpace("Kontor (dag 4)");
        office4.SetLore(Path.Combine("4th-day", "4-office.txt"));

        // RUM DAG 5
        Space office5 = AddSpace("Kontor (dag 5)");
        office5.SetLore(Path.Combine("5th-day", "5-office.txt"));
        Space journalistFullTransparency = AddSpace("Journalist full transparency");
        journalistFullTransparency.SetEffect(-10, 10, 15);
        journalistFullTransparency.SetLore(Path.Combine("5th-day", "journalist-full-transparency.txt"));
        Space journalistNoComment = AddSpace("Journalist no comment");
        journalistNoComment.SetEffect(0, -10, 0);
        journalistNoComment.SetLore(Path.Combine("5th-day", "journalist-no-comment.txt"));
        Space journalistPrSpin = AddSpace("Journalist PR spin");
        journalistPrSpin.SetEffect(-20, 20, -10);
        journalistPrSpin.SetLore(Path.Combine("5th-day", "journalist-pr-spin.txt"));

        // SLUTNINGER
        NewsReport newsReport = new(endThresholdAnsvarlighed, endThresholdOmdømme, endThresholdKapital);
        Space endFullTransparency =
            AddSpace(new EndSpace("End full transparency", "journalist-full-trans.txt", newsReport));
        endFullTransparency.SetLore(Path.Combine("6-ending", "end-transition.txt"));
        Space endNoComment = AddSpace(new EndSpace("End no comment", "journalist-no-comment.txt", newsReport));
        endNoComment.SetLore(Path.Combine("6-ending", "end-transition.txt"));
        Space endPrSpin = AddSpace(new EndSpace("End PR spin", "journalist-pr-spin.txt", newsReport));
        endPrSpin.SetLore(Path.Combine("6-ending", "end-transition.txt"));

        bankruptcy = AddSpace(new EndSpace("End konkurs", "end-bankruptcy.txt", newsReport));

        // UDGANGE DAG 1
        start.AddEdge("Penge og kontor", office1);
        office1.AddEdge("Stor multinational investorgruppe", investorConglomerate);
        office1.AddEdge("Mor og far", investorFamily);
        office1.AddEdge("Crowdfunding", investorCrowdfunding);
        investorConglomerate.AddEdge("Slidt kontor", officeRundown);
        investorConglomerate.AddEdge("Mors garage", officeGarage);
        investorConglomerate.AddEdge("Dyrt kontor", officeFancy);
        investorFamily.AddEdge("Slidt kontor", officeRundown);
        investorFamily.AddEdge("Mors garage", officeGarage);
        investorCrowdfunding.AddEdge("Slidt kontor", officeRundown);
        investorCrowdfunding.AddEdge("Mors garage", officeGarage);
        investorCrowdfunding.AddEdge("Dyrt kontor", officeFancy);
        officeRundown.AddEdge("Kakao, palmeolie og emballage", office2);
        officeGarage.AddEdge("Kakao, palmeolie og emballage", office2);
        officeFancy.AddEdge("Kakao, palmeolie og emballage", office2);

        // UDGANGE DAG 2
        office2.AddEdge("Certificeret kakao", cacaoCertified);
        office2.AddEdge("Producent", cacaoEthicallySourced);
        office2.AddEdge("Multinational leverandør", cacaoConventionallySourced);
        cacaoCertified.AddEdge("Ingen palmeolie", palmOilFree);
        cacaoCertified.AddEdge("Certificeret palmeolie", palmOilCertified);
        cacaoEthicallySourced.AddEdge("Ingen palmeolie", palmOilFree);
        cacaoEthicallySourced.AddEdge("Certificeret palmeolie", palmOilCertified);
        cacaoEthicallySourced.AddEdge("Palmeolie", palmOilSourceUnknown);
        cacaoConventionallySourced.AddEdge("Palmeolie", palmOilSourceUnknown);
        cacaoConventionallySourced.AddEdge("Certificeret palmeolie", palmOilCertified);
        palmOilFree.AddEdge("Emballage papir", packagingPaper);
        palmOilFree.AddEdge("Emballage komposterbar", packagingCompostable);
        palmOilCertified.AddEdge("Emballage papir", packagingPaper);
        palmOilCertified.AddEdge("Emballage komposterbar", packagingCompostable);
        palmOilSourceUnknown.AddEdge("Emballage plastik", packagingPlastic);
        palmOilSourceUnknown.AddEdge("Emballage papir", packagingPaper);
        packagingPlastic.AddEdge("Salg og markedsføring", office3);
        packagingPaper.AddEdge("Salg og markedsføring", office3);
        packagingCompostable.AddEdge("Salg og markedsføring", office3);

        // UDGANGE DAG 3
        office3.AddEdge("Supermarkedskæde", distributionSupermarket);
        office3.AddEdge("Webshop", distributionWebshop);
        office3.AddEdge("Specialbutik", distributionBoutique);
        distributionSupermarket.AddEdge("Sociale medier", marketingSome);
        distributionSupermarket.AddEdge("Kakaobønder storytelling", marketingCacao,
            StatLevel.Medium, day3Thresholds);
        distributionSupermarket.AddEdge("Ansvarlig handel storytelling", marketingResponsibility,
            StatLevel.High, day3Thresholds);
        distributionWebshop.AddEdge("Sociale medier", marketingSome);
        distributionWebshop.AddEdge("Kakaobønder storytelling", marketingCacao,
            StatLevel.Medium, day3Thresholds);
        distributionWebshop.AddEdge("Ansvarlig handel storytelling", marketingResponsibility,
            StatLevel.High, day3Thresholds);
        distributionBoutique.AddEdge("Sociale medier", marketingSome);
        distributionBoutique.AddEdge("Kakaobønder storytelling", marketingCacao,
            StatLevel.Medium, day3Thresholds);
        distributionBoutique.AddEdge("Ansvarlig handel storytelling", marketingResponsibility,
            StatLevel.High, day3Thresholds);
        marketingSome.AddEdge("Besøg din kakaoplantage", office4);
        marketingCacao.AddEdge("Besøg din kakaoplantage", office4);
        marketingResponsibility.AddEdge("Besøg din kakaoplantage", office4);

        // UDGANGE DAG 4
        office4.AddEdge("Besøget på kakaoplantage", experience);
        experience.AddEdge("Investér i lokalsamfundet", consequenceSocialInvestment);
        experience.AddEdge("Gør intet nyt", consequenceNon);
        experience.AddEdge("Gå tilbage i tiden og ændr dine valg", consequenceStartOver);
        consequenceNon.AddEdge("Din startup undersøges", office5);
        consequenceSocialInvestment.AddEdge("Din startup undersøges", office5);
        consequenceStartOver.AddEdge("Du har valgt at starte forfra", start);

        // UDGANGE DAG 5
        office5.AddEdge("CSR og åbenhed", journalistFullTransparency,
            StatLevel.High, day5Thresholds);
        office5.AddEdge("Ingen kommentarer", journalistNoComment);
        office5.AddEdge("Hyr et PR-bureau", journalistPrSpin);

        journalistFullTransparency.AddEdge("Se nyhederne", endFullTransparency);
        journalistNoComment.AddEdge("Se nyhederne", endNoComment);
        journalistPrSpin.AddEdge("Se nyhederne", endPrSpin);
    }

    // Metoder, information
    public Space GetEntry() => start;
    public Space GetBankruptcy() => bankruptcy;
    public bool TryGetSpace(string name, [NotNullWhen(true)] out Space? room) => spaces.TryGetValue(name, out room);

    // Metoder, opbygning af verden
    Space AddSpace(string name) => AddSpace(new Space(name));

    Space AddSpace(Space room)
    {
        spaces.Add(room.GetName(), room);
        return room;
    }
}