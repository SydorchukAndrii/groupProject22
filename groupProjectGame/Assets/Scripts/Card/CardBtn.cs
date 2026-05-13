using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using static SceneController;

public class CardBtn : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject CardPrefab;
    public int cardId;
    public string type;
    public string field;
    public bool isPlayerCard;

    float lastClick = 0f;
    float interval = 0.4f;

    [HideInInspector]
    public GameObject controllerObject;
    [HideInInspector]
    public SceneController controller;
    [HideInInspector]
    public GameObject tempObject;
    [HideInInspector]
    public GameObject hiderObject;

    private void Start()
    {
        controllerObject = GameObject.Find("SceneController");
        controller = controllerObject.GetComponent<SceneController>();

        tempObject = GameObject.Find("Temp");
        hiderObject = GameObject.Find("Hider");
    }

    // On Double Click
    public void OnPointerClick(PointerEventData eventData)
    {
        switch (type)
        {
            // Showed by a medic ability, pick one to summon
            case "play":
                if ((lastClick + interval) > Time.time)
                {
                    Debug.Log("Reviving card: " + cardId);

                    // 1. Знаходимо панель через компонент (найнадійніший спосіб)
                    PanelManager panel = GetComponentInParent<PanelManager>();

                    Card card = controller.GetCardStats(cardId); //
                    GameObject instantiatedCard = Instantiate(CardPrefab);
                    instantiatedCard.name = card._id.ToString();

                    // Заповнення характеристик карти
                    CardStats stats = instantiatedCard.transform.Find("Stats").GetComponent<CardStats>();
                    stats.name = card.name;
                    stats._id = card._id;
                    stats._idstr = card._idstr;
                    stats.faction = card.faction;
                    stats.unique = card.unique;
                    stats.strength = card.strength;
                    stats.row = card.row;
                    stats.ability = card.ability;

                    if (isPlayerCard)
                        instantiatedCard.tag = "Player";
                    else
                        instantiatedCard.tag = "Enemy";

                    // Очистка після вибору (видалення з відбою/колоди)
                    controller.PlayBtnCleanUp(field, cardId, isPlayerCard); //

                    instantiatedCard.transform.SetParent(tempObject.transform, false);
                    controller.selectedCard = instantiatedCard;

                    // Підсвітка поля для виставлення карти
                    controller.HighlightField(instantiatedCard.GetComponent<CardDisplay>().cardStats.GetComponent<CardStats>(), isPlayerCard); //
                    controller.SetHider(true); //

                    // 2. Закриваємо панель через знайдений об'єкт
                    if (panel != null)
                    {
                        panel.gameObject.SetActive(false);
                    }
                }
                else
                {
                    lastClick = Time.time;
                }
                break;

            // Showed by a leader ability, pick one to add to hand
            case "draw":
                if ((lastClick + interval) > Time.time)
                {
                    Debug.Log("Choosing on: " + cardId);

                    // Panel GameObject
                    GameObject PanelParent = transform.parent.parent.parent.gameObject;
                    controller.ActuallyPickCard(field, cardId, isPlayerCard);
                    PanelParent.SetActive(false);
                }
                else
                {
                    //Debug.Log("Single Click! ");
                    lastClick = Time.time;
                }
                break;

            // Заміна карт на початку гри (Мулліган)
            // Заміна карт на початку гри (Мулліган)
            case "exchange":
                if ((lastClick + interval) > Time.time)
                {
                    MainInfo info;
                    if (isPlayerCard) info = controller.PlayerInfo;
                    else info = controller.EnemyInfo;

                    if (info.CardsExchanged < 2)
                    {
                        // 1. Міняємо карту
                        controller.ExchangeCard(cardId, isPlayerCard);
                        info.CardsExchanged++;

                        // 2. Знаходимо панель
                        PanelManager panel = GetComponentInParent<PanelManager>();
                        if (panel != null)
                        {
                            // 3. ОНОВЛЮЄМО ТЕКСТ (тепер він не скинеться)
                            panel.UpdateExchangeTitle(info.CardsExchanged);

                            if (info.CardsExchanged >= 2)
                            {
                                info.CanExchange = false;
                                panel.gameObject.SetActive(false);
                            }
                            else
                            {
                                // 4. Оновлюємо карти (вже без скидання тексту всередині)
                                panel.ShowToExchange(info.HandList);
                            }
                        }
                    }
                }
                else
                {
                    lastClick = Time.time;
                }
                break;

            // Emhyr random look
            case "view":
                if ((lastClick + interval) > Time.time)
                {
                    GameObject PanelParent = transform.parent.parent.parent.gameObject;
                    controller.TurnCallBack(isPlayerCard);
                    PanelParent.SetActive(false);
                }
                else
                {
                    //Debug.Log("Single Click! ");
                    lastClick = Time.time;
                }
                break;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        // Коли мишка наведена на карту
        Card card = controller.GetCardStats(cardId);
        GameObject PanelParent = transform.parent.parent.parent.gameObject;

        if (PanelParent.GetComponent<PanelManager>() != null)
        {
            PanelParent.GetComponent<PanelManager>().ShowAbilityDescription(card.ability);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        // Коли мишка пішла з карти
        GameObject PanelParent = transform.parent.parent.parent.gameObject;

        if (PanelParent.GetComponent<PanelManager>() != null)
        {
            PanelParent.GetComponent<PanelManager>().HideAbilityDescription();
        }
    }
}