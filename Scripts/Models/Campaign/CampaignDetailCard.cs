using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CampaignDetailCard
{
    public string CampaignId { get; set; }
    public string CampaignDetailId { get; set; }
    public int CardId { get; set; }
    public string Chapter { get; set; }
    public Equipments Cards{ get; set; }
    // Constructor
    public CampaignDetailCard(string campaignId, string campaignDetailId, int cardId, string chapter)
    {
        this.CampaignId = campaignId;
        this.CampaignDetailId = campaignDetailId;
        this.CardId = cardId;
        this.Chapter = chapter;
    }
    public CampaignDetailCard(){
        
    }
}
