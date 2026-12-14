using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Counter : MonoBehaviour
{
    [SerializeField] private Transform[] itemSpots;  
    public int money;
    [SerializeField] private Transform[] queueSpots;  
    private List<Customer> line = new List<Customer>();

    public void Join(Customer c) => line.Add(c);
    public void Leave(Customer c) => line.Remove(c);
    public int PositionInLine(Customer c) => line.IndexOf(c);

    private bool payPressed;

    [SerializeField] private TMP_Text display;

    [SerializeField] private HotDogZone hotdogZone;
    private bool hotdogPressed;
    private bool isLoading;

    private bool serving;
    private float welcomeTimer;
    private const float WelcomeDelay = 10f;

    void OnEnable()
    {
        TimeManager.OnHourChanged += UpdateTime;   
    }

    void OnDisable()
    {
        TimeManager.OnHourChanged -= UpdateTime;
    }

    void Start()
    {
        ShowText("Welcome");
    }

    public void PressPayButton()
    {
        payPressed = true;
    }
    public void PressHotdogButton()
    {
        hotdogPressed = true;
    }
    private void ShowText(string text)
    {
        if (display != null) display.text = text;
    }

    void Update()
    {
        if (welcomeTimer > 0f)
        {
            welcomeTimer -= Time.deltaTime;
            if (welcomeTimer <= 0f && !serving)
                ShowText("Welcome");
        }
    }

    public void UpdateTime()
    {
        if (serving) return;   
        ShowText($"Time: {TimeManager.Hour:00}:{TimeManager.Minute:00}");
        welcomeTimer = WelcomeDelay;
    }

    public void LoadScene(string sceneName)
    {
        if (isLoading) return;
        isLoading = true;
        SceneManager.LoadScene((sceneName));
    }

    public IEnumerator Serve(List<GameObject> basket, bool wantsHotdog)
    {
        serving = true;
        welcomeTimer = 0f;
        var spawned = new List<PurchableItem>();

        for (int i = 0; i < basket.Count && i < itemSpots.Length; i++)
        {
            GameObject obj = Instantiate(basket[i], itemSpots[i].position, itemSpots[i].rotation);
            spawned.Add(obj.GetComponent<PurchableItem>());
        }

        HotDog dog = null;         
        hotdogPressed = false;
        payPressed = false;
        int lastKey = -1;

        while (true)
        {
            if (wantsHotdog)
            {
                if (hotdogPressed && hotdogZone.HasHotDog) dog = hotdogZone.CurrentHotDog;
                if (dog != null && hotdogZone.CurrentHotDog != dog) dog = null;
            }
            hotdogPressed = false;

            bool allScanned = spawned.TrueForAll(s => s.scanned);
            bool ready = allScanned && (!wantsHotdog || dog != null);

            if (payPressed && ready) break;
            payPressed = false;    

            int sum = 0;
            foreach (PurchableItem s in spawned)
                if (s.scanned) sum += s.price;
            if (dog != null) sum += dog.price;

            int key = sum * 8 + (allScanned ? 4 : 0) + (dog != null ? 2 : 0) + (hotdogZone.HasHotDog ? 1 : 0);
            if (key != lastKey)
            {
                lastKey = key;

                string text = $"Total: {sum}";
                if (wantsHotdog && dog == null)
                    text += hotdogZone.HasHotDog ? "\nPress the hotdog button" : "\nWants: hotdog";
                else if (ready)
                    text += "\nPress to pay";

                ShowText(text);
            }

            yield return null;
        }

        int total = 0;
        foreach (PurchableItem s in spawned)
        {
            total += s.price;
            Destroy(s.gameObject);
        }
        if (dog != null)
        {
            total += dog.price;
            Destroy(dog.gameObject);
        }

        TotalMoneyAmount.TotalMoney += total;
        ShowText("Paid!");
        yield return new WaitForSeconds(1f);
        serving = false;
        ShowText("Welcome");
    }
    public Vector3 GetSpot(int position)
    {
        if (queueSpots == null || queueSpots.Length == 0)
        {
            Debug.LogError("Counter has no Queue Spots assigned!", this);
            return transform.position;
        }

        position = Mathf.Clamp(position, 0, queueSpots.Length - 1);
        return queueSpots[position].position;
    }

 
}
