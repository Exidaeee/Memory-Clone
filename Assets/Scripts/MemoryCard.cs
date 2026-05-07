using UnityEngine;
using UnityEngine.InputSystem;

public class MemoryCard : MonoBehaviour
{
    public GameObject cardBack;
    [SerializeField] private SceneController sceneController;

    private int _id;
    public int id { 
        get { return _id; } } 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();
            Vector2 wrldPos = Camera.main.ScreenToWorldPoint(mousePos);

            RaycastHit2D ray2D = Physics2D.Raycast(wrldPos, Vector2.zero);
            if (ray2D.collider != null && ray2D.collider.gameObject == gameObject) OnClick();
        }

    }

    public void OnClick()
    {
        if (cardBack.activeSelf && sceneController.canReveal)
        {
            cardBack.SetActive(false);
            sceneController.CardReveal(this);
        }

    }
    public void SetCard( int id, Sprite image)
    {
        _id = id;
        GetComponent<SpriteRenderer> ().sprite = image;
    }

    public void Unreveal()
    {
        cardBack.SetActive(true);
    }
}
