using System.Collections;
using System.Linq;
using TTT.Actions;
using NUnit.Framework;
using TTT.GameObjects;
using TTT.Measures;
using TTT.Simulation;
using TTT.Skills;
using TTT.System;
using TTT.System.SubSystems;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class MatchLifecycleTests
{
    [UnityTest]
    public IEnumerator SampleSceneSupportsTurnChangesAndRepeatedRestarts()
    {
        yield return new EnterPlayMode();
        if (UltimateGamePlay.Instance == null)
        {
            var loading = EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/SampleScene.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            while (!loading.isDone) yield return null;
        }
        yield return null;
        var game = UltimateGamePlay.Instance;
        var simulation = UltimateSimulationManager.Instance;
        var player = game.GetPlayer(1);
        var enemy = game.GetPlayer(2);
        int measures = Count<Measure>();
        int skills = Count<SkillBase>();
        int inputs = Count<InputPlaneSubSystem>();
        Assert.AreEqual(1, game.Attacker.PlayerID);
        float deadline = Time.realtimeSinceStartup + 8f;
        while (simulation.ProcessedMeasure < 1 && Time.realtimeSinceStartup < deadline)
            yield return null;
        Assert.AreEqual(2, game.Attacker.PlayerID);
        bool synchronized = game.CurrentMeasure == simulation.MainPlayingMeasure;

        for (int i = 0; i < 3; i++)
        {
            game.NewGame(player, enemy);
            yield return null;
            yield return null;
        }

        Debug.Log($"Restart measurements: measures {measures}->{Count<Measure>()}, skills {skills}->{Count<SkillBase>()}, inputs {inputs}->{Count<InputPlaneSubSystem>()}");
        Assert.AreEqual(measures, Count<Measure>());
        Assert.AreEqual(skills, Count<SkillBase>());
        Assert.LessOrEqual(Count<InputPlaneSubSystem>(), inputs);
        Assert.IsTrue(synchronized);

        var pool = UltimatePrefabManager.Instance;
        var first = pool.Instantiate<Symbol>(921);
        pool.Instantiate<Symbol>(922);
        pool.ReleaseAll();
        Assert.IsNull(ObjectEntity.GetObject<Symbol>(921));
        Assert.IsNull(ObjectEntity.GetObject<Symbol>(922));
        first.Kill();
        Assert.AreNotSame(pool.Instantiate<Symbol>(), pool.Instantiate<Symbol>());

        var staleCallback = new Callback();
        simulation.RegisterStepEventTask(new StepEventTask(10, staleCallback.Invoke));
        game.ClearGame();
        game.ClearGame();
        yield return null;
        yield return null;
        Assert.IsFalse(simulation.IsPlaying);
        Assert.IsNull(game.CurrentMeasure);
        Assert.IsEmpty(pool.GetActiveInstances<Symbol>());
        // The scene contains inactive templates that have never been set up.
        Assert.IsFalse(Object.FindObjectsByType<Measure>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .Any(measure => measure.Runtime != null));
        Assert.IsEmpty(UltimateSkillManager.Instance.SkillStore);
        game.NewGame(player, enemy);
        yield return null;
        Assert.AreSame(player, game.Attacker);
        Assert.AreEqual(measures, Count<Measure>());
        for (int round = 0; round < 2; round++)
        {
            for (int x = -1; x <= 1; x++)
                simulation.RegisterEvent(new SimplePlaceActionEvent(100 + x, 1, new Vector3(x, 1.5f, 0), 8));
            deadline = Time.realtimeSinceStartup + 5;
            while (simulation.Options != UltimateSimulationManager.SimulationOptions.WinScene && Time.realtimeSinceStartup < deadline)
                yield return null;
            Assert.AreEqual(UltimateSimulationManager.SimulationOptions.WinScene, simulation.Options);
            Assert.AreEqual(1, game.Board.CheckFinish().WinPlayer);
            if (round == 0) game.NewGame(player, enemy);
            deadline = Time.realtimeSinceStartup + 8;
            while (simulation.Options != UltimateSimulationManager.SimulationOptions.All && Time.realtimeSinceStartup < deadline)
                yield return null;
            yield return null;
            Assert.AreEqual(1f, Time.timeScale, 0.01f);
            Assert.IsFalse(game.Board.TryGetWin(out _));
            Assert.IsEmpty(pool.GetActiveInstances<Symbol>());
            Assert.IsFalse(staleCallback.Called);
        }
        yield return new ExitPlayMode();
    }

    private sealed class Callback
    {
        public bool Called;
        public void Invoke() => Called = true;
    }

    private static int Count<T>() where T : Component =>
        Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
}
