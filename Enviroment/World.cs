/* World class for modeling the entire in-game world
 */
 using Wozcs.Entities;

 namespace Wozcs.Enviroment;

class World {
  Space start;
  
  public World () {
    Space start                     = new Space("Start");

    Space bankInvestor              = new Space("Investor");
    Space bankMorOgFar              = new Space("Mor og Far");
    Space bankCrowdfunding          = new Space("Crowdfunding");
    Space kontorSlidt               = new Space("Slidt kontor");
    Space kontorGarage              = new Space("Mors garage");
    Space kontorFancy = new Space("Fancy kontor");
    new Item("Espressomaskine", "skinner i hjørnet");
    Space kontor2                   = new Space("Kontor (dag 2)"); 

    Space leverandørCertificeret    = new Space("Certificeret kakao"); 
    Space leverandørProducent       = new Space("Direkte handel med producent"); 
    Space leverandørMultinational   = new Space("Multinational leverandør"); 
    Space produktIngenPalmeolie     = new Space("Fri for palmeolie"); 
    Space produktCertificeret       = new Space("Certificeret palmeolie"); 
    Space produktPalmeolie          = new Space("Palmeolie"); 
    Space emballagePlastik          = new Space("Plastik emballage"); 
    Space emballagePapir            = new Space("Papir emballage"); 
    Space emballageKomposterbar     = new Space("Komposterbar emballage"); 
    Space kontor3                   = new Space("Kontor (dag 3)"); 

    Space salgskanalSupermarked     = new Space("Supermarkedskæde"); 
    Space salgskanalWebshop         = new Space("Webshop"); 
    Space salgskanalSpecialbutik    = new Space("Specialbutik"); 
    Space marketingSoMe             = new Space("Sociale medier"); 
    Space marketingStoryKakao       = new Space("Storytelling om kakaobønderne"); 
    Space marketingStoryHandel      = new Space("Storytelling om ansvarlig handel"); 
    Space kontor4                   = new Space("Kontor (dag 4)"); 

    Space nyInvestorJa              = new Space("Ny investor (multinational koncern): ja"); 
    Space nyInvestorNej             = new Space("Ny investor (multinational koncern): nej"); 
    Space bestyrelseMarkedsføring   = new Space("Investér i markedsføring"); 
    Space bestyrelseInvestorer      = new Space("Giv tilbage til dine investorer"); 
    Space bestyrelseleverandører    = new Space("Giv tilbage til dine leverandører"); 
    Space kontor5                   = new Space("Kontor (dag 5)"); 

    Space end                       = new Space("End"); 
    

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
    
    kontor2.AddEdgeWithEffect("certificeret-kakao", leverandørCertificeret,-20,20,40);
    kontor2.AddEdgeWithEffect("producent", leverandørProducent,-10,12,20);
    kontor2.AddEdgeWithEffect("multinational-leverandør", leverandørMultinational,17,-10,-15);
    leverandørCertificeret.AddEdgeWithEffect("ingen-palmeolie", produktIngenPalmeolie,-10,20,25);
    leverandørCertificeret.AddEdgeWithEffect("certificeret-palmeolie", produktCertificeret,-7,15,15);
    leverandørProducent.AddEdgeWithEffect("ingen-palmeolie", produktIngenPalmeolie,10,-10,10);
    leverandørProducent.AddEdgeWithEffect("certificeret-palmeolie", produktCertificeret,15,-10,-15);
    leverandørProducent.AddEdgeWithEffect("palmeolie", produktPalmeolie,-5,10,10);
    leverandørMultinational.AddEdgeWithEffect("certificeret-palmeolie", produktCertificeret,-7,5,5);
    leverandørMultinational.AddEdge("palmeolie", produktPalmeolie);
    produktIngenPalmeolie.AddEdge("emballage-papir", emballagePapir);
    produktIngenPalmeolie.AddEdge("emballage-komposterbar", emballageKomposterbar);
    produktCertificeret.AddEdge("emballage-plastik", emballagePlastik);
    produktCertificeret.AddEdge("emballage-papir", emballagePapir);
    produktCertificeret.AddEdge("emballage-komposterbar", emballageKomposterbar);
    produktPalmeolie.AddEdge("emballage-plastik", emballagePlastik);
    produktPalmeolie.AddEdge("emballage-papir", emballagePapir);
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
}
