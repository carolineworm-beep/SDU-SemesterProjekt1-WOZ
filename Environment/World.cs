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
        Space bankInvestor = AddSpace("Investor");
        bankInvestor.SetEffect(50, 0, 0);

        Space bankMorOgFar = AddSpace("Mor og Far");
        bankMorOgFar.SetEffect(10, 10, 0);

        Space bankCrowdfunding = AddSpace("Crowdfunding");
        bankCrowdfunding.SetEffect(30, 30, 0);

        Space kontorSlidt = AddSpace("Slidt kontor");
        kontorSlidt.SetEffect(-25, +5, 0);

        Space kontorGarage = AddSpace("Mors garage");
        kontorGarage.SetEffect(0, 0, 1);

        Space kontorFancy = AddSpace("Fancy kontor");
        kontorFancy.SetEffect(-38, 7, 0);

        Space kontor2 = AddSpace("Kontor (dag 2)");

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
<<<<<<< HEAD
        // TODO: Ændre dag 3, så den matcher Lore
        Space salgskanalSupermarked = AddSpace("Supermarkedskæde");
        salgskanalSupermarked.SetEffect(10, 10, 0);
        
        Space salgskanalWebshop = AddSpace("Webshop");
        salgskanalWebshop.SetEffect(-20, 0, 0);
        
        Space salgskanalSpecialbutik = AddSpace("Specialbutik");
        salgskanalSpecialbutik.SetEffect(-25, 20, 0);
        
        Space marketingSoMe = AddSpace("Sociale medier");
        marketingSoMe.SetEffect(-7, 10, 0);
        
        Space marketingStoryKakao = AddSpace("Storytelling om kakaobønderne");
        marketingStoryKakao.SetEffect(-15, 50, 0);
        
        Space marketingStoryHandel = AddSpace("Storytelling om ansvarlig handel");
        marketingStoryHandel.SetEffect(-11, 25, 15);
        
        Space kontor4 = AddSpace("Kontor (dag 4)");
        
=======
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
>>>>>>> 4bf7003e484311c990a94a4eee09a9829cd38152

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
        start.AddEdge("Penge og kontor", office1);
        office1.AddEdge("Stor multinational investorgruppe", investorConglomerate);
        office1.AddEdge("Mor-og-far", investorFamily);
        office1.AddEdge("Crowdfunding", investorCrowdfunding);
        investorConglomerate.AddEdge("Slidt-kontor", officeRundown);
        investorConglomerate.AddEdge("Mors-garage", officeGarage);
        investorConglomerate.AddEdge("Fancy-kontor", officeFancy);
        investorFamily.AddEdge("Slidt-kontor", officeRundown);
        investorFamily.AddEdge("Mors-garage", officeGarage);
        investorCrowdfunding.AddEdge("Slidt-kontor", officeRundown);
        investorCrowdfunding.AddEdge("Mors-garage", officeGarage);
        investorCrowdfunding.AddEdge("Fancy-kontor", officeFancy);
        officeRundown.AddEdge("Kakao, palmeolie og emballage", office2);
        officeGarage.AddEdge("Kakao, palmeolie og emballage", office2);
        officeFancy.AddEdge("Kakao, palmeolie og emballage", office2);

        // Edges DAG 2
        office2.AddEdge("Certificeret-kakao", cacaoCertified);
        office2.AddEdge("Producent", cacaoEthicallySourced);
        office2.AddEdge("Multinational-leverandør", cacaoConventionallySourced);
        cacaoCertified.AddEdge("Ingen-palmeolie", palmOilFree);
        cacaoCertified.AddEdge("Certificeret-palmeolie", palmOilCertified);
        cacaoEthicallySourced.AddEdge("Ingen-palmeolie", palmOilFree);
        cacaoEthicallySourced.AddEdge("Certificeret-palmeolie", palmOilCertified);
        cacaoEthicallySourced.AddEdge("Palmeolie", palmOilSourceUnknown);
        cacaoConventionallySourced.AddEdge("Certificeret-palmeolie", palmOilCertified);
        cacaoConventionallySourced.AddEdge("Palmeolie", palmOilSourceUnknown);
        palmOilFree.AddEdge("Emballage-papir", packagingPaper);
        palmOilFree.AddEdge("Emballage-komposterbar", packagingCompostable);
        palmOilCertified.AddEdge("Emballage-papir", packagingPaper);
        palmOilCertified.AddEdge("Emballage-komposterbar", packagingCompostable);
        palmOilSourceUnknown.AddEdge("Emballage-plastik", packagingPlastic);
        palmOilSourceUnknown.AddEdge("Emballage-papir", packagingPaper);
        packagingPlastic.AddEdge("Salg og markedsføring", office3);
        packagingPaper.AddEdge("Salg og markedsføring", office3);
        packagingCompostable.AddEdge("Salg og markedsføring", office3);

        // Edges DAG 3
        office3.AddEdge("Supermarkedskæde", distributionSupermarket);
        office3.AddEdge("Webshop", distributionWebshop);
        office3.AddEdge("Specialbutik", distributionBoutique);
        distributionSupermarket.AddEdge("Sociale-medier", marketingSome);
        distributionSupermarket.AddEdge("Kakaobønder-storytelling", marketingCacao);
        distributionWebshop.AddEdge("Sociale-medier", marketingSome);
        distributionWebshop.AddEdge("Kakaobønder-storytelling", marketingCacao);
        distributionWebshop.AddEdge("Ansvarlig-handel-storytelling", marketingResponsibility);
        distributionBoutique.AddEdge("Sociale-medier", marketingSome);
        distributionBoutique.AddEdge("Kakaobønder-storytelling", marketingCacao);
        distributionBoutique.AddEdge("Ansvarlig-handel-storytelling", marketingResponsibility);
        marketingSome.AddEdge("Besøg din kakaoplantage", office4);
        marketingCacao.AddEdge("Besøg din kakaoplantage", office4);
        marketingResponsibility.AddEdge("Besøg din kakaoplantage", office4);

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
        consequenceSocialInvestment.AddEdge("Din startup undersøges", office5);
        consequenceNon.AddEdge("Din startup undersøges", office5);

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