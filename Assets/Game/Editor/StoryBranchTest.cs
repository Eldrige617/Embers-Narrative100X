// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：StoryBranchTest.cs
// 职责：剧情分支自动测试：不进入 Play Mode，直接跑 B2/B1/A 三条线。
// 说明：菜单 Embers/4；同时校验 B2 条件与最终 flag。
// ============================================================
using System;
using System.Collections.Generic;
using Embers.Core;
using Embers.Data;
using UnityEditor;
using UnityEngine;

namespace Embers.EditorTools
{
    /// <summary>
    /// 不进入 Play Mode，直接按剧情图跑三条主线，验证信任、证据、flag 与三个结局是否可达。
    /// 菜单：Embers / 4. Test Story Branches
    /// </summary>
    public static class StoryBranchTest
    {
        private const string StoryRoot = "Assets/Game/Resources/Story/";

        [MenuItem("Embers/4. Test Story Branches", priority = 30)]
        public static void Run()
        {
            var errors = new List<string>();
            TestB2(errors);
            TestB1(errors);
            TestA(errors);

            if (errors.Count == 0)
            {
                Debug.Log("[Embers] Story branches passed: B2 / B1 / A reachable; B2 gating works.");
                if (Application.isBatchMode) EditorApplication.Exit(0);
                return;
            }

            foreach (var e in errors) Debug.LogError("[Embers] Story branch: " + e);
            if (Application.isBatchMode) EditorApplication.Exit(1);
        }

        private static void TestB2(List<string> errors)
        {
            var state = NewState();
            var c1 = Load("Chapter01_Parking");
            var c2 = Load("Chapter02_Hospital");
            var c3 = Load("Chapter03_Warehouse");
            if (c1 == null || c2 == null || c3 == null) { errors.Add("B2: missing chapter asset"); return; }

            Play(c1, "npc_ghost", state, Choices(("npc_ghost", 0)), errors, "B2/C1 ghost");
            Play(c1, "start", state, Choices(("start", 0), ("open", 0)), errors, "B2/C1 crate");
            Play(c1, "liang", state, Choices(), errors, "B2/C1 liang");
            Play(c2, "start", state, Choices(("start", 0), ("truth", 0), ("submit", 0), ("red", 0)), errors, "B2/C2");
            Play(c2, "liang", state, Choices(), errors, "B2/C2 liang");
            Play(c3, "liang_pre", state, Choices(("liang_pre", 0)), errors, "B2/C3 liang");
            Play(c3, "start", state, Choices(("start", 0), ("final", 0)), errors, "B2/C3");

            if (!state.HasFlag("ending_b2")) errors.Add("B2: ending_b2 flag not set");
            if (state.trust < 50) errors.Add("B2: trust < 50 (" + state.trust + ")");
            if (!state.HasEvidence("receipt")) errors.Add("B2: optional receipt not obtained");
            if (!state.HasEvidence("tip")) errors.Add("B2: optional tip not obtained");
            if (!state.HasEvidence("roster")) errors.Add("B2: optional roster not obtained");
            if (!state.revolverHandedIn) errors.Add("B2: revolver not handed in");
            Debug.Log("[Embers] B2 path trust=" + state.trust + " evidence=" + string.Join(",", state.evidenceOwned));
        }

        private static void TestB1(List<string> errors)
        {
            var state = NewState();
            var c1 = Load("Chapter01_Parking");
            var c2 = Load("Chapter02_Hospital");
            var c3 = Load("Chapter03_Warehouse");
            if (c1 == null || c2 == null || c3 == null) { errors.Add("B1: missing chapter asset"); return; }

            Play(c1, "npc_ghost", state, Choices(("npc_ghost", 1)), errors, "B1/C1 ghost");
            Play(c1, "start", state, Choices(("start", 0), ("open", 0)), errors, "B1/C1 crate");
            Play(c1, "liang", state, Choices(), errors, "B1/C1 liang");
            Play(c2, "start", state, Choices(("start", 0), ("truth", 1), ("submit", 0), ("red", 1)), errors, "B1/C2");
            Play(c2, "liang", state, Choices(), errors, "B1/C2 liang");
            Play(c3, "start", state, Choices(("start", 1), ("final", 1)), errors, "B1/C3");

            if (!state.HasFlag("ending_b1")) errors.Add("B1: ending_b1 flag not set");
            if (state.HasFlag("ending_b2")) errors.Add("B1: incorrectly got ending_b2");
        }

