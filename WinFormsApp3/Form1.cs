using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.IO;

namespace DOTA_CHESS__release_v1._0_
{
    public partial class Form1 : Form
    {
        private Game game;
        private Map gameMap;
        private TurnManager turnManager;
        private AIController aiController;
        private AbilityService abilityService;
        private DraftManager draftManager;
        private Logging logging;

        private Unit selectedHero = null;
        private bool giveMode = false;
        private string selectedAbilityKey = null;

        private Dictionary<string, Image> heroIcons = new Dictionary<string, Image>();
        private Image mapBackground;
        
        // Динамически вычисляются размеры ячейки
        private int mapCellWidth = 40;
        private int mapCellHeight = 40;

        // Спавн-зоны как в Доте (фонтаны) - МАСШТАБИРОВАНЫ НА 2x для 20x20 карты
        private Point[] RADIANT_SPAWN = new[] 
{ 
    new Point(1, 18), new Point(2, 18), 
    new Point(1, 19), new Point(2, 19)
};

    private Point[] DIRE_SPAWN = new[]
    {
    new Point(17, 0), new Point(18, 0),
    new Point(17, 1), new Point(18, 1)
};

    public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;
            LoadHeroIcons();
            LoadMapBackground();
            InitializeGame();
            StartMatchFromDraft();
        }

        private void LoadHeroIcons()
        {
            string basePath = @"C:\Users\Минлин Михаил\Desktop\Курсовая\Сурсы\heroes\";
            
            var heroFiles = new Dictionary<string, string>
            {
                { "drow", "drow.png" },
                { "sniper", "sniper.png" },
                { "sven", "sven.png" },
                { "viper", "viper.png" },
                { "crystal", "CM.png" },
                { "tide", "tide.png" },
                { "axe", "axe-player.png" },
                { "lion", "lion.png" }
            };

            foreach (var hero in heroFiles)
            {
                string path = Path.Combine(basePath, hero.Value);
                if (File.Exists(path))
                {
                    try
                    {
                        heroIcons[hero.Key] = Image.FromFile(path);
                    }
                    catch { }
                }
            }
        }

        private void LoadMapBackground()
        {
            string mapPath = @"C:\Users\Минлин Михаил\Desktop\Курсовая\Сурсы\игровое поле.jpg";
            if (File.Exists(mapPath))
            {
                try
                {
                    mapBackground = Image.FromFile(mapPath);
                }
                catch { }
            }
        }

        private void CalculateCellSizes()
        {
            // Проверяем, что gameMap уже инициализирован
            if (gameMap == null || panelCenterMap == null)
                return;

            // Получаем размеры панели карты
            int panelWidth = panelCenterMap.ClientSize.Width;
            int panelHeight = panelCenterMap.ClientSize.Height;

            // Защита от деления на ноль
            if (panelWidth <= 0 || panelHeight <= 0)
                return;

            // Делим на количество ячеек карты (20x20)
            mapCellWidth = panelWidth / gameMap.width;
            mapCellHeight = panelHeight / gameMap.height;

            // Защита от нулевых значений
            if (mapCellWidth <= 0) mapCellWidth = 40;
            if (mapCellHeight <= 0) mapCellHeight = 40;
        }

        public void InitializeGame()
        {
            logging = new Logging();
            game = new Game();
            
            // Добавляем двух игроков
            var playerHuman = new Player { name = "Player", isAI = false };
            var playerComputer = new Player { name = "AI", isAI = true };
            game.players.Add(playerHuman);
            game.players.Add(playerComputer);
            
            gameMap = new Map(20, 20);  // ← ИЗМЕНЕНО НА 20x20
            
            turnManager = new TurnManager();
            abilityService = new AbilityService(gameMap, logging);
            aiController = new AIController(gameMap, abilityService, logging);
            
            var heroPools = new[] { "axe", "sniper", "sven", "viper", "crystal", "lion", "tide", "drow" };
            draftManager = new DraftManager(heroPools, 4);
        }

        public void StartMatchFromDraft()
        {
            var playerHeroes = draftManager.PlayerPicks;
            var enemyHeroes = draftManager.EnemyPicks;

            var playerObj = game.players[0]; // Человек
            var enemyObj = game.players[1];  // ИИ

            // Спавним игроков в Radiant-зоне
            int spawnIdx = 0;
            foreach (var heroName in playerHeroes)
            {
                var unit = HeroFactory.CreateHero(heroName, playerObj, GetAbilityByName);
                if (unit != null && spawnIdx < RADIANT_SPAWN.Length)
                {
                    gameMap.AddUnit(unit, RADIANT_SPAWN[spawnIdx]);
                    spawnIdx++;
                }
            }

            // Спавним ИИ в Dire-зоне
            spawnIdx = 0;
            foreach (var heroName in enemyHeroes)
            {
                var unit = HeroFactory.CreateHero(heroName, enemyObj, GetAbilityByName);
                if (unit != null && spawnIdx < DIRE_SPAWN.Length)
                {
                    gameMap.AddUnit(unit, DIRE_SPAWN[spawnIdx]);
                    spawnIdx++;
                }
            }

            turnManager.OnTurnStarted += OnTurnStarted;
            turnManager.OnRoundReset += OnRoundReset;
            turnManager.InitializeOrder(gameMap.allUnits);
            turnManager.NextUnit();
            InvalidateAllPanels();
        }

        private Ability GetAbilityByName(string abilityName)
        {
            switch (abilityName.ToLower())
            {
                case "culling":
                    return new Ability("culling", "Culling Blade", 3,
                        new int[] { 75, 85, 100 },
                        new float[] { 10f, 12f, 15f },
                        new int[] { 30, 40, 50 });

                case "snipe":
                    return new Ability("snipe", "Выстрел", 4,
                        new int[] { 40, 45, 50, 60 },
                        new float[] { 4f, 4.5f, 5f, 6f },
                        new int[] { 40, 60, 80, 100 });

                case "viper_poison":
                    return new Ability("viper_poison", "Яд гадюки", 4,
                        new int[] { 50, 55, 60, 70 },
                        new float[] { 5f, 5.5f, 6f, 7f },
                        new int[] { 10, 15, 20, 25 },
                        new float[] { 6f, 7f, 8f, 10f });

                case "sven_stun":
                    return new Ability("sven_stun", "Удар Свена", 3,
                        new int[] { 60, 70, 85 },
                        new float[] { 7f, 8f, 9f },
                        new int[] { 50, 70, 90 },
                        new float[] { 1.5f, 2f, 2.5f });

                case "crystal_heal":
                    return new Ability("crystal_heal", "Исцеление", 4,
                        new int[] { 55, 60, 70, 80 },
                        new float[] { 6f, 6.5f, 7f, 8f },
                        new int[] { 40, 60, 80, 100 });

                case "lion_nuke":
                    return new Ability("lion_nuke", "Огненный взрыв", 4,
                        new int[] { 70, 80, 90, 100 },
                        new float[] { 5f, 5.5f, 6f, 7f },
                        new int[] { 80, 100, 120, 150 },
                        new float[] { 1.5f, 1.5f, 2f, 2f });

                case "tide_ravage":
                    return new Ability("tide_ravage", "Опустошение", 3,
                        new int[] { 80, 90, 100 },
                        new float[] { 8f, 9f, 10f },
                        new int[] { 60, 80, 100 },
                        new float[] { 3f, 3.5f, 4f });

                case "drow_shot":
                    return new Ability("drow_shot", "Ледяная стрела", 4,
                        new int[] { 45, 50, 55, 65 },
                        new float[] { 4f, 4.5f, 5f, 6f },
                        new int[] { 50, 70, 90, 110 },
                        new float[] { 0.2f, 0.25f, 0.3f, 0.4f });

                default:
                    return null;
            }
        }

        private void InvalidateAllPanels()
        {
            panelLeftAbilities?.Invalidate();
            panelCenterMap?.Invalidate();
            panelRightLogs?.Invalidate();
            panelBottomHeroes?.Invalidate();
        }

        // ========== EVENTS ==========

        private void OnTurnStarted(Unit unit)
        {
            if (unit == null) return;
            if (unit.owner != null && unit.owner.isAI)
            {
                aiController.ExecuteUnit(unit);
                turnManager.ConsumeAction(unit);
                turnManager.NextUnit();
                return;
            }

            selectedHero = unit;
            InvalidateAllPanels();
        }

        private void OnRoundReset()
        {
            logging?.AddEvents(TypeEvent.GameStart, "Новый раунд — действия восстановлены.");
            InvalidateAllPanels();
        }

        private void BtnEndTurn_Click(object sender, EventArgs e)
        {
            if (selectedHero != null)
            {
                turnManager?.ConsumeAction(selectedHero);
                turnManager?.NextUnit();
                InvalidateAllPanels();
            }
        }

        private void BtnGiveTurn_Click(object sender, EventArgs e)
        {
            giveMode = !giveMode;
            if (btnGiveTurn != null)
                btnGiveTurn.Text = giveMode ? "Отдать: ON" : "Отдать Шаг";
        }


        private void PanelRightLogs_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(Color.DarkGray);
            e.Graphics.DrawString("ЛОГИ", new Font("Arial", 12, FontStyle.Bold), Brushes.White, 10, 10);

            if (logging != null)
            {
                var lines = logging.TakeLastEvents(20);
                int y = 40;
                foreach (var line in lines)
                {
                    e.Graphics.DrawString(line, new Font("Consolas", 8), Brushes.White, 8, y);
                    y += 14;
                }
            }
        }

        private void PanelLeftAbilities_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(Color.LightGray);
            e.Graphics.DrawString("СПОСОБНОСТИ", new Font("Arial", 11, FontStyle.Bold), Brushes.Black, 10, 10);

            if (selectedHero == null)
            {
                e.Graphics.DrawString("Герой не выбран", new Font("Arial", 9), Brushes.Gray, 10, 50);
                return;
            }

            int y = 45;
            e.Graphics.DrawString($"Герой: {selectedHero.name}", new Font("Arial", 10, FontStyle.Bold), Brushes.DarkBlue, 10, y);
            e.Graphics.DrawString($"HP: {selectedHero.hp}/{selectedHero.hpMax}", new Font("Arial", 8), Brushes.Red, 10, y + 22);
            e.Graphics.DrawString($"Мана: {selectedHero.mana}/{selectedHero.manaMax}", new Font("Arial", 8), Brushes.Blue, 10, y + 38);
            e.Graphics.DrawString($"Ходов: {selectedHero.actionPoints}", new Font("Arial", 8, FontStyle.Bold), Brushes.Green, 10, y + 54);

            y = 120;

            if (selectedHero.Abilities != null && selectedHero.Abilities.Count > 0)
            {
                e.Graphics.DrawString("Умения:", new Font("Arial", 9, FontStyle.Bold), Brushes.Black, 10, y);
                y += 25;

                foreach (var ability in selectedHero.Abilities)
                {
                    Rectangle btnRect = new Rectangle(10, y, 250, 35);
                    
                    Color bgColor = selectedAbilityKey == ability.Key ? Color.LightBlue : Color.WhiteSmoke;
                    e.Graphics.FillRectangle(new SolidBrush(bgColor), btnRect);
                    e.Graphics.DrawRectangle(Pens.Black, btnRect);

                    string abilityText = $"{ability.Name} Lv{ability.Level}/{ability.MaxLevel}";
                    e.Graphics.DrawString(abilityText, new Font("Arial", 9), Brushes.Black, btnRect.X + 8, btnRect.Y + 4);

                    string cdText = ability.CooldownRemaining > 0f ? $"{ability.CooldownRemaining:F0}s" : "Ready";
                    e.Graphics.DrawString(cdText, new Font("Arial", 8, FontStyle.Bold), Brushes.Green, btnRect.X + 8, btnRect.Y + 20);

                    y += 40;
                }
            }
            else
            {
                e.Graphics.DrawString("Нет способностей", new Font("Arial", 9), Brushes.Gray, 10, y);
            }
        }

        private void PanelLeftAbilities_MouseClick(object sender, MouseEventArgs e)
        {
            if (selectedHero == null) return;

            int startY = 120 + 25;
            int abilityIndex = (e.Y - startY) / 40;

            if (abilityIndex < 0 || abilityIndex >= selectedHero.Abilities.Count) return;

            var ability = selectedHero.Abilities[abilityIndex];

            if (e.Button == MouseButtons.Right)
            {
                if (selectedHero.abilityPoints > 0 && ability.Level < ability.MaxLevel)
                {
                    ability.LevelUp();
                    selectedHero.abilityPoints--;
                    logging?.AddEvents(TypeEvent.PlayerAction, $"{ability.Name} повышен до {ability.Level}");
                }
                else
                    logging?.AddEvents(TypeEvent.Error, "Нет очков или способность макс. уровня.");
                panelLeftAbilities.Invalidate();
                return;
            }

            selectedAbilityKey = selectedAbilityKey == ability.Key ? null : ability.Key;
            panelLeftAbilities.Invalidate();
        }

        private void PanelCenterMap_Paint(object sender, PaintEventArgs e)
        {
            // Вычисляем размеры ячеек
            CalculateCellSizes();

            // Рисуем фон
            if (mapBackground != null)
            {
                e.Graphics.DrawImage(mapBackground, 0, 0, panelCenterMap.ClientSize.Width, panelCenterMap.ClientSize.Height);
            }
            else
            {
                e.Graphics.Clear(Color.White);
            }

            // Сетка полностью по размеру панели (20x20)
            for (int x = 0; x < gameMap.width; x++)
            {
                for (int y = 0; y < gameMap.height; y++)
                {
                    int cellX = x * mapCellWidth;
                    int cellY = y * mapCellHeight;

                    Rectangle cellRect = new Rectangle(cellX, cellY, mapCellWidth, mapCellHeight);
                    e.Graphics.DrawRectangle(Pens.White, cellRect);
                }
            }

            // Юниты БЕЗ имен
            foreach (var unit in gameMap.allUnits)
            {
                if (!unit.alive) continue;

                int drawX = unit.position.X * mapCellWidth + 2;
                int drawY = unit.position.Y * mapCellHeight + 2;
                Rectangle unitRect = new Rectangle(drawX, drawY, mapCellWidth - 4, mapCellHeight - 4);

                if (heroIcons.ContainsKey(unit.name.ToLower()))
                {
                    e.Graphics.DrawImage(heroIcons[unit.name.ToLower()], unitRect);
                }
                else
                {
                    Color unitColor = (unit.owner != null && unit.owner.isAI) ? Color.Red : Color.Blue;
                    e.Graphics.FillEllipse(new SolidBrush(unitColor), unitRect);
                }

                if (unit == selectedHero)
                {
                    e.Graphics.DrawRectangle(new Pen(Color.Lime, 3), 
                        new Rectangle(unit.position.X * mapCellWidth, 
                                      unit.position.Y * mapCellHeight, 
                                      mapCellWidth, 
                                      mapCellHeight));
                }
            }
        }

        private void PanelCenterMap_MouseClick(object sender, MouseEventArgs e)
        {
            PanelCenterMap_MouseClick_Handler(sender, e);
        }

        private void PanelCenterMap_MouseClick_Handler(object sender, MouseEventArgs e)
        {
            try
            {
                CalculateCellSizes();
                
                int cellX = e.X / mapCellWidth;
                int cellY = e.Y / mapCellHeight;

                if (cellX < 0 || cellY < 0 || cellX >= gameMap.width || cellY >= gameMap.height) return;

                var target = gameMap.cells[cellX, cellY];

                if (selectedHero == null)
                {
                    if (target != null && target.owner != null && !target.owner.isAI && 
                        target.owner == game.players[0])
                    {
                        selectedHero = target;
                        logging?.AddEvents(TypeEvent.PlayerAction, $"Выбран: {selectedHero.name}");
                        InvalidateAllPanels();
                    }
                    return;
                }

                if (!string.IsNullOrEmpty(selectedAbilityKey))
                {
                    var ability = selectedHero.GetAbility(selectedAbilityKey);
                    if (ability == null) { logging?.AddEvents(TypeEvent.Error, "Способность не найдена"); selectedAbilityKey = null; InvalidateAllPanels(); return; }
                    if (target == null) { logging?.AddEvents(TypeEvent.Error, "Выберите юнита"); selectedAbilityKey = null; return; }
                    if (!ability.IsReady()) { logging?.AddEvents(TypeEvent.Warning, $"{ability.Name} на перезарядке"); selectedAbilityKey = null; return; }
                    if (selectedHero.mana < ability.CurrentManaCost) { logging?.AddEvents(TypeEvent.Warning, "Недостаточно маны"); selectedAbilityKey = null; return; }

                    abilityService?.UseAbility(selectedHero, ability, target);
                    turnManager?.ConsumeAction(selectedHero);
                    selectedAbilityKey = null;
                    InvalidateAllPanels();
                    return;
                }

                if (target == null)
                {
                    if (selectedHero.actionPoints <= 0) { logging?.AddEvents(TypeEvent.Warning, "Нет действий"); return; }
                    
                    Point dest = new Point(cellX, cellY);
                    Point next = FindNextStepBFS(selectedHero.position, dest);
                    
                    if (next != selectedHero.position && gameMap.MoveUnit(selectedHero, next))
                    {
                        logging?.AddEvents(TypeEvent.UnitMove, $"→ {selectedHero.name} → ({next.X},{next.Y})");
                        turnManager?.ConsumeAction(selectedHero);
                        InvalidateAllPanels();
                    }
                    return;
                }

                if (target.owner != null && target.owner.isAI != selectedHero.owner.isAI)
                {
                    float d = Distance(selectedHero.position, target.position);
                    if (d <= 1.5f)
                    {
                        var atk = new Game().AttackUnit(selectedHero, target);
                        if (atk.damageDealt > 0) 
                            logging?.AddEvents(TypeEvent.UnitDamage, $"⚔️ {selectedHero.name} → {target.name} ({atk.damageDealt})");
                        if (atk.defenderDead) 
                        { 
                            logging?.AddEvents(TypeEvent.UnitDeath, $"💀 {target.name} повержен"); 
                            gameMap.RemoveUnit(target); 
                        }
                        turnManager?.ConsumeAction(selectedHero);
                        InvalidateAllPanels();
                    }
                    return;
                }

                if (target.owner == selectedHero.owner)
                {
                    selectedHero = target;
                    InvalidateAllPanels();
                }
            }
            catch (Exception ex)
            {
                logging?.AddEvents(TypeEvent.Error, "Ошибка: " + ex.Message);
            }
        }

        private void PanelBottomHeroes_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(Color.LightGray);

            if (draftManager != null && !draftManager.IsDraftComplete)
            {
                e.Graphics.DrawString("DRAFT: выбирайте героев", new Font("Arial", 11, FontStyle.Bold), Brushes.Black, 10, 8);

                int x = 20, y = 35, boxSize = 70, spacing = 12;

                foreach (var heroKey in draftManager.Pool)
                {
                    Rectangle heroBox = new Rectangle(x, y, boxSize, boxSize);
                    
                    if (heroIcons.ContainsKey(heroKey.ToLower()))
                    {
                        e.Graphics.DrawImage(heroIcons[heroKey.ToLower()], heroBox);
                    }
                    else
                    {
                        e.Graphics.FillRectangle(Brushes.Gray, heroBox);
                        e.Graphics.DrawRectangle(Pens.Black, heroBox);
                    }

                    e.Graphics.DrawString(heroKey.ToUpper(), new Font("Arial", 7, FontStyle.Bold), Brushes.Black, x + 2, y + boxSize + 2);

                    x += boxSize + spacing;
                    if (x + boxSize > panelBottomHeroes.ClientSize.Width - 20) 
                    { 
                        x = 20; 
                        y += boxSize + 28; 
                    }
                }

                int infoY = panelBottomHeroes.ClientSize.Height - 50;
                e.Graphics.DrawString("Вы: " + string.Join(", ", draftManager.PlayerPicks), new Font("Arial", 8), Brushes.Black, 10, infoY);
                e.Graphics.DrawString("ИИ: " + string.Join(", ", draftManager.EnemyPicks), new Font("Arial", 8), Brushes.Black, 10, infoY + 18);

                return;
            }

            e.Graphics.DrawString("ГЕРОИ", new Font("Arial", 11, FontStyle.Bold), Brushes.Black, 10, 8);

            int heroX = 20, heroY = 35;

            foreach (var unit in gameMap.allUnits)
            {
                if (!unit.alive) continue;

                Rectangle heroBox = new Rectangle(heroX, heroY, 75, 100);

                Color bgColor = (unit.owner != null && unit.owner.isAI) ? Color.LightCoral : Color.LightBlue;
                e.Graphics.FillRectangle(new SolidBrush(bgColor), heroBox);
                e.Graphics.DrawRectangle(Pens.Black, heroBox);

                if (heroIcons.ContainsKey(unit.name.ToLower()))
                {
                    Rectangle iconRect = new Rectangle(heroX, heroY, 75, 60);
                    e.Graphics.DrawImage(heroIcons[unit.name.ToLower()], iconRect);
                }

                float hpPct = (float)unit.hp / Math.Max(1, unit.hpMax);
                int barWidth = (int)(75 * hpPct);
                Color hpColor = hpPct > 0.5f ? Color.Green : (hpPct > 0.25f ? Color.Orange : Color.Red);
                e.Graphics.FillRectangle(new SolidBrush(hpColor), new Rectangle(heroX, heroY + 60, barWidth, 8));
                e.Graphics.DrawRectangle(Pens.Black, new Rectangle(heroX, heroY + 60, 75, 8));

                e.Graphics.DrawString(unit.name, new Font("Arial", 8, FontStyle.Bold), Brushes.Black, heroX + 2, heroY + 70);
                e.Graphics.DrawString($"HP:{unit.hp}", new Font("Arial", 7), Brushes.Black, heroX + 2, heroY + 84);
                
                // Добавляем количество ходов
                e.Graphics.DrawString($"X:{unit.actionPoints}", new Font("Arial", 8, FontStyle.Bold), Brushes.DarkGreen, heroX + 2, heroY + 95);

                heroX += 90;
                if (heroX + 85 > panelBottomHeroes.ClientSize.Width - 10)
                {
                    heroX = 20;
                    heroY += 120;
                }
            }
        }

        private void PanelBottomHeroes_MouseClick(object sender, MouseEventArgs e)
        {
            if (draftManager != null && !draftManager.IsDraftComplete)
            {
                int x = 20, y = 35, boxSize = 70, spacing = 12;

                for (int i = 0; i < draftManager.Pool.Count; i++)
                {
                    Rectangle heroBox = new Rectangle(x, y, boxSize, boxSize);

                    if (heroBox.Contains(e.Location))
                    {
                        string heroKey = draftManager.Pool[i];
                        bool ok = draftManager.PlayerPick(heroKey);
                        
                        if (ok)
                            logging?.AddEvents(TypeEvent.PlayerAction, $"Вы выбрали {heroKey}");
                        else
                            logging?.AddEvents(TypeEvent.Warning, $"Не удалось выбрать {heroKey}");

                        if (!draftManager.IsDraftComplete && draftManager.Pool.Count > 0)
                        {
                            draftManager.EnemyPickRandom();
                            logging?.AddEvents(TypeEvent.PlayerAction, "ИИ сделал выбор");
                        }

                        InvalidateAllPanels();

                        if (draftManager.IsDraftComplete)
                            StartMatchFromDraft();

                        return;
                    }

                    x += boxSize + spacing;
                    if (x + boxSize > panelBottomHeroes.ClientSize.Width - 20)
                    {
                        x = 20;
                        y += boxSize + 28;
                    }
                }
                return;
            }

            int heroX = 20;
            int unitIdx = 0;

            foreach (var unit in gameMap.allUnits)
            {
                if (!unit.alive) continue;

                Rectangle heroBox = new Rectangle(heroX, 35, 75, 100);

                if (heroBox.Contains(e.Location))
                {
                    if (giveMode)
                    {
                        if (selectedHero == null)
                        {
                            logging?.AddEvents(TypeEvent.Error, "Выберите донора");
                            return;
                        }

                        if (unit.owner == selectedHero.owner && unit != selectedHero)
                        {
                            var ok = turnManager?.GiveTurn(selectedHero, unit) ?? false;
                            if (ok)
                            {
                                logging?.AddEvents(TypeEvent.PlayerAction, $"{selectedHero.name} отдал ход {unit.name}");
                                giveMode = false;
                                if (btnGiveTurn != null) btnGiveTurn.Text = "Give Turn";
                                InvalidateAllPanels();
                            }
                            else
                                logging?.AddEvents(TypeEvent.Error, "Невозможно передать ход");
                        }
                    }
                    else
                    {
                        if (unit.owner != null && !unit.owner.isAI && unit.owner == game.players[0])
                        {
                            selectedHero = unit;
                            InvalidateAllPanels();
                        }
                    }
                    return;
                }

                heroX += 90;
                if (heroX + 85 > panelBottomHeroes.ClientSize.Width - 10)
                {
                    heroX = 20;
                }

                unitIdx++;
            }
        }

        // ========== HELPERS ==========

        private float Distance(Point a, Point b)
        {
            double dx = a.X - b.X;
            double dy = a.Y - b.Y;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        private Point FindNextStepBFS(Point from, Point to)
        {
            if (!gameMap.InMap(from) || !gameMap.InMap(to)) return from;
            if (from == to) return from;

            var queue = new Queue<Point>();
            var prev = new Dictionary<Point, Point>();
            var seen = new HashSet<Point>();

            queue.Enqueue(from);
            seen.Add(from);

            Point[] directions = new[] 
            { 
                new Point(1, 0), 
                new Point(-1, 0), 
                new Point(0, 1), 
                new Point(0, -1) 
            };

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();

                foreach (var dir in directions)
                {
                    var next = new Point(current.X + dir.X, current.Y + dir.Y);

                    if (!gameMap.InMap(next) || seen.Contains(next)) continue;
                    if (!(next == to) && !gameMap.CellFree(next)) continue;

                    seen.Add(next);
                    prev[next] = current;

                    if (next == to)
                    {
                        var step = next;
                        while (prev[step] != from) step = prev[step];
                        return step;
                    }

                    queue.Enqueue(next);
                }
            }

            return from;
        }
    }
}
