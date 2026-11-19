/* World class for modeling the entire in-game world
 */

using Wozcs.Entities;

namespace Wozcs.Enviroment;

class World
{
    Space start;

    public World()
    {
        // RUM DAG 1
        start = AddSpace("Start");
        Space bankInvestor = AddSpace("Investor");
        Space bankMorOgFar = AddSpace("Mor og Far");
        Space bankCrowdfunding = AddSpace("Crowdfunding");
        Space kontorSlidt = AddSpace("Slidt kontor");
        Space kontorGarage = AddSpace("Mors garage");
        Space kontorFancy = AddSpace("Fancy kontor");
        Space kontor2 = AddSpace("Kontor (dag 2)");

        // RUM DAG 2
        Space leverandørCertificeret = AddSpace("Certificeret kakao");
        Space leverandørProducent = AddSpace("Direkte handel med producent");
        Space leverandørMultinational = AddSpace("Multinational koncern");
        Space produktIngenPalmeolie = AddSpace("Fri for palmeolie");
        Space produktCertificeretOlie = AddSpace("Certificeret palmeolie");
        Space produktAlmOlie = AddSpace("Palmeolie med ukendt oprindelse");
        Space emballagePlastik = AddSpace("Emballage plastik");
        Space emballagePapir = AddSpace("Emballage papir");
        Space emballageKomposterbar = AddSpace("Emballage komposterbar");
        Space kontor3 = AddSpace("Kontor (dag 3)");

        // RUM DAG 3
        // TODO: Ændre dag 3, så den matcher Lore
        Space salgskanalSupermarked = AddSpace("Supermarkedskæde");
        Space salgskanalWebshop = AddSpace("Webshop");
        Space salgskanalSpecialbutik = AddSpace("Specialbutik");
        Space marketingSoMe = AddSpace("Sociale medier");
        Space marketingStoryKakao = AddSpace("Storytelling om kakaobønderne");
        Space marketingStoryHandel = AddSpace("Storytelling om ansvarlig handel");
        Space kontor4 = AddSpace("Kontor (dag 4)");

        // RUM DAG 4
        // TODO: Dag 4 – ny historie, rum mangler
        Space kontor5 = AddSpace("Kontor (dag 5)");

        // RUM DAG 5
        // TODO: DAG 5 - ny historie, rum mangler
        Space end = AddSpace(new EndSpace("End"));

        // VALG MED EFFEKT PÅ STATS
        // TODO: Ændre så stats matcher handlinger
        // TODO: Sikre at der er 'AddEdgeWithEffect' til alle rum, som ellers mangler
        start.AddEdgeWithEffect("investor", bankInvestor, 50, 0, 0);
        start.AddEdgeWithEffect("mor-og-far", bankMorOgFar, 15, 10, 0);
        start.AddEdgeWithEffect("crowdfunding", bankCrowdfunding, 30, 30, 0);
        bankInvestor.AddEdgeWithEffect("slidt-kontor", kontorSlidt, -15, 0, 5);
        bankInvestor.AddEdgeWithEffect("mors-garage", kontorGarage, -7, 0, 1);
        bankInvestor.AddEdgeWithEffect("fancy-kontor", kontorFancy, -35, 7, 0);

        // Edges DAG 1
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

    public Space GetEntry()
    {
        return start;
    }

    Dictionary<string, Space> space = new Dictionary<string, Space>();

    Space AddSpace(string name)
    {
        return AddSpace(new Space(name));
    }

    //Bruges til underklasser af Space (fx EndSpace), som skal oprettes med 'New' først. 
    //Vi kan også bruge den til SpecialSpace 
    Space AddSpace(Space room)
    {
        space.Add(room.GetName(), room);
        return room;
    }

    public Space GetSpace(string name)
    {
        return space[name];
    }
}