        private static void TestA(List<string> errors)
        {
            var state = NewState();
            var c1 = Load("Chapter01_Parking");
            var c2 = Load("Chapter02_Hospital");
            var c3 = Load("Chapter03_Warehouse");
            if (c1 == null || c2 == null || c3 == null) { errors.Add("A: missing chapter asset"); return; }

            Play(c1, "npc_ghost", state, Choices(("npc_ghost", 1)), errors, "A/C1 ghost");
            Play(c1, "start", state, Choices(("start", 0), ("open", 0)), errors, "A/C1 crate");
            Play(c1, "liang", state, Choices(("liang", 1)), errors, "A/C1 liang");
            Play(c2, "start", state, Choices(("start", 1), ("submit", 2), ("red", 1)), errors, "A/C2");
            Play(c2, "liang", state, Choices(), errors, "A/C2 liang");
            Play(c3, "start", state, Choices(("start", 0), ("final", 2)), errors, "A/C3");

            if (!state.HasFlag("ending_a")) errors.Add("A: ending_a flag not set");
            if (state.HasFlag("ending_b1") || state.HasFlag("ending_b2")) errors.Add("A: incorrectly got B ending");
        }

        private static GameState NewState()
        {
            var state = new GameState();
            state.AddEvidence("revolver");
            return state;
        }

        private static StoryChapter Load(string id)
        {
            return AssetDatabase.LoadAssetAtPath<StoryChapter>(StoryRoot + id + ".asset");
        }

        private static Dictionary<string, int> Choices(params (string node, int index)[] pairs)
        {
            var result = new Dictionary<string, int>();
            foreach (var p in pairs) result[p.node] = p.index;
            return result;
        }

        private static void Play(StoryChapter chapter, string startId, GameState state,
            Dictionary<string, int> choices, List<string> errors, string label)
        {
            string id = startId;
            int guard = 0;
            while (!string.IsNullOrEmpty(id) && guard++ < 80)
            {
                var node = chapter.GetNode(id);
                if (node == null)
                {
                    errors.Add(label + ": missing node " + id);
                    return;
                }

                if (node.enterGrantEvidenceIds != null)
                    foreach (var e in node.enterGrantEvidenceIds) state.AddEvidence(e);
                if (node.enterTrustDelta != 0) state.AddTrust(node.enterTrustDelta);
                if (!string.IsNullOrEmpty(node.enterSetFlag)) state.SetFlag(node.enterSetFlag);

                if (node.choices != null && node.choices.Count > 0)
                {
                    int index = choices.ContainsKey(node.id) ? choices[node.id] : 0;
                    if (index < 0 || index >= node.choices.Count)
                    {
                        errors.Add(label + ": bad choice index " + index + " at " + node.id);
                        return;
                    }

                    var c = node.choices[index];
                    if (c.requiresB2 && !CanB2(state))
                    {
                        errors.Add(label + ": B2 choice locked at " + node.id);
                        return;
                    }

                    state.AddTrust(c.trustDelta);
                    if (c.submitEvidenceIds != null)
                        foreach (var e in c.submitEvidenceIds) state.SubmitEvidence(e);
                    if (c.submitRevolver) state.revolverHandedIn = true;
                    if (!string.IsNullOrEmpty(c.setFlag)) state.SetFlag(c.setFlag);

                    if (!string.IsNullOrEmpty(c.nextNodeId))
                    {
                        id = c.nextNodeId;
                        continue;
                    }
                    return;
                }

                if (!string.IsNullOrEmpty(node.nextNodeId))
                {
                    id = node.nextNodeId;
                    continue;
                }
                return;
            }

            errors.Add(label + ": loop or too many nodes");
        }

        private static bool CanB2(GameState state)
        {
            if (state.trust < 50 || !state.revolverHandedIn) return false;
            return state.HasEvidence("letter") && state.HasEvidence("ledger") && state.HasEvidence("tape");
        }
    }
}
