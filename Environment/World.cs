// World class for modeling the entire in-game world

using System.Diagnostics.CodeAnalysis;

namespace cs.Environment;

class World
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
        investorFamily.SetEffect(15, 0, 0);
        investorFamily.SetLore(Path.Combine("1st-day", "investor-family.txt"));

        Space investorCrowdfunding = AddSpace("Crowdfunding");
        investorCrowdfunding.SetEffect(30, 30, 0);
        investorCrowdfunding.SetLore(Path.Combine("1st-day", "investor-crowdfunding.txt"));

        Space officeRundown = AddSpace("Slidt kontor");
        officeRundown.SetEffect(-25, -5, 0);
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
        journalistFullTransparency.SetEffect(30, 30, 0);
        journalistFullTransparency.SetLore(Path.Combine("5th-day", "journalist-full-transparency.txt"));

        Space journalistNoComment = AddSpace("Journalist no comment");
        journalistNoComment.SetEffect(30, 30, 0);
        journalistNoComment.SetLore(Path.Combine("5th-day", "journalist-no-comment.txt"));

        Space journalistPrSpin = AddSpace("Journalist PR spin");
        journalistPrSpin.SetEffect(30, 30, 0);
        journalistPrSpin.SetLore(Path.Combine("5th-day", "journalist-pr-spin.txt"));

        Space end = AddSpace(new EndSpace("End"));

        // Edges DAG 1
        start.AddEdge("Vælg investor", office1);
        office1.AddEdge("investor", investorConglomerate);
        office1.AddEdge("mor-og-far", investorFamily);
        office1.AddEdge("crowdfunding", investorCrowdfunding);
        investorConglomerate.AddEdge("slidt-kontor", officeRundown);
        investorConglomerate.AddEdge("mors-garage", officeGarage);
        investorConglomerate.AddEdge("fancy-kontor", officeFancy);
        investorFamily.AddEdge("slidt-kontor", officeRundown);
        investorFamily.AddEdge("mors-garage", officeGarage);
        investorCrowdfunding.AddEdge("slidt-kontor", officeRundown);
        investorCrowdfunding.AddEdge("mors-garage", officeGarage);
        investorCrowdfunding.AddEdge("fancy-kontor", officeFancy);
        officeRundown.AddEdge("kontor", office2);
        officeGarage.AddEdge("kontor", office2);
        officeFancy.AddEdge("kontor", office2);

        // Edges DAG 2
        office2.AddEdge("certificeret-kakao", cacaoCertified);
        office2.AddEdge("producent", cacaoEthicallySourced);
        office2.AddEdge("multinational-leverandør", cacaoConventionallySourced);
        cacaoCertified.AddEdge("ingen-palmeolie", palmOilFree);
        cacaoCertified.AddEdge("certificeret-palmeolie", palmOilCertified);
        cacaoEthicallySourced.AddEdge("ingen-palmeolie", palmOilFree);
        cacaoEthicallySourced.AddEdge("certificeret-palmeolie", palmOilCertified);
        cacaoEthicallySourced.AddEdge("palmeolie", palmOilSourceUnknown);
        cacaoConventionallySourced.AddEdge("certificeret-palmeolie", palmOilCertified);
        cacaoConventionallySourced.AddEdge("palmeolie", palmOilSourceUnknown);
        palmOilFree.AddEdge("emballage-papir", packagingPaper);
        palmOilFree.AddEdge("emballage-komposterbar", packagingCompostable);
        palmOilCertified.AddEdge("emballage-papir", packagingPaper);
        palmOilCertified.AddEdge("emballage-komposterbar", packagingCompostable);
        palmOilSourceUnknown.AddEdge("emballage-plastik", packagingPlastic);
        palmOilSourceUnknown.AddEdge("emballage-papir", packagingPaper);
        packagingPlastic.AddEdge("kontor", office3);
        packagingPaper.AddEdge("kontor", office3);
        packagingCompostable.AddEdge("kontor", office3);

        // Edges DAG 3
        office3.AddEdge("supermarkedskæde", distributionSupermarket);
        office3.AddEdge("webshop", distributionWebshop);
        office3.AddEdge("specialbutik", distributionBoutique);
        distributionSupermarket.AddEdge("sociale-medier", marketingSome);
        distributionSupermarket.AddEdge("kakaobønder-storytelling", marketingCacao);
        distributionWebshop.AddEdge("sociale-medier", marketingSome);
        distributionWebshop.AddEdge("kakaobønder-storytelling", marketingCacao);
        distributionWebshop.AddEdge("ansvarlig-handel-storytelling", marketingResponsibility);
        distributionBoutique.AddEdge("sociale-medier", marketingSome);
        distributionBoutique.AddEdge("kakaobønder-storytelling", marketingCacao);
        distributionBoutique.AddEdge("ansvarlig-handel-storytelling", marketingResponsibility);
        marketingSome.AddEdge("kontor", office4);
        marketingCacao.AddEdge("kontor", office4);
        marketingResponsibility.AddEdge("kontor", office4);

        // Edges DAG 4
        office4.AddEdge("Besøg plantage god", experienceGood);
        office4.AddEdge("Besøg plantage dårlig", experienceBad);
        office4.AddEdge("Besøg på plantage mid", experienceMid);
        
        experienceGood.AddEdge("Gør intet nyt", consequenceNon);
        experienceGood.AddEdge("Investér i lokalsamfundet", consequenceSocialInvestment);
        
        experienceBad.AddEdge("Gør intet nyt", consequenceNon);
        experienceBad.AddEdge("Investér i lokalsamfundet", consequenceSocialInvestment);
        experienceBad.AddEdge("Gå tilbage i tiden og ændr dine valg", consequenceStartOver);
        
        experienceMid.AddEdge("Gør intet nyt", consequenceNon);
        experienceMid.AddEdge("Investér i lokalsamfundet", consequenceSocialInvestment);
        experienceMid.AddEdge("Gå tilbage i tiden og ændr dine valg", consequenceStartOver);
        
        consequenceStartOver.AddEdge("Du har valgt at starte forfra", start);
        consequenceSocialInvestment.AddEdge("Kontor", office5);
        consequenceNon.AddEdge("Kontor", office5);

        // Edges DAG 5
        office5.AddEdge("CSR og åbenhed", journalistFullTransparency);
        office5.AddEdge("Ingen kommentarer", journalistNoComment);
        office5.AddEdge("Hyr et PR-bureau", journalistPrSpin);
        journalistFullTransparency.AddEdge("the-end", end);
        journalistNoComment.AddEdge("the-end", end);
        journalistPrSpin.AddEdge("the-end", end);
    }

    //Metoder, information
    public Space GetEntry() => start;
    public bool TryGetSpace(string name, [NotNullWhen(true)] out Space? room) => spaces.TryGetValue(name, out room);

    //Metoder, opbygning af verden
    Space AddSpace(string name) => AddSpace(new Space(name));

    Space AddSpace(Space room)
    {
        spaces.Add(room.GetName(), room);
        return room;
    }
}