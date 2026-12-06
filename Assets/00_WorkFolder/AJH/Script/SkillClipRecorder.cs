#if UNITY_EDITOR
// 스킬 사용 장면을 자동으로 녹화하는 에디터 전용 도구 (빌드에는 포함되지 않음)
// 프로젝트 Temp/ajh_rec.txt 파일에 출력 폴더 경로를 쓰면 BattleScene을 실행해 스킬마다 클립을 녹화한다.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.Commands;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.Passive;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Skill;
using _00_WorkFolder.PAP._02_Scripts.SO;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.SO;
using Cysharp.Threading.Tasks;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Debug = UnityEngine.Debug;
using GUnit = _00_WorkFolder.PAP._02_Scripts.Unit.Unit;

namespace _00_WorkFolder.AJH.Script
{
    [InitializeOnLoad]
    public static class SkillClipRecorderHook
    {
        private const string BattleScenePath = "Assets/00_WorkFolder/PAP/01_Scenes/BattleScene.unity";
        private static double _nextCheck;

        internal static string TriggerPath => Path.Combine(Directory.GetCurrentDirectory(), "Temp", "ajh_rec.txt");
        internal static string StatusPath => Path.Combine(Directory.GetCurrentDirectory(), "Temp", "ajh_rec_status.txt");

        static SkillClipRecorderHook()
        {
            EditorApplication.update += Poll;
        }

        private static void Poll()
        {
            if (EditorApplication.timeSinceStartup < _nextCheck) return;
            _nextCheck = EditorApplication.timeSinceStartup + 1.0;
            if (!File.Exists(TriggerPath) || SkillClipRecorder.Running) return;

            if (!EditorApplication.isPlaying)
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode) return;
                // 저장 안 된 씬이 있으면 씬 전환으로 작업이 날아가지 않게 녹화를 시작하지 않는다
                for (int i = 0; i < UnityEngine.SceneManagement.SceneManager.sceneCount; i++)
                    if (UnityEngine.SceneManagement.SceneManager.GetSceneAt(i).isDirty)
                    {
                        File.WriteAllText(StatusPath, "waiting: unsaved scene " + UnityEngine.SceneManagement.SceneManager.GetSceneAt(i).name);
                        return;
                    }
                PrepareGameData();
                EditorSceneManager.OpenScene(BattleScenePath);
                EditorApplication.EnterPlaymode();
                return;
            }

            if (BattleSetup.Instance == null || TurnManager.Instance == null) return;
            string[] lines = File.ReadAllLines(TriggerPath);
            File.Delete(TriggerPath);
            string outDir = lines.Length > 0 ? lines[0].Trim() : "";
            string ffmpeg = lines.Length > 1 ? lines[1].Trim() : "";
            string only = lines.Length > 2 ? lines[2].Trim() : "";
            var go = new GameObject("AJH_SkillClipRecorder");
            go.AddComponent<SkillClipRecorder>().Begin(outDir, ffmpeg, only, CollectJobs());
        }

        // 전투 씬을 바로 열 수 있도록 플레이어=시즈, 적=백설공주로 메모리상에서만 채운다 (에셋 파일은 저장하지 않음)
        private static void PrepareGameData()
        {
            var units = AssetDatabase.FindAssets("t:UnitDataSO")
                .Select(g => AssetDatabase.LoadAssetAtPath<UnitDataSO>(AssetDatabase.GUIDToAssetPath(g)))
                .Where(u => u != null).ToList();
            var hero = units.FirstOrDefault(u => u.isMain && u.unitName == "시즈") ?? units.FirstOrDefault(u => u.isMain);
            var foe = units.FirstOrDefault(u => u.unitName == "백설공주") ?? units.First(u => !u.isMain);
            foreach (string g in AssetDatabase.FindAssets("t:CurrentGameDataSO"))
            {
                var data = AssetDatabase.LoadAssetAtPath<CurrentGameDataSO>(AssetDatabase.GUIDToAssetPath(g));
                if (data == null) continue;
                data.PlayerUnitList = new List<UnitDataSO> { hero };
                data.TargetUnitList = new List<UnitDataSO> { foe };
            }
        }

        private static List<SkillClipRecorder.Job> CollectJobs()
        {
            var units = AssetDatabase.FindAssets("t:UnitDataSO")
                .Select(g => AssetDatabase.LoadAssetAtPath<UnitDataSO>(AssetDatabase.GUIDToAssetPath(g)))
                .Where(u => u != null).ToList();
            var jobs = new List<SkillClipRecorder.Job>();
            foreach (string g in AssetDatabase.FindAssets("t:SkillDataSO"))
            {
                var skill = AssetDatabase.LoadAssetAtPath<SkillDataSO>(AssetDatabase.GUIDToAssetPath(g));
                if (skill == null) continue;
                var owners = units.Where(u => u.skillDatas != null && u.skillDatas.Contains(skill)).ToList();
                if (owners.Count == 0)
                {
                    // 아무 유닛도 안 가진 스킬은 주인공이 시전, 기본 적을 맞을 상대로 둔다
                    jobs.Add(new SkillClipRecorder.Job
                    {
                        Skill = skill,
                        Dummy = units.FirstOrDefault(u => !u.isMain && u.skillDatas != null && u.skillDatas.Any()),
                        File = Path.GetFileNameWithoutExtension(AssetDatabase.GUIDToAssetPath(g)),
                    });
                    continue;
                }
                // 주인공(isMain)이 쓰는 스킬은 주인공이 시전, 아니면 첫 번째 사용 유닛이 시전
                var main = owners.FirstOrDefault(u => u.isMain);
                jobs.Add(new SkillClipRecorder.Job
                {
                    Skill = skill,
                    Caster = main != null ? null : owners[0],
                    Dummy = main != null ? owners.FirstOrDefault(u => !u.isMain) : null,
                    Boss = main == null && (owners[0].unitName == "마리아" || owners[0].unitName == "어머니"),
                    File = Path.GetFileNameWithoutExtension(AssetDatabase.GUIDToAssetPath(g)),
                    // 소환물이 있어야 의미가 있는 스킬은 시전 유닛의 소환 스킬을 먼저 써서 소환물을 깔아 둔다
                    PreSummons = IsSummonSkill(skill)
                        ? new List<SkillDataSO>()
                        : (main ?? owners[0]).skillDatas
                            .Where(s => s != null && s != skill && IsSummonSkill(s)).ToList(),
                });
            }
            return jobs;
        }

        private static bool IsSummonSkill(SkillDataSO skill) =>
            skill.skillEffects != null && skill.skillEffects.Any(e => e is _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects.SummonUnitEffect);
    }

    public class SkillClipRecorder : MonoBehaviour
    {
        public class Job
        {
            public SkillDataSO Skill;
            public UnitDataSO Caster;   // null이면 주인공이 시전
            public UnitDataSO Dummy;    // 주인공 시전 시 맞을 상대
            public bool Boss;
            public string File;
            public List<SkillDataSO> PreSummons = new();
        }

        public static bool Running { get; private set; }
        private const int Fps = 30;
        private const int OutW = 960, OutH = 540;

        private string _outDir, _ffmpeg, _only;
        private List<Job> _jobs;
        private bool _capturing;
        private int _frame;
        private string _frameDir;
        private readonly List<string> _log = new();

        public void Begin(string outDir, string ffmpeg, string only, List<Job> jobs)
        {
            _outDir = outDir; _ffmpeg = ffmpeg; _only = only; _jobs = jobs;
            Running = true;
            StartCoroutine(Run());
        }

        private void Status(string s)
        {
            _log.Add(DateTime.Now.ToString("HH:mm:ss ") + s);
            File.WriteAllLines(SkillClipRecorderHook.StatusPath, _log);
            Debug.Log("[SkillClipRecorder] " + s);
        }

        private IEnumerator Run()
        {
            Directory.CreateDirectory(_outDir);
            Status($"start jobs={_jobs.Count}");
            // 전투 시작 연출이 끝날 때까지 대기
            float t0 = Time.realtimeSinceStartup;
            while ((TurnManager.Instance.CurrentTeam != Team.Player || TurnManager.Instance.IsBusy
                    || SequenceManager.Instance.IsPlaying) && Time.realtimeSinceStartup - t0 < 20f)
                yield return null;
            yield return new WaitForSecondsRealtime(1.5f);

            GUnit hero = TurnManager.Instance.GetUnits().FirstOrDefault(u => u.CurrentTeam == Team.Player && u.Data.isMain)
                             ?? TurnManager.Instance.GetUnits().FirstOrDefault(u => u.CurrentTeam == Team.Player);
            if (hero == null) { Status("no player unit"); Finish(); yield break; }

            Time.captureFramerate = Fps;
            foreach (Job job in _jobs)
            {
                if (!string.IsNullOrEmpty(_only) && !_only.Split('|').Contains(job.File)) continue;
                yield return RecordOne(job, hero);
            }
            Time.captureFramerate = 0;
            Status("done");
            Finish();
        }

        private void Finish()
        {
            Running = false;
            Time.captureFramerate = 0;
            EditorApplication.ExitPlaymode();
            Destroy(gameObject);
        }

        private static void Prepare(GUnit u, bool clearStatus)
        {
            u.MaxHealth = 999;
            u.ScaleStats(1f, 1f);
            u.MaxCost = GUnit.MaxCostLimit;
            u.Cost = GUnit.MaxCostLimit;
            if (clearStatus)
                foreach (var inst in u.StatusInstances.ToArray()) u.RemoveStatusInstance(inst);
            if (SequenceManager.Instance.UnitViews.TryGetValue(u, out var view))
                SequenceManager.Instance.Append(new RefreshStatusAction(view.StatusFrameView, u.StatusInstances));
        }

        private IEnumerator RecordOne(Job job, GUnit hero)
        {
            Status($"rec {job.File} ({job.Skill.skillName})");
            // 주인공 외 유닛 정리
            foreach (var u in TurnManager.Instance.GetUnits().Concat(TurnManager.Instance.GetDeadUnits()).ToList())
                if (u != hero) TurnManager.Instance.CleanupUnit(u);
            yield return null;

            GUnit caster;
            try
            {
                if (job.Caster == null)
                {
                    caster = hero;
                    if (job.Dummy != null) BattleSetup.Instance.CreateUnit(job.Dummy, Team.Enemy);
                }
                else
                    caster = job.Boss ? BattleSetup.Instance.CreateBoss(job.Caster, Team.Enemy)
                                      : BattleSetup.Instance.CreateUnit(job.Caster, Team.Enemy);
            }
            catch (Exception e) { Status($"spawn fail {job.File}: {e.Message}"); yield break; }

            // 실제 전투처럼 시전 유닛의 전투 시작 패시브를 발동 (예: 사신의 해골 병사 소환)
            if (caster != hero)
            {
                try { caster.TriggerPassives(PassiveTrigger.OnBattleStarted, new PassiveContext()); }
                catch (Exception e) { Status($"battle-start passive fail {job.File}: {e.Message}"); }
                SequenceManager.Instance.Play().Forget();
                yield return WaitSequence(5f);
            }

            foreach (var u in TurnManager.Instance.GetUnits()) Prepare(u, u == hero);
            SequenceManager.Instance.Play().Forget();
            yield return WaitSequence(5f);

            // 소환물 깔기 (녹화 전에 소환 스킬을 두 번씩)
            if (job.PreSummons.Count > 0 && RequiresSummons(job.Skill))
            {
                for (int n = 0; n < 2; n++)
                    foreach (var summon in job.PreSummons)
                    {
                        caster.Cost = GUnit.MaxCostLimit;
                        try { new SkillCommand(caster, new List<GUnit> { caster }, new SkillInstance(summon, caster)).Execute(); }
                        catch (Exception e) { Status($"pre-summon fail {job.File}: {e.Message}"); }
                        SequenceManager.Instance.Play().Forget();
                        yield return WaitSequence(8f);
                    }
                // 적의 뼈의 파열처럼 '소환된 지 몇 턴 지난 소환물'을 요구하는 스킬을 위해 소환 턴을 앞당김
                foreach (var u in TurnManager.Instance.GetUnits())
                    if (u.Summoner != null) u.SummonedOnTurn = TurnManager.Instance.CurrentTurn - 5;
                foreach (var u in TurnManager.Instance.GetUnits()) Prepare(u, u == hero);
                SequenceManager.Instance.Play().Forget();
                yield return WaitSequence(5f);
                Status($"summons ready {job.File}: units={TurnManager.Instance.GetUnits().Count()}");
            }
            yield return Wait(0.6f);

            var all = TurnManager.Instance.GetUnits();
            var allies = all.Where(u => u.CurrentTeam == caster.CurrentTeam).ToList();
            var foes = all.Where(u => u.CurrentTeam != caster.CurrentTeam).ToList();
            List<GUnit> targets = job.Skill.TargetType switch
            {
                TargetType.Self or TargetType.Ally => new List<GUnit> { caster },
                TargetType.AllAllies => allies,
                TargetType.OtherAllies => allies.Count > 1 ? allies.Where(u => u != caster).ToList() : new List<GUnit> { caster },
                TargetType.AllEnemies => foes,
                TargetType.Everyone => all,
                _ => foes.Take(1).ToList(),
            };
            if (targets.Count == 0) targets = new List<GUnit> { caster };

            _frameDir = Path.Combine(_outDir, "_frames_" + job.File);
            if (Directory.Exists(_frameDir)) Directory.Delete(_frameDir, true);
            Directory.CreateDirectory(_frameDir);
            _frame = 0;
            _capturing = true;
            StartCoroutine(CaptureLoop());
            yield return Wait(0.4f);

            try
            {
                new SkillCommand(caster, targets, new SkillInstance(job.Skill, caster)).Execute();
            }
            catch (Exception e) { Status($"exec fail {job.File}: {e.Message}"); }
            yield return WaitSequence(12f);
            yield return Wait(0.8f);
            _capturing = false;
            yield return null;
            yield return null;

            Encode(job.File);
        }

        // 소환물 수에 따라 효과가 달라지거나 소환물을 소모하는 스킬
        private static bool RequiresSummons(SkillDataSO skill)
        {
            string path = AssetDatabase.GetAssetPath(skill);
            string text = string.IsNullOrEmpty(path) ? "" : File.ReadAllText(path);
            return text.Contains("SacrificeSkeletonEffect") || text.Contains("AlliedSummon") ||
                   System.Text.RegularExpressions.Regex.IsMatch(text, @"attackPercentPerAlliedSummon: [1-9]") ||
                   (skill.skillDescription ?? "").Contains("소환물") || (skill.skillDescription ?? "").Contains("해골 병사");
        }

        private IEnumerator WaitSequence(float timeout)
        {
            float t = 0f;
            yield return null;
            while (SequenceManager.Instance.IsPlaying && t < timeout) { t += Time.deltaTime; yield return null; }
        }

        private IEnumerator Wait(float seconds)
        {
            float t = 0f;
            while (t < seconds) { t += Time.deltaTime; yield return null; }
        }

        private IEnumerator CaptureLoop()
        {
            var eof = new WaitForEndOfFrame();
            while (_capturing)
            {
                yield return eof;
                Texture2D full = ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(_frameDir, $"f{_frame:D5}.jpg"), full.EncodeToJPG(92));
                Destroy(full);
                _frame++;
            }
        }

        private void Encode(string name)
        {
            string mp4 = Path.Combine(_outDir, name + ".mp4");
            if (string.IsNullOrEmpty(_ffmpeg) || !File.Exists(_ffmpeg)) { Status($"frames {name}={_frame} (no ffmpeg)"); return; }
            var psi = new ProcessStartInfo(_ffmpeg,
                $"-y -loglevel error -framerate {Fps} -i \"{Path.Combine(_frameDir, "f%05d.jpg")}\" " +
                $"-vf scale={OutW}:-2:flags=lanczos -c:v libx264 -pix_fmt yuv420p -crf 26 -preset slow -movflags +faststart \"{mp4}\"")
            { UseShellExecute = false, CreateNoWindow = true, RedirectStandardError = true };
            using (var p = Process.Start(psi))
            {
                string err = p.StandardError.ReadToEnd();
                p.WaitForExit();
                if (p.ExitCode == 0) { Directory.Delete(_frameDir, true); Status($"ok {name} frames={_frame}"); }
                else Status($"ffmpeg fail {name}: {err}");
            }
        }

    }
}
#endif
