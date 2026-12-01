// World class for modeling the entire in-game world

using System.Diagnostics.CodeAnalysis;

namespace cs.Environment;
// Har gjort den public til StartupColorHandler, føles lowkey ulovligt
public class World
{
    //Felter
    Dictionary<string, Space> spaces = new();
    Space start;

    //Constructor
    public World()
    {
        // RUM DAG 1
        start = AddSpace("Start");
        Space investorConglomerate = AddSpace("Investor");
        investorConglomerate.SetEffect(50, 0, 0);
        investorConglomerate.SetLore(Path.Combine("1st-day", "investor-conglomerate.txt"));
        Space investorFamily = AddSpace("Mor og Far");
        investorFamily.SetEffect(10, 10, 0);
        investorFamily.SetLore(Path.Combine("1st-day", "investor-family.txt"));
        Space investorCrowdfunding = AddSpace("Crowdfunding");
        investorCrowdfunding.SetEffect(30, 30, 0);
        investorCrowdfunding.SetLore(Path.Combine("1st-day", "investor-crowdfunding.txt"));
        Space officeRundown = AddSpace("Slidt kontor");
        officeRundown.SetEffect(-25, 5, 0);
        officeRundown.SetLore(Path.Combine("1st-day", "office-rundown.txt"));
        Space officeGarage = AddSpace("Mors garage");
        officeGarage.SetEffect(0, 0, 1);
        officeGarage.SetLore(Path.Combine("1st-day", "office-garage.txt"));
        Space officeFancy = AddSpace("Fancy kontor");
        officeFancy.SetEffect(-38, 7, 0);
        officeFancy.SetLore(Path.Combine("1st-day", "office-fancy.txt"));
        Space office1 = AddSpace("Kontor (dag 1)");
        office1.SetLore(Path.Combine("1st-day", "1-office.txt"));

        // RUM DAG 2
        Space cacaoCertified = AddSpace("Certificeret kakao");
        cacaoCertified.SetEffect(-35, 20, 40);
        cacaoCertified.SetLore(Path.Combine("2nd-day", "cacao-certified.txt"));
        Space cacaoEthicallySourced = AddSpace("Direkte handel med producent");
        cacaoEthicallySourced.SetEffect(-23, 10, 20);
        cacaoEthicallySourced.SetLore(Path.Combine("2nd-day", "cacao-ethically-sourced.txt"));
        Space cacaoConventionallySourced = AddSpace("Multinational koncern");
        cacaoConventionallySourced.SetEffect(20, -10, -15);
        cacaoConventionallySourced.SetLore(Path.Combine("2nd-day", "cacao-conventionally-sourced.txt"));
        Space palmOilFree = AddSpace("Fri for palmeolie");
        palmOilFree.SetEffect(-27, 20, 25);
        palmOilFree.SetLore(Path.Combine("2nd-day", "palm-oil-free.txt"));
        Space palmOilCertified = AddSpace("Certificeret palmeolie");
        palmOilCertified.SetEffect(-15, 15, 15);
        palmOilCertified.SetLore(Path.Combine("2nd-day", "palm-oil-certified.txt"));
        Space cspalmOilCertified = AddSpace("Certificeret palmeolie ");
        cspalmOilCertified.SetEffect(-15, 15, 15);
        cspalmOilCertified.SetLore(Path.Combine("2nd-day", "palm-oil-certified.txt"));
        Space palmOilSourceUnknown = AddSpace("Palmeolie med ukendt oprindelse");
        palmOilSourceUnknown.SetEffect(10, -10, -10);
        palmOilSourceUnknown.SetLore(Path.Combine("2nd-day", "palm-oil-source-unknown.txt"));
        Space packagingPlastic = AddSpace("Emballage plastik");
        packagingPlastic.SetEffect(10, -10, -15);
        packagingPlastic.SetLore(Path.Combine("2nd-day", "packaging-plastic.txt"));
        Space packagingPaper = AddSpace("Emballage papir");
        packagingPaper.SetEffect(-17, 10, 10);
        packagingPaper.SetLore(Path.Combine("2nd-day", "packaging-paper.txt"));
        Space packagingCompostable = AddSpace("Emballage komposterbar");
        packagingCompostable.SetEffect(-23, 15, 5);
        packagingCompostable.SetLore(Path.Combine("2nd-day", "packaging-compostable.txt"));
        Space office2 = AddSpace("Kontor (dag 2)");
        office2.SetLore(Path.Combine("2nd-day", "2-office.txt"));

        // RUM DAG 3
        Space distributionSupermarket = AddSpace("Supermarkedskæde");
        distributionSupermarket.SetEffect(10, 10, 0);
        distributionSupermarket.SetLore(Path.Combine("3rd-day", "distribution-supermarket.txt"));
        Space distributionWebshop = AddSpace("Webshop");
        distributionWebshop.SetEffect(-20, 0, 0);
        distributionWebshop.SetLore(Path.Combine("3rd-day", "distribution-webshop.txt"));
        Space distributionBoutique = AddSpace("Specialbutik");
        distributionBoutique.SetEffect(-25, 20, 0);
        distributionBoutique.SetLore(Path.Combine("3rd-day", "distribution-boutique.txt"));
        Space marketingSome = AddSpace("Sociale medier");
        marketingSome.SetEffect(-7, 10, 0);
        marketingSome.SetLore(Path.Combine("3rd-day", "marketing-some.txt"));
        Space marketingCacao = AddSpace("Storytelling om kakaobønderne");
        marketingCacao.SetEffect(-15, 0, 50);
        marketingCacao.SetLore(Path.Combine("3rd-day", "marketing-cacao.txt"));
        Space marketingResponsibility = AddSpace("Storytelling om ansvarlig handel");
        marketingResponsibility.SetEffect(-11, 25, 15);
        marketingResponsibility.SetLore(Path.Combine("3rd-day", "marketing-responsibility.txt"));
        Space office3 = AddSpace("Kontor (dag 3)");
        office3.SetLore(Path.Combine("3rd-day", "3-office.txt"));

        // RUM DAG 4
        Space experienceGood = AddSpace("Experience good");
        experienceGood.SetEffect(30, 30, 0);
        experienceGood.SetLore(Path.Combine("4th-day", "experience-good.txt"));
        Space experienceMid = AddSpace("Experience mid");
        experienceMid.SetEffect(30, 30, 0);
        experienceMid.SetLore(Path.Combine("4th-day", "experience-mid.txt"));
        Space experienceBad = AddSpace("Experience bad");
        experienceBad.SetEffect(30, 30, 0);
        experienceBad.SetLore(Path.Combine("4th-day", "experience-bad.txt"));
        Space consequenceNon = AddSpace("Consequence non");
        consequenceNon.SetEffect(30, 30, 0);
        consequenceNon.SetLore(Path.Combine("4th-day", "consequence-non.txt"));
        Space consequenceSocialInvestment = AddSpace("Consequence good");
        consequenceSocialInvestment.SetEffect(30, 30, 0);
        consequenceSocialInvestment.SetLore(Path.Combine("4th-day", "consequence-social-investment.txt"));
        Space consequenceStartOver = AddSpace("Consequence start over");
        consequenceStartOver.SetEffect(30, 30, 0);
        consequenceStartOver.SetLore(Path.Combine("4th-day", "consequence-start-over.txt"));
        Space office4 = AddSpace("Kontor (dag 4)");
        office4.SetLore(Path.Combine("4th-day", "4-office.txt"));

        // RUM DAG 5
        Space office5 = AddSpace("Kontor (dag 5)");
        office5.SetLore(Path.Combine("5th-day", "5-office.txt"));
        Space journalistFullTransparency = AddSpace("Journalist full transparency");
        journalistFullTransparency.SetEffect(0, 0, 0);
        journalistFullTransparency.SetLore(Path.Combine("5th-day", "journalist-full-transparency.txt"));
        Space journalistNoComment = AddSpace("Journalist no comment");
        journalistNoComment.SetEffect(0, 0, 0);
        journalistNoComment.SetLore(Path.Combine("5th-day", "journalist-no-comment.txt"));
        Space journalistPrSpin = AddSpace("Journalist PR spin");
        journalistPrSpin.SetEffect(-25, 15, 0);
        journalistPrSpin.SetLore(Path.Combine("5th-day", "journalist-pr-spin.txt"));
        Space endFullTransGood = AddSpace(new EndSpace("End full transparency good"));
        endFullTransGood.SetEffect(30, 30, 0);
        endFullTransGood.SetLore(Path.Combine("6-ending", "journalist-full-trans-good.txt"));
        Space endFullTransMid = AddSpace(new EndSpace("End full transparency mid"));
        endFullTransMid.SetEffect(10, 7, 0);
        endFullTransMid.SetLore(Path.Combine("6-ending", "journalist-full-trans-mid.txt"));
        Space endFullTransBad = AddSpace(new EndSpace("End full transparency bad"));
        endFullTransBad.SetEffect(-30, -30, 0);
        endFullTransBad.SetLore(Path.Combine("6-ending", "journalist-full-trans-bad.txt"));
        Space endNoComment = AddSpace(new EndSpace("End no comment"));
        endNoComment.SetEffect(0, -20, 0);
        endNoComment.SetLore(Path.Combine("6-ending", "end-no-comment.txt"));
        Space endPrSpin = AddSpace(new EndSpace("End PR spin"));
        endPrSpin.SetEffect(-25, 15, 0);
        endPrSpin.SetLore(Path.Combine("6-ending", "end-pr-spin.txt"));
        
        

        // Edges DAG 1
        start.AddEdge(1, "Penge og kontor", office1);
        office1.AddEdge(1, "Stor multinational investorgruppe", investorConglomerate);
        office1.AddEdge(2, "Mor-og-far", investorFamily);
        office1.AddEdge(3, "Crowdfunding", investorCrowdfunding);
        investorConglomerate.AddEdge(1, "Slidt-kontor", officeRundown);
        investorConglomerate.AddEdge(2, "Mors-garage", officeGarage);
        investorConglomerate.AddEdge(3, "Fancy-kontor", officeFancy);
        investorFamily.AddEdge(1, "Slidt-kontor", officeRundown);
        investorFamily.AddEdge(2, "Mors-garage", officeGarage);
        investorCrowdfunding.AddEdge(1, "Slidt-kontor", officeRundown);
        investorCrowdfunding.AddEdge(2, "Mors-garage", officeGarage);
        investorCrowdfunding.AddEdge(3, "Fancy-kontor", officeFancy);
        officeRundown.AddEdge(1, "Kakao, palmeolie og emballage", office2);
        officeGarage.AddEdge(1, "Kakao, palmeolie og emballage", office2);
        officeFancy.AddEdge(1, "Kakao, palmeolie og emballage", office2);

        // Edges DAG 2
        office2.AddEdge(1, "Certificeret-kakao", cacaoCertified);
        office2.AddEdge(2, "Producent", cacaoEthicallySourced);
        office2.AddEdge(3, "Multinational-leverandør", cacaoConventionallySourced);
        cacaoCertified.AddEdge(1, "Ingen-palmeolie", palmOilFree);
        cacaoCertified.AddEdge(2, "Certificeret-palmeolie", palmOilCertified);
        cacaoEthicallySourced.AddEdge(1, "Ingen-palmeolie", palmOilFree);
        cacaoEthicallySourced.AddEdge(2, "Certificeret-palmeolie", palmOilCertified);
        cacaoEthicallySourced.AddEdge(3, "Palmeolie", palmOilSourceUnknown);
        cacaoConventionallySourced.AddEdge(2, "Certificeret-palmeolie ", cspalmOilCertified);
        cacaoConventionallySourced.AddEdge(3, "Palmeolie", palmOilSourceUnknown);
        palmOilFree.AddEdge(2, "Emballage-papir", packagingPaper);
        palmOilFree.AddEdge(3, "Emballage-komposterbar", packagingCompostable);
        palmOilCertified.AddEdge(2, "Emballage-papir", packagingPaper);
        palmOilCertified.AddEdge(3, "Emballage-komposterbar", packagingCompostable);
        cspalmOilCertified.AddEdge(2, "Emballage-papir", packagingPaper);
        palmOilSourceUnknown.AddEdge(1, "Emballage-plastik", packagingPlastic);
        palmOilSourceUnknown.AddEdge(2, "Emballage-papir", packagingPaper);
        packagingPlastic.AddEdge(1, "Salg og markedsføring", office3);
        packagingPaper.AddEdge(1, "Salg og markedsføring", office3);
        packagingCompostable.AddEdge(1, "Salg og markedsføring", office3);

        // Edges DAG 3
        office3.AddEdge(1, "Supermarkedskæde", distributionSupermarket);
        office3.AddEdge(2, "Webshop", distributionWebshop);
        office3.AddEdge(3, "Specialbutik", distributionBoutique);

        // Manglende edges er rykket til StartupColorHandler
        
        marketingSome.AddEdge(1, "Besøg din kakaoplantage", office4);
        marketingCacao.AddEdge(1, "Besøg din kakaoplantage", office4);
        marketingResponsibility.AddEdge(1, "Besøg din kakaoplantage", office4);

        // Edges DAG 4
        // Manglende edges er rykket til StartupColorHandler
        
        experienceGood.AddEdge(1, "Investér i lokalsamfundet", consequenceSocialInvestment);
        experienceGood.AddEdge(2, "Gør intet nyt", consequenceNon);
        experienceGood.AddEdge(3, "Gå tilbage i tiden og ændr dine valg", consequenceStartOver);
        experienceMid.AddEdge(1, "Investér i lokalsamfundet", consequenceSocialInvestment);
        experienceMid.AddEdge(2, "Gør intet nyt", consequenceNon);
        experienceMid.AddEdge(3, "Gå tilbage i tiden og ændr dine valg", consequenceStartOver);
        experienceBad.AddEdge(1, "Investér i lokalsamfundet", consequenceSocialInvestment);
        experienceBad.AddEdge(2, "Gør intet nyt", consequenceNon);
        experienceBad.AddEdge(3, "Gå tilbage i tiden og ændr dine valg", consequenceStartOver);
        consequenceNon.AddEdge(1, "Din startup undersøges", office5);
        consequenceSocialInvestment.AddEdge(1, "Din startup undersøges", office5);
        consequenceStartOver.AddEdge(1, "Du har valgt at starte forfra", start);

        // Edges DAG 5
        office5.AddEdge(1, "CSR og åbenhed", journalistFullTransparency);
        office5.AddEdge(2, "Ingen kommentarer", journalistNoComment);
        office5.AddEdge(3, "Hyr et PR-bureau", journalistPrSpin);
        //journalistFullTransparency.AddEdge(1, "the-end", end);
        journalistNoComment.AddEdge(1, "End no comment", endNoComment);
        journalistPrSpin.AddEdge(1, "End PR spin", endPrSpin);


        }

    //Metoder, information
    public Space GetEntry() => start;
    public Space GetSpace(string name) => spaces[name];
    public bool TryGetSpace(string name, [NotNullWhen(true)] out Space? room) => spaces.TryGetValue(name, out room);

    //Metoder, opbygning af verden
    Space AddSpace(string name) => AddSpace(new Space(name));

    Space AddSpace(Space room)
    {
        spaces.Add(room.GetName(), room);
        return room;
    }
}