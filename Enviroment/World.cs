/* World class for modeling the entire in-game world
 */
 using Wozcs.Entities;

 namespace Wozcs.Enviroment;

class World {
  Space start;
  
  public World () {
    Space start                     = AddSpace("Start");

    Space bankInvestor              = AddSpace("Investor");
    Space bankMorOgFar              = AddSpace("Mor og Far");
    Space bankCrowdfunding          = AddSpace("Crowdfunding");
    Space kontorSlidt               = AddSpace("Slidt kontor");
    Space kontorGarage              = AddSpace("Mors garage");
    Space kontorFancy               = AddSpace("Fancy kontor");
    new Item("Espressomaskine", "skinner i hjørnet"); // bliver ikke gemt nogen steder, se tidligere
    Space kontor2                   = AddSpace("Kontor (dag 2)");

    Space leverandørCertificeret    = new Space("Certificeret kakao"); 
    Space leverandørProducent       = new Space("Direkte handel med producent"); 
    Space leverandørMultinational   = new Space("Multinational leverandør"); 
    Space produktIngenPalmeolie     = new Space("Fri for palmeolie"); 
    Space produktCertificeret1      = new Space("Certificeret palmeolie"); 
    Space produktCertificeret2      = new Space("Certificeret palmeolie"); 
    Space produktCertificeret3      = new Space("Certificeret palmeolie"); 
    Space produktPalmeolie1         = new Space("Palmeolie"); 
    Space produktPalmeolie2         = new Space("Palmeolie"); 

    Space emballagePlastik          = new Space("Plastik emballage"); 
    Space emballagePapir            = new Space("Papir emballage"); 
    Space emballageKomposterbar     = new Space("Komposterbar emballage"); 
    Space kontor3                   = new Space("Kontor (dag 3)"); 

    Space salgskanalSupermarked     = AddSpace("Supermarkedskæde");
    Space salgskanalWebshop         = AddSpace("Webshop");
    Space salgskanalSpecialbutik    = AddSpace("Specialbutik");
    Space marketingSoMe             = AddSpace("Sociale medier");
    Space marketingStoryKakao       = AddSpace("Storytelling om kakaobønderne");
    Space marketingStoryHandel      = AddSpace("Storytelling om ansvarlig handel");
    Space kontor4                   = AddSpace("Kontor (dag 4)");

    Space nyInvestorJa              = AddSpace("Ny investor (multinational koncern): ja");
    Space nyInvestorNej             = AddSpace("Ny investor (multinational koncern): nej");
    Space bestyrelseMarkedsføring   = AddSpace("Investér i markedsføring");
    Space bestyrelseInvestorer      = AddSpace("Giv tilbage til dine investorer");
    Space bestyrelseleverandører    = AddSpace("Giv tilbage til dine leverandører");
    Space kontor5                   = AddSpace("Kontor (dag 5)");

    Space end                       = AddSpace("End");
    
   
    start.AddEdgeWithEffect("investor", bankInvestor,50,0,0);
    start.AddEdgeWithEffect("mor-og-far", bankMorOgFar,15,10,0);
    start.AddEdgeWithEffect("crowdfunding", bankCrowdfunding,30,30,0);
    bankInvestor.AddEdgeWithEffect("slidt-kontor", kontorSlidt,-15,0,5);
    bankInvestor.AddEdgeWithEffect("mors-garage", kontorGarage,-7,0,1);
    bankInvestor.AddEdgeWithEffect("fancy-kontor", kontorFancy,-35,7,0);
    bankMorOgFar.AddEdge("slidt-kontor", kontorSlidt);
    bankMorOgFar.AddEdge("mors-garage", kontorGarage);
    bankCrowdfunding.AddEdge("slidt-kontor", kontorSlidt);
    bankCrowdfunding.AddEdge("mors-garage", kontorGarage);
    bankCrowdfunding.AddEdge("fancy-kontor", kontorFancy);
    kontorSlidt.AddEdge("kontor", kontor2);
    kontorGarage.AddEdge("kontor", kontor2);
    kontorFancy.AddEdge("kontor", kontor2);
    
    kontor2.AddEdge("certificeret-kakao", leverandørCertificeret);
    kontor2.AddEdge("producent", leverandørProducent);
    kontor2.AddEdge("multinational-leverandør", leverandørMultinational);
    leverandørCertificeret.AddEdge("ingen-palmeolie", produktIngenPalmeolie);
    leverandørCertificeret.AddEdge("certificeret-palmeolie", produktCertificeret1);
    leverandørProducent.AddEdge("ingen-palmeolie", produktIngenPalmeolie);
    leverandørProducent.AddEdge("certificeret-palmeolie", produktCertificeret2);
    leverandørProducent.AddEdge("palmeolie", produktPalmeolie2);
    leverandørMultinational.AddEdge("certificeret-palmeolie", produktCertificeret3);
    leverandørMultinational.AddEdge("palmeolie", produktPalmeolie1);
    produktIngenPalmeolie.AddEdge("emballage-papir", emballagePapir);
    produktIngenPalmeolie.AddEdge("emballage-komposterbar", emballageKomposterbar);
    produktCertificeret1.AddEdge("emballage-papir", emballagePapir);
    produktCertificeret1.AddEdge("emballage-komposterbar", emballageKomposterbar);
    produktCertificeret2.AddEdge("emballage-plastik", emballagePlastik);
    produktCertificeret2.AddEdge("emballage-papir", emballagePapir);
    produktCertificeret2.AddEdge("emballage-komposterbar", emballageKomposterbar);
    produktCertificeret3.AddEdge("emballage-plastik", emballagePlastik);
    produktCertificeret3.AddEdge("emballage-papir", emballagePapir);
    produktPalmeolie1.AddEdge("emballage-plastik", emballagePlastik);
    produktPalmeolie2.AddEdge("emballage-plastik", emballagePlastik);
    produktPalmeolie2.AddEdge("emballage-papir", emballagePapir);
    emballagePlastik.AddEdge("kontor", kontor3);
    emballagePapir.AddEdge("kontor", kontor3);
    emballageKomposterbar.AddEdge("kontor", kontor3);
    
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

    kontor4.AddEdge("ja", nyInvestorJa);
    kontor4.AddEdge("nej", nyInvestorNej);
    nyInvestorJa.AddEdge("investér-i-markedsføring", bestyrelseMarkedsføring);
    nyInvestorJa.AddEdge("giv-tillbage-til-intestorer", bestyrelseInvestorer);
    nyInvestorJa.AddEdge("giv-tillbage-til-leverandører", bestyrelseleverandører);
    nyInvestorNej.AddEdge("investér-i-markedsføring", bestyrelseMarkedsføring);
    nyInvestorNej.AddEdge("giv-tillbage-til-intestorer", bestyrelseInvestorer);
    nyInvestorNej.AddEdge("giv-tillbage-til-leverandører", bestyrelseleverandører);
    bestyrelseMarkedsføring.AddEdge("kontor", kontor5);
    bestyrelseInvestorer.AddEdge("kontor", kontor5);
    bestyrelseleverandører.AddEdge("kontor", kontor5);
    
    kontor5.AddEdge("end", end);
    end.AddEdge("start", start);

 
    this.start = start;
  }
  
  public Space GetEntry () {
    return start;
  }
  Dictionary<string, Space> space = new Dictionary<string, Space>();

  Space AddSpace(string name) {
    Space room = new Space(name);
    space.Add(name, room);
    return room;
  }

  public Space GetSpace(string name) {
    return space[name];
  }
}
