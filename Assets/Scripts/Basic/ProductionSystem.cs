using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;
using UnityEngine.Events;
using BuildingSystem;

namespace Basic
{
    public class ProductionSystem : MonoBehaviour
    {
        [SerializeField] private ScriptsObject.ObjectDataBaseSO database;
        public static ProductionSystem instance;
        [SerializeField] private float food;
        [SerializeField] private float wood;
        [SerializeField] private float iron;
        [SerializeField] private float dimatter;
        [SerializeField] private float stone;
        [SerializeField] private float instrument;
        private float foodChange;
        private float woodChange;
        private float ironChange;
        private float dimatterChange;
        private float stoneChange;
        private float instrumentChange;
        private float currentFood;
        private float currentWood;
        private float currentIron;
        private float currentDimatter;
        private float currentStone;
        private float currentInstrument;
        [SerializeField] private TMP_Text foodValue;
        [SerializeField] private TMP_Text woodValue;
        [SerializeField] private TMP_Text ironValue;
        [SerializeField] private TMP_Text dimatterValue;
        [SerializeField] private TMP_Text stoneValue;
        [SerializeField] private TMP_Text instrumentValue;

        [SerializeField] private TMP_Text day;
        [SerializeField] private TMP_Text hour;
        [SerializeField] private int days;
        [SerializeField] private int hours;
        [SerializeField] private int timeSpeed;
        private float hourTime;
        [SerializeField] private SceneLoader sceneLoader;
        [SerializeField] private StateSwitching stateSwitching;
        [SerializeField] private ScriptsObject.IntEventSO intEventSO;
        private int timeSpeedGear;
        [SerializeField] private UnityEvent nextDay;
        private int pause = 1;

        private void Awake()
        {
            if (instance == null)
                instance = this;
            else
            {
                Destroy(this.gameObject);
                return;
            }
        }

        private void Start()
        {
            Load();
            MapUIUpdate();
            day.text = DateConversion();
            timeSpeedGear = 1;
        }

        private void Load()
        {
            ProductionData data = (ProductionData)DataManager.instance.Load("Production");
            if (data == null) return;
            food = data.food;
            wood = data.wood;
            iron = data.iron;
            dimatter = data.dimatter;
            stone = data.stone;
            instrument = data.instrument;
            foodChange = data.foodChange;
            woodChange = data.woodChange;
            ironChange = data.ironChange;
            dimatterChange = data.dimatterChange;
            stoneChange = data.stoneChange;
            instrumentChange = data.instrumentChange;
            days = data.days;
            hours = data.hours;
            hourTime = hours;
            hour.text = "" + hours;
        }
        private void Save()
        {
            ProductionData data = new();
            data.food = food;
            data.wood = wood;
            data.iron = iron;
            data.dimatter = dimatter;
            data.stone = stone;
            data.instrument = instrument;
            data.foodChange = foodChange;
            data.woodChange = woodChange;
            data.ironChange = ironChange;
            data.dimatterChange = dimatterChange;
            data.stoneChange = stoneChange;
            data.instrumentChange = instrumentChange;
            data.days = days;
            data.hours = hours;
            DataManager.instance.Save("Production",data);
        }

        private void Update()
        {
            if (!sceneLoader.StructureJudgment(2))
            {
                hourTime += 0.5f * pause * timeSpeed * Time.deltaTime;
            }
            if (hourTime >= 24)
            {
                nextDay.Invoke();
                hourTime -= 24;
                days++;
                day.text = DateConversion();
                List<ObjectPlacerData> allData = DataManager.instance.GetAllDataOfType<ObjectPlacerData>();
                SetResourceValue(Production(allData));
                SetResourceChange(Production(allData));
                if (!sceneLoader.StructureJudgment(0))
                {
                    SetCurrentChange();
                    CurrentUIUpdate();
                }
                else
                {
                    MapUIUpdate();
                }
                Save();  
            } 
            if (hours != (int)hourTime)
            {
                hours = (int)hourTime;
                hour.text = "" + hours;
            }
        }

        private void OnEnable()
        {
            intEventSO.OnEventRaised += TimeGearChange;
        }

        private void OnDisable()
        {
            intEventSO.OnEventRaised -= TimeGearChange;
        }
        private void TimeGearChange(int i)
        {
            if (timeSpeedGear == i) return;
            if (i > 0)
            {
                stateSwitching.PlayTransition(timeSpeedGear, i);
                timeSpeedGear = i;
                timeSpeed = (int)Math.Pow(2, timeSpeedGear);
            }
            else if (i == 0)
            {
                pause = 0;
            }
            else if(i == -1)
            {
                pause = 1;
            }

        }
        public void SetCurrentChange()
        {
            ObjectPlacer objectPlacer = FindAnyObjectByType<ObjectPlacer>();
            if (objectPlacer == null) return;
            List<ObjectPlacerData> allData = new();
            ObjectPlacerData data = (ObjectPlacerData)DataManager.instance.Load(objectPlacer.GetSettlementName() + "Object");
            if (data == null) return;
            allData.Add(data);
            SetCurrentChange(Production(allData));
        }
        public void CurrentUIUpdate()
        {
            foodValue.text = $"{food}{currentFood:+0;-0}";
            woodValue.text = $"{wood}{currentWood:+0;-0}";
            ironValue.text = $"{iron}{currentIron:+0;-0}";
            dimatterValue.text = $"{dimatter}{currentDimatter:+0;-0}";
            stoneValue.text = $"{stone}{currentStone:+0;-0}";
            instrumentValue.text = $"{instrument}{currentInstrument:+0;-0}";
        }
        public void MapUIUpdate()
        {
            foodValue.text = $"{food}{foodChange:+0;-0}";
            woodValue.text = $"{wood}{woodChange:+0;-0}";
            ironValue.text = $"{iron}{ironChange:+0;-0}";
            dimatterValue.text = $"{dimatter}{dimatterChange:+0;-0}";
            stoneValue.text = $"{stone}{stoneChange:+0;-0}";
            instrumentValue.text = $"{instrument}{instrumentChange:+0;-0}";
        }

        private string DateConversion()
        {
            int years = (days + 344) / 687 + 662;
            int remainingDays = (days + 344) % 687;
            remainingDays++;
            int[] daysInMonths = new int[] { 57, 58, 57, 57, 57, 58, 57, 57, 57, 57, 58, 57 };
            int months = 1;
            for (int i = 0; i <= 12 && remainingDays > daysInMonths[i]; i++)
            {
                remainingDays -= daysInMonths[i];
                months++;
            }
            int day = remainingDays;
            string data = $"{years}-{months}-{day}";
            return data;

        }

        public List<float> GetResourceValue()
        {
            List<float> res = new List<float>
            {
                0
                , food
                , wood
                , iron
                , dimatter
                , stone
                , instrument
            };
            return res;
        }

        public void SetResourceValue(List<float> floats)
        {
            food += floats[1];
            wood += floats[2];
            iron += floats[3];
            dimatter += floats[4];
            stone += floats[5];
            instrument += floats[6];
        }

        public void SetResourceChange(List<float> floats)
        {
            foodChange = floats[1];
            woodChange = floats[2];
            ironChange = floats[3];
            dimatterChange = floats[4];
            stoneChange = floats[5];
            instrumentChange = floats[6];
        }

        private void SetCurrentChange(List<float> floats)
        {
            currentFood = floats[1];
            currentWood = floats[2];
            currentIron = floats[3];
            currentDimatter = floats[4];
            currentStone = floats[5];
            currentInstrument = floats[6];
        }

        private List<float> Production(List<ObjectPlacerData> allData)
        {
            List<float> cost = new List<float>(new float[7]);
            foreach (ObjectPlacerData data in allData)
            {
                foreach (int i in data.iDSaved)
                {
                    if (i != -1)
                    {
                        foreach (ScriptsObject.ObjectCost objectCost in database.objectData[i].ObjectCost)
                        {
                            cost[objectCost.type] -= objectCost.cost;
                        }
                        foreach (ScriptsObject.ObjectProduction objectProduction in database.objectData[i].ObjectProduction)
                        {
                            cost[objectProduction.type] += objectProduction.production; 
                        }
                        
                    }
                }
            }
            return cost;
        }
    }

}