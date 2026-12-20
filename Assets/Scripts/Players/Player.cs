using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Linq;
using TTT.Common;
using TTT.Core;
using TTT.GameObjects;
using TTT.Map;
using TTT.Measures;
using TTT.Node;
using TTT.System;
using UnityEngine;

namespace TTT.Players
{
    [Serializable]
    public abstract partial class Player
    {
        [Title("Meta Information"), ShowInInspector]
        public PlayerMeta Meta { get; private set; }

        [VerticalGroup("Property"), ShowInInspector]
        public float HP { get; private set; }
        [VerticalGroup("Property"), ShowInInspector]
        public float Power { get; private set; }
        [VerticalGroup("Property"), ShowInInspector]
        public int PlayerID { get; private set; }
        [VerticalGroup("Property"), ShowInInspector]
        public Color SymbolColor { get; private set; }

        public PlaceAttribute PlaceAttribute { get; private set; }

        // Measures
        public Measure SimpleAttackMeasure { get; private set; }
        public Measure[] Skills { get; private set; }

        public Player(PlayerMeta playerMeta)
        {
            Meta = playerMeta;
        }

        public void Initialize(int id)
        {
            PlayerID = id;

            Power = Meta.Power;
            HP = Meta.HP;
            
            // Attribute
            PlaceAttribute = Meta.PlaceAttribute.Clone() as PlaceAttribute;
            SimpleAttackMeasure = Meta.SimplePlaceActionMeta.Build() as Measure;
            SymbolColor = Meta.SymbolColor;

            Skills = new Measure[Meta.Skills.Length];
            for (int i = 0; i < Meta.Skills.Length; i++) Skills[i] = Meta.Skills[i].Build();
        }
        public abstract Measure EvaluateAttackMeasure();

        public void SetRendererSymbol(Material material)
        {
            // Todo
        }

        public Symbol MakeSymbol(long id = 0)
        {
            var instance = UltimatePrefabManager.Instance.Instantiate<Symbol>(id);
            instance.GetComponent<Renderer>().material.color = SymbolColor;
            return instance;
        }

        public virtual List<UICell> GetTargetCells(int want, int seed)
        {
            // Random 
            Board board = UltimateGamePlay.Instance.UIBoard.Board;
            List<Cell> freeCells = board.GetAllCell().Where(cell => cell.IsEnabled && !cell.IsAssigned).ToList();
            freeCells.Shuffle(seed);
            var cells = freeCells.Take(want).ToList();
            return cells.Select(c => UltimateGamePlay.Instance.UIBoard.CellToUICell[c]).ToList();
        }
    }
}
