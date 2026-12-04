using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class CardDropHandler : MonoBehaviour, IDropHandler
{
    public GameObject TeamsObject;
    public string PositionId;
    public string CardId;
    public double CardPower;
    public System.Action OnDropEnd;

    public void OnDrop(PointerEventData eventData)
    {
        // gọi async method nhưng không await
        _ = HandleDropAsync(eventData);
    }
    public async Task HandleDropAsync(PointerEventData eventData)
    {
        CardDragHandler draggedCard = eventData.pointerDrag.GetComponent<CardDragHandler>();
        TextMeshProUGUI powerText = TeamsObject.transform.Find("DictionaryCards/PowerText").GetComponent<TextMeshProUGUI>();
        if (draggedCard != null)
        {
            // Kiểm tra xem liệu có texture được gán không
            RawImage positionImage = gameObject.transform.Find("Image").GetComponent<RawImage>();
            if (positionImage != null)
            {
                positionImage.texture = draggedCard.cardTexture;
                // Debug.Log("Card dropped: " + draggedCard.gameObject.name + " at position: " + gameObject.name);
            }
            object obj = draggedCard.obj;
            string position = draggedCard.mainPosition + "-" + PositionId;
            double currentPower = UserSession.CurrentUserPower;
            if (obj is Equipments cardHero)
            {
                if (!string.IsNullOrEmpty(CardId))
                {
                    await UserCardHeroesService.Create().UpdateTeamUserCardHeroAsync(UserSession.CurrentUserId, null, null, CardId);
                    await UserCardHeroesService.Create().UpdateTeamUserCardHeroAsync(UserSession.CurrentUserId, draggedCard.team_id, position, cardHero.Id);
                    if (cardHero.Power >= CardPower)
                    {
                        double diffPower = cardHero.Power - CardPower;
                        double updatedPower = currentPower + diffPower;

                        await UserService.Create().UpdateUserPowerAsync(UserSession.CurrentUserId, updatedPower);
                        UserSession.CurrentUserPower = updatedPower;

                        FindObjectOfType<PowerController>().ShowPower(currentPower, diffPower, 1);
                    }
                    else
                    {
                        double diffPower = CardPower - cardHero.Power;
                        double updatedPower = currentPower - diffPower;

                        await UserService.Create().UpdateUserPowerAsync(UserSession.CurrentUserId, updatedPower);
                        UserSession.CurrentUserPower = updatedPower;

                        FindObjectOfType<PowerController>().ShowPower(currentPower, diffPower, 0);
                    }
                }
                else
                {
                    await UserCardHeroesService.Create().UpdateTeamUserCardHeroAsync(UserSession.CurrentUserId, draggedCard.team_id, position, cardHero.Id);
                    double updatedPower = currentPower + cardHero.Power;
                    await UserService.Create().UpdateUserPowerAsync(UserSession.CurrentUserId, updatedPower);
                    UserSession.CurrentUserPower = updatedPower;

                    FindObjectOfType<PowerController>().ShowPower(currentPower, cardHero.Power, 1);
                }
            }
            else if (obj is CardCaptains cardCaptain)
            {
                if (!string.IsNullOrEmpty(CardId))
                {
                    await UserCardCaptainsService.Create().UpdateTeamUserCardCaptainAsync(UserSession.CurrentUserId, null, null, CardId);
                    await UserCardCaptainsService.Create().UpdateTeamUserCardCaptainAsync(UserSession.CurrentUserId, draggedCard.team_id, position, cardCaptain.Id);
                    if (cardCaptain.Power >= CardPower)
                    {
                        double diffPower = cardCaptain.Power - CardPower;
                        double updatedPower = currentPower + diffPower;

                        await UserService.Create().UpdateUserPowerAsync(UserSession.CurrentUserId, updatedPower);
                        UserSession.CurrentUserPower = updatedPower;

                        FindObjectOfType<PowerController>().ShowPower(currentPower, diffPower, 1);
                    }
                    else
                    {
                        double diffPower = CardPower - cardCaptain.Power;
                        double updatedPower = currentPower - diffPower;

                        await UserService.Create().UpdateUserPowerAsync(UserSession.CurrentUserId, updatedPower);
                        UserSession.CurrentUserPower = updatedPower;

                        FindObjectOfType<PowerController>().ShowPower(currentPower, diffPower, 0);
                    }
                }
                else
                {
                    await UserCardCaptainsService.Create().UpdateTeamUserCardCaptainAsync(UserSession.CurrentUserId, draggedCard.team_id, position, cardCaptain.Id);
                    double updatedPower = currentPower + cardCaptain.Power;
                    await UserService.Create().UpdateUserPowerAsync(UserSession.CurrentUserId, updatedPower);
                    UserSession.CurrentUserPower = updatedPower;

                    FindObjectOfType<PowerController>().ShowPower(currentPower, cardCaptain.Power, 1);
                }
            }
            else if (obj is CardColonels cardColonel)
            {
                if (!string.IsNullOrEmpty(CardId))
                {
                    await UserCardColonelsService.Create().UpdateTeamUserCardColonelAsync(UserSession.CurrentUserId, null, null, CardId);
                    await UserCardColonelsService.Create().UpdateTeamUserCardColonelAsync(UserSession.CurrentUserId, draggedCard.team_id, position, cardColonel.Id);
                    if (cardColonel.Power >= CardPower)
                    {
                        double diffPower = cardColonel.Power - CardPower;
                        double updatedPower = currentPower + diffPower;

                        await UserService.Create().UpdateUserPowerAsync(UserSession.CurrentUserId, updatedPower);
                        UserSession.CurrentUserPower = updatedPower;

                        FindObjectOfType<PowerController>().ShowPower(currentPower, diffPower, 1);
                    }
                    else
                    {
                        double diffPower = CardPower - cardColonel.Power;
                        double updatedPower = currentPower - diffPower;

                        await UserService.Create().UpdateUserPowerAsync(UserSession.CurrentUserId, updatedPower);
                        UserSession.CurrentUserPower = updatedPower;

                        FindObjectOfType<PowerController>().ShowPower(currentPower, diffPower, 0);
                    }
                }
                else
                {
                    await UserCardColonelsService.Create().UpdateTeamUserCardColonelAsync(UserSession.CurrentUserId, draggedCard.team_id, position, cardColonel.Id);
                    double updatedPower = currentPower + cardColonel.Power;
                    await UserService.Create().UpdateUserPowerAsync(UserSession.CurrentUserId, updatedPower);
                    UserSession.CurrentUserPower = updatedPower;

                    FindObjectOfType<PowerController>().ShowPower(currentPower, cardColonel.Power, 1);
                }
            }
            else if (obj is CardGenerals cardGeneral)
            {
                if (!string.IsNullOrEmpty(CardId))
                {
                    await UserCardGeneralsService.Create().UpdateTeamUserCardGeneralAsync(UserSession.CurrentUserId, null, null, CardId);
                    await UserCardGeneralsService.Create().UpdateTeamUserCardGeneralAsync(UserSession.CurrentUserId, draggedCard.team_id, position, cardGeneral.Id);
                    if (cardGeneral.Power >= CardPower)
                    {
                        double diffPower = cardGeneral.Power - CardPower;
                        double updatedPower = currentPower + diffPower;

                        await UserService.Create().UpdateUserPowerAsync(UserSession.CurrentUserId, updatedPower);
                        UserSession.CurrentUserPower = updatedPower;

                        FindObjectOfType<PowerController>().ShowPower(currentPower, diffPower, 1);
                    }
                    else
                    {
                        double diffPower = CardPower - cardGeneral.Power;
                        double updatedPower = currentPower - diffPower;

                        await UserService.Create().UpdateUserPowerAsync(UserSession.CurrentUserId, updatedPower);
                        UserSession.CurrentUserPower = updatedPower;

                        FindObjectOfType<PowerController>().ShowPower(currentPower, diffPower, 0);
                    }
                }
                else
                {
                    await UserCardGeneralsService.Create().UpdateTeamUserCardGeneralAsync(UserSession.CurrentUserId, draggedCard.team_id, position, cardGeneral.Id);
                    double updatedPower = currentPower + cardGeneral.Power;
                    await UserService.Create().UpdateUserPowerAsync(UserSession.CurrentUserId, updatedPower);
                    UserSession.CurrentUserPower = updatedPower;

                    FindObjectOfType<PowerController>().ShowPower(currentPower, cardGeneral.Power, 1);
                }
            }
            else if (obj is CardAdmirals cardAdmiral)
            {
                if (!string.IsNullOrEmpty(CardId))
                {
                    await UserCardAdmiralsService.Create().UpdateTeamUserCardAdmiralAsync(UserSession.CurrentUserId, null, null, CardId);
                    await UserCardAdmiralsService.Create().UpdateTeamUserCardAdmiralAsync(UserSession.CurrentUserId, draggedCard.team_id, position, cardAdmiral.Id);
                    if (cardAdmiral.Power >= CardPower)
                    {
                        double diffPower = cardAdmiral.Power - CardPower;
                        double updatedPower = currentPower + diffPower;

                        await UserService.Create().UpdateUserPowerAsync(UserSession.CurrentUserId, updatedPower);
                        UserSession.CurrentUserPower = updatedPower;

                        FindObjectOfType<PowerController>().ShowPower(currentPower, diffPower, 1);
                    }
                    else
                    {
                        double diffPower = CardPower - cardAdmiral.Power;
                        double updatedPower = currentPower - diffPower;

                        await UserService.Create().UpdateUserPowerAsync(UserSession.CurrentUserId, updatedPower);
                        UserSession.CurrentUserPower = updatedPower;

                        FindObjectOfType<PowerController>().ShowPower(currentPower, diffPower, 0);
                    }
                }
                else
                {
                    await UserCardAdmiralsService.Create().UpdateTeamUserCardAdmiralAsync(UserSession.CurrentUserId, draggedCard.team_id, position, cardAdmiral.Id);
                    double updatedPower = currentPower + cardAdmiral.Power;
                    await UserService.Create().UpdateUserPowerAsync(UserSession.CurrentUserId, updatedPower);
                    UserSession.CurrentUserPower = updatedPower;

                    FindObjectOfType<PowerController>().ShowPower(currentPower, cardAdmiral.Power, 1);
                }
            }
            else if (obj is CardMonsters cardMonster)
            {
                if (!string.IsNullOrEmpty(CardId))
                {
                    await UserCardMonstersService.Create().UpdateTeamUserCardMonsterAsync(UserSession.CurrentUserId, null, null, CardId);
                    await UserCardMonstersService.Create().UpdateTeamUserCardMonsterAsync(UserSession.CurrentUserId, draggedCard.team_id, position, cardMonster.Id);
                    if (cardMonster.Power >= CardPower)
                    {
                        double diffPower = cardMonster.Power - CardPower;
                        double updatedPower = currentPower + diffPower;

                        await UserService.Create().UpdateUserPowerAsync(UserSession.CurrentUserId, updatedPower);
                        UserSession.CurrentUserPower = updatedPower;

                        FindObjectOfType<PowerController>().ShowPower(currentPower, diffPower, 1);
                    }
                    else
                    {
                        double diffPower = CardPower - cardMonster.Power;
                        double updatedPower = currentPower - diffPower;

                        await UserService.Create().UpdateUserPowerAsync(UserSession.CurrentUserId, updatedPower);
                        UserSession.CurrentUserPower = updatedPower;

                        FindObjectOfType<PowerController>().ShowPower(currentPower, diffPower, 0);
                    }
                }
                else
                {
                    await UserCardMonstersService.Create().UpdateTeamUserCardMonsterAsync(UserSession.CurrentUserId, draggedCard.team_id, position, cardMonster.Id);
                    double updatedPower = currentPower + cardMonster.Power;
                    await UserService.Create().UpdateUserPowerAsync(UserSession.CurrentUserId, updatedPower);
                    UserSession.CurrentUserPower = updatedPower;

                    FindObjectOfType<PowerController>().ShowPower(currentPower, cardMonster.Power, 1);
                }
            }
            else if (obj is CardMilitaries cardMilitary)
            {
                if (!string.IsNullOrEmpty(CardId))
                {
                    await UserCardMilitariesService.Create().UpdateTeamUserCardMilitaryAsync(UserSession.CurrentUserId, null, null, CardId);
                    await UserCardMilitariesService.Create().UpdateTeamUserCardMilitaryAsync(UserSession.CurrentUserId, draggedCard.team_id, position, cardMilitary.Id);
                    if (cardMilitary.Power >= CardPower)
                    {
                        double diffPower = cardMilitary.Power - CardPower;
                        double updatedPower = currentPower + diffPower;

                        await UserService.Create().UpdateUserPowerAsync(UserSession.CurrentUserId, updatedPower);
                        UserSession.CurrentUserPower = updatedPower;

                        FindObjectOfType<PowerController>().ShowPower(currentPower, diffPower, 1);
                    }
                    else
                    {
                        double diffPower = CardPower - cardMilitary.Power;
                        double updatedPower = currentPower - diffPower;

                        await UserService.Create().UpdateUserPowerAsync(UserSession.CurrentUserId, updatedPower);
                        UserSession.CurrentUserPower = updatedPower;

                        FindObjectOfType<PowerController>().ShowPower(currentPower, diffPower, 0);
                    }
                }
                else
                {
                    await UserCardMilitariesService.Create().UpdateTeamUserCardMilitaryAsync(UserSession.CurrentUserId, draggedCard.team_id, position, cardMilitary.Id);
                    double updatedPower = currentPower + cardMilitary.Power;
                    await UserService.Create().UpdateUserPowerAsync(UserSession.CurrentUserId, updatedPower);
                    UserSession.CurrentUserPower = updatedPower;

                    FindObjectOfType<PowerController>().ShowPower(currentPower, cardMilitary.Power, 1);
                }
            }
            else if (obj is CardSpells cardSpell)
            {
                if (!string.IsNullOrEmpty(CardId))
                {
                    await UserCardSpellsService.Create().UpdateTeamUserCardSpellAsync(UserSession.CurrentUserId, null, null, CardId);
                    await UserCardSpellsService.Create().UpdateTeamUserCardSpellAsync(UserSession.CurrentUserId, draggedCard.team_id, position, cardSpell.Id);
                    if (cardSpell.Power >= CardPower)
                    {
                        double diffPower = cardSpell.Power - CardPower;
                        double updatedPower = currentPower + diffPower;

                        await UserService.Create().UpdateUserPowerAsync(UserSession.CurrentUserId, updatedPower);
                        UserSession.CurrentUserPower = updatedPower;

                        FindObjectOfType<PowerController>().ShowPower(currentPower, diffPower, 1);
                    }
                    else
                    {
                        double diffPower = CardPower - cardSpell.Power;
                        double updatedPower = currentPower - diffPower;

                        await UserService.Create().UpdateUserPowerAsync(UserSession.CurrentUserId, updatedPower);
                        UserSession.CurrentUserPower = updatedPower;

                        FindObjectOfType<PowerController>().ShowPower(currentPower, diffPower, 0);
                    }
                }
                else
                {
                    await UserCardSpellsService.Create().UpdateTeamUserCardSpellAsync(UserSession.CurrentUserId, draggedCard.team_id, position, cardSpell.Id);
                    double updatedPower = currentPower + cardSpell.Power;
                    await UserService.Create().UpdateUserPowerAsync(UserSession.CurrentUserId, updatedPower);
                    UserSession.CurrentUserPower = updatedPower;

                    FindObjectOfType<PowerController>().ShowPower(currentPower, cardSpell.Power, 1);
                }
            }
        }
        OnDropEnd.Invoke();
    }

}
