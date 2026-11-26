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
        // TODO: SetEffect til alle rum, så valgene påvirker stat
        Space leverandørCertificeret = AddSpace("Certificeret kakao");
        leverandørCertificeret.SetEffect(-35, 20, 40); // Eller 10? Ikke sikker.
        
        Space leverandørProducent = AddSpace("Direkte handel med producent");
        leverandørProducent.SetEffect(-23, 10, 20);
        
        Space leverandørMultinational = AddSpace("Multinational koncern");
        leverandørMultinational.SetEffect(20, -10, -15); // Plus penge her??
        
        Space produktIngenPalmeolie = AddSpace("Fri for palmeolie");
        produktIngenPalmeolie.SetEffect(-27, 20, 25);
        
        Space produktCertificeretOlie = AddSpace("Certificeret palmeolie");
        produktCertificeretOlie.SetEffect(-15, 15, 15);
        
        Space produktAlmOlie = AddSpace("Palmeolie med ukendt oprindelse");
        produktAlmOlie.SetEffect(10, -10, -10);
        
        Space emballagePlastik = AddSpace("Emballage plastik");
        emballagePlastik.SetEffect(10, -10, -15);
        
        Space emballagePapir = AddSpace("Emballage papir");
        emballagePapir.SetEffect(-17, 10, 10);
        
        Space emballageKomposterbar = AddSpace("Emballage komposterbar");
        emballageKomposterbar.SetEffect(-23, 15, 5);
        
        Space kontor3 = AddSpace("Kontor (dag 3)");

        // RUM DAG 3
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
        

        // RUM DAG 4
        // TODO: Dag 4 – ny historie, rum mangler
        Space kontor5 = AddSpace("Kontor (dag 5)");

        // RUM DAG 5
        // TODO: DAG 5 - ny historie, rum mangler
        Space end = AddSpace(new EndSpace("End"));

        // Edges DAG 1
        start.AddEdge("investor", bankInvestor);
        start.AddEdge("mor-og-far", bankMorOgFar);
        start.AddEdge("crowdfunding", bankCrowdfunding);
        bankInvestor.AddEdge("slidt-kontor", kontorSlidt);
        bankInvestor.AddEdge("mors-garage", kontorGarage);
        bankInvestor.AddEdge("fancy-kontor", kontorFancy);
        bankMorOgFar.AddEdge("slidt-kontor", kontorSlidt);
        bankMorOgFar.AddEdge("mors-garage", kontorGarage);
        bankCrowdfunding.AddEdge("slidt-kontor", kontorSlidt);
        bankCrowdfunding.AddEdge("mors-garage", kontorGarage);
        bankCrowdfunding.AddEdge("fancy-kontor", kontorFancy);
        kontorSlidt.AddEdge("kontor", kontor2);
        kontorGarage.AddEdge("kontor", kontor2);
        kontorFancy.AddEdge("kontor", kontor2);

        // Edges DAG 2
        kontor2.AddEdge("certificeret-kakao", leverandørCertificeret);
        kontor2.AddEdge("producent", leverandørProducent);
        kontor2.AddEdge("multinational-leverandør", leverandørMultinational);
        leverandørCertificeret.AddEdge("ingen-palmeolie", produktIngenPalmeolie);
        leverandørCertificeret.AddEdge("certificeret-palmeolie", produktCertificeretOlie);
        leverandørProducent.AddEdge("ingen-palmeolie", produktIngenPalmeolie);
        leverandørProducent.AddEdge("certificeret-palmeolie", produktCertificeretOlie);
        leverandørProducent.AddEdge("palmeolie", produktAlmOlie);
        leverandørMultinational.AddEdge("certificeret-palmeolie", produktCertificeretOlie);
        leverandørMultinational.AddEdge("palmeolie", produktAlmOlie);
        produktIngenPalmeolie.AddEdge("emballage-papir", emballagePapir);
        produktIngenPalmeolie.AddEdge("emballage-komposterbar", emballageKomposterbar);
        produktCertificeretOlie.AddEdge("emballage-papir", emballagePapir);
        produktCertificeretOlie.AddEdge("emballage-komposterbar", emballageKomposterbar);
        produktAlmOlie.AddEdge("emballage-plastik", emballagePlastik);
        produktAlmOlie.AddEdge("emballage-papir", emballagePapir);
        emballagePlastik.AddEdge("kontor", kontor3);
        emballagePapir.AddEdge("kontor", kontor3);
        emballageKomposterbar.AddEdge("kontor", kontor3);

        // Edges DAG 3
        kontor3.AddEdge("supermarkedskæde", salgskanalSupermarked);
        kontor3.AddEdge("webshop", salgskanalWebshop);
        kontor3.AddEdge("specialbutik", salgskanalSpecialbutik);
        salgskanalSupermarked.AddEdge("sociale-medier", marketingSoMe);
        salgskanalSupermarked.AddEdge("kakaobønder-storytelling", marketingStoryKakao);
        salgskanalWebshop.AddEdge("sociale-medier", marketingSoMe);
        salgskanalWebshop.AddEdge("kakaobønder-storytelling", marketingStoryKakao);
        salgskanalWebshop.AddEdge("ansvarlig-handel-storytelling", marketingStoryHandel);
        salgskanalSpecialbutik.AddEdge("sociale-medier", marketingSoMe);
        salgskanalSpecialbutik.AddEdge("kakaobønder-storytelling", marketingStoryKakao);
        salgskanalSpecialbutik.AddEdge("ansvarlig-handel-storytelling", marketingStoryHandel);
        marketingSoMe.AddEdge("kontor", kontor4);
        marketingStoryKakao.AddEdge("kontor", kontor4);
        marketingStoryHandel.AddEdge("kontor", kontor4);

        // Edges DAG 4
        kontor4.AddEdge("dag-5", kontor5);

        // Edges DAG 5
        kontor5.AddEdge("the-end", end);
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