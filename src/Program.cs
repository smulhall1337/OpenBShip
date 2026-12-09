using System;
using System.IO;
using System.Windows.Forms;
namespace FleetLab {
    public static class Program {
        [STAThread] public static int Main(string[] args) {
            string root=AppDomain.CurrentDomain.BaseDirectory,assets=Path.Combine(root,"Assets");
            try {
                if(args.Length==2&&args[0]=="--fleet-selection-check")return PracticeFleetSelectionChecks.WriteReport(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--fleet-selection-ui-check")return PracticeFleetSelectionFormChecks.WriteReport(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-fleet-selection")return PracticeFleetSelectionFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--roster-study-check")return PracticeRosterStudyChecks.WriteReport(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--roster-study-ui-check")return PracticeRosterFormChecks.WriteReport(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-roster-study")return PracticeRosterFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--weapon-selection-check")return PracticeWeaponStudyChecks.WriteReport(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--weapon-selection-ui-check")return PracticeWeaponFormChecks.WriteReport(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-weapon-selection")return PracticeWeaponFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--queued-presentation-check")return PracticeQueuedStudyChecks.WriteReport(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--queued-presentation-ui-check")return PracticeQueuedFormChecks.WriteReport(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-queued-presentation")return PracticeQueuedFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--source-input-check")return PracticeInputStudyChecks.WriteReport(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--source-input-ui-check")return PracticeInputFormChecks.WriteReport(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-source-input")return PracticeInputFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--command-controls-check")return PracticeCommandChecks.WriteReport(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-command-controls")return PracticeCommandFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--player-flight-check")return PracticePlayerFlightChecks.WriteReport(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--player-world-check")return PracticePlayerWorldChecks.WriteReport(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--audio-check")return WaveOutput.CheckDevice(Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-initialized-startup")return PracticeInitializedStartupFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-continuing-salvo")return PracticeContinuingSalvoFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-fourth-queue")return PracticeFourthQueueFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-carried-damage")return PracticeCarriedDamageFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-next-volley")return PracticeNextVolleyFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-third-queue")return PracticeThirdQueueFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-moving-cycle")return PracticeMovingCycleFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-moving-volley")return PracticeMovingVolleyFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-sustained-fire")return PracticeSustainedFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-second-impact")return PracticeSecondVolleyFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-first-impact")return PracticeLocalVolleyFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-expanded-volley")return PracticeExpandedVolleyFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-first-flight")return PracticeFirstFlightFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-first-consumer")return PracticeFirstConsumerFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-owner-requests")return PracticeOwnerRequestsFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-visible-owner")return PracticeVisibleOwnerFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-paired-levels")return PracticePairedLevelsFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-paired-difficulty")return PracticePairedDifficultyFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-paired-cadence")return PracticePairedCadenceFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-paired-clock")return PracticePairedClockFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-paired-arrival")return PracticePairedArrivalFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-paired-navigation")return PracticePairedNavigationFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-paired-intent")return PracticePairedIntentFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-navigation-arrival")return PracticeNavigationArrivalFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-initialized-navigation")return PracticeInitializedNavigationFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-long-intent")return PracticeLongIntentFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-interleaved-intent")return PracticeInterleavedIntentFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-initialized-motion")return PracticeInitializedMotionFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-initialized-intent")return PracticeInitializedIntentFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-teardown")return PracticeTeardownFormChecks.SavePreviews(Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-initialized-phase")return PracticeInitializedPhaseFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--self-check")return Validation.Run(assets,Path.GetFullPath(args[1]));
                if(args.Length==3&&args[0]=="--export-map-installations"){PracticeMapInstallationExport.Save(assets,Path.Combine(root,"Programs"),args[1],args[2]);return 0;}
                if(args.Length==5&&args[0]=="--export-radial-airfield-study"){PracticeAirfieldExport.SaveRadial(Path.Combine(root,"Programs"),args[1],uint.Parse(args[2],System.Globalization.CultureInfo.InvariantCulture),int.Parse(args[3],System.Globalization.CultureInfo.InvariantCulture),int.Parse(args[4],System.Globalization.CultureInfo.InvariantCulture));return 0;}
                if(args.Length==2&&args[0]=="--export-airfield-study"){PracticeAirfieldExport.Save(Path.Combine(root,"Programs"),args[1]);return 0;}
                if(args.Length==2&&args[0]=="--export-practice-text"){ClassicMenuText.ExportPractice(assets,args[1]);return 0;}
                if(args.Length==2&&args[0]=="--render-software-practice-preview"){new ClassicPracticeScene(assets).SavePreview(args[1]);return 0;}
                if(args.Length==2&&args[0]=="--render-software-practice-scroll-preview"){new ClassicPracticeScene(assets).SaveDescriptionComparison(14,12,args[1]);return 0;}
                if(args.Length==2&&args[0]=="--render-software-fleet-preview"){new ClassicFleetScene(assets).SavePreview(args[1]);return 0;}
                if(args.Length==2&&args[0]=="--render-software-fleet-hover-preview"){new ClassicFleetScene(assets).SavePreview(args[1],2);return 0;}
                if(args.Length==2&&args[0]=="--render-software-title-preview"){new ClassicTitleScene(assets).SavePreview(args[1]);return 0;}
                if(args.Length==2&&(args[0]=="--render-software-preview"||args[0]=="--render-software-transition-preview"||args[0]=="--render-software-effects-preview"||args[0]=="--render-software-text-preview"||args[0]=="--render-software-movie-preview"||args[0]=="--render-software-high-movie-preview")) {
                    string output=Path.GetFullPath(args[1]);Directory.CreateDirectory(Path.GetDirectoryName(output));
                    string graphics=Path.Combine(assets,"Graphics");
                    var preview=args[0]=="--render-software-movie-preview"||args[0]=="--render-software-high-movie-preview"?ClassicScene.MoviePreview(graphics,File.ReadAllBytes(Path.Combine(root,"Programs","MessageShipNames.seqbin")),args[0]=="--render-software-high-movie-preview"):args[0]=="--render-software-text-preview"?ClassicScene.TextPreview(graphics,File.ReadAllBytes(Path.Combine(root,"Programs","MessageShipNames.seqbin"))):args[0]=="--render-software-effects-preview"?ClassicScene.FirstMissPreview(graphics,File.ReadAllBytes(Path.Combine(root,"Programs","ClassicVisuals.seqbin"))):ClassicScene.Preview(graphics,args[0]!="--render-software-transition-preview");
                    using(var image=preview.Bitmap())image.Save(output,System.Drawing.Imaging.ImageFormat.Png);
                    return 0;
                }
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                if(args.Length==2&&args[0]=="--render-scenario-support")return PracticeScenarioSupportFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-scenario-impact")return PracticeScenarioImpactFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-scenario-expiry")return PracticeScenarioExpiryFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-player-world-study")return PracticePlayerWorldFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-player-fire-study")return PracticePlayerFireFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-cached-fire-command")return PracticeCachedFireCommandFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-scenario-cycle")return PracticeScenarioCycleFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-scenario-startup")return PracticeScenarioFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-ordinary-setup")return PracticeOrdinarySetupFormChecks.SavePreviews(assets,Path.GetFullPath(args[1]));
                if(args.Length==2&&args[0]=="--render-map-yard-study")return PracticeMapYardFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-yard-approach-study")return PracticeYardApproachFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-yard-phase-study")return PracticeYardPhaseFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-fleet-service-study")return PracticeFleetServiceFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-initialized-service-study")return PracticeFleetServiceFormChecks.SaveInitializedPreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-service-phase-study")return PracticeFleetServicePhaseFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-fleet-candidates")return PracticeFleetCandidateFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-member-preparation")return PracticeFleetMemberPreparationFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-member-requests")return PracticeFleetMemberRequestFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-member-launch")return PracticeFleetRequestLaunchFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-owner-visibility")return PracticeOwnerVisibilityFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-visible-candidates")return PracticeVisibleCandidateFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-visible-preparation")return PracticeVisiblePreparationFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-visible-requests")return PracticeVisibleRequestFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-produced-launch")return PracticeProducedLaunchFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-idle-returns")return PracticeIdleReturnFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-carrier-patrol")return PracticeAttachmentPatrolFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-service-waypoints")return PracticeServiceWaypointFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-route-costs")return PracticeGoalRouteFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-active-navigation")return PracticeGoalRouteFormChecks.SaveNavigationPreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-navigation-movement")return PracticeNavigationMovementFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-clock-policy")return PracticeFlag23ClockFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-navigation-clock")return PracticeNavigationClockFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-navigation-phase")return PracticeNavigationPhaseFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-mixed-navigation")return PracticeMixedNavigationFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-mixed-moving")return PracticeMixedMovementFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-mixed-clock")return PracticeMixedClockFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-scenario-positions")return PracticeScenarioPositionFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-phase-waves")return PracticeReinforcementPhaseFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-clock-waves")return PracticeReinforcementClockFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-pause-waves")return PracticeReinforcementPauseFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-formation-presets")return PracticeFormationPresetFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-cpu-preset-selection")return PracticeCpuPresetSelectionFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-participants")return PracticeParticipantCompletionFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-mapped-reinforcements")return PracticeGeneratedReinforcementFormChecks.SaveMappedPreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-generated-reinforcements")return PracticeGeneratedReinforcementFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-produced-misses")return PracticeProducedMissFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-produced-flight")return PracticeProducedFlightFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-member-flight")return PracticeFleetRequestFlightFormChecks.SavePreviews(assets,args[1]);
                if(args.Length==2&&args[0]=="--render-member-misses")return PracticeFleetRequestMissFormChecks.SavePreviews(assets,args[1]);
                using(var form=new MainForm(assets)) {
                    if(args.Length==2&&args[0]=="--scenario-cycle-ui-check")return form.CheckScenarioCycleUi(Path.GetFullPath(args[1]));
                    if(args.Length==2&&args[0]=="--scenario-startup-ui-check")return form.CheckScenarioStartupUi(Path.GetFullPath(args[1]));
                    if(args.Length==2&&args[0]=="--ordinary-setup-ui-check")return form.CheckOrdinarySetupUi(Path.GetFullPath(args[1]));
                    if(args.Length==2&&args[0]=="--continuing-salvo-ui-check")return form.CheckContinuingSalvoUi(Path.GetFullPath(args[1]));
                    if(args.Length==2&&args[0]=="--fourth-queue-ui-check")return form.CheckFourthQueueUi(Path.GetFullPath(args[1]));
                    if(args.Length==2&&args[0]=="--carried-damage-ui-check")return form.CheckCarriedDamageUi(Path.GetFullPath(args[1]));
                    if(args.Length==2&&args[0]=="--next-volley-ui-check")return form.CheckNextVolleyUi(Path.GetFullPath(args[1]));
                    if(args.Length==2&&args[0]=="--third-queue-ui-check")return form.CheckThirdQueueUi(Path.GetFullPath(args[1]));
                    if(args.Length==2&&args[0]=="--moving-cycle-ui-check")return form.CheckMovingCycleUi(Path.GetFullPath(args[1]));
                    if(args.Length==2&&args[0]=="--moving-volley-ui-check")return form.CheckMovingVolleyUi(Path.GetFullPath(args[1]));
                    if(args.Length==2&&args[0]=="--sustained-fire-ui-check")return form.CheckSustainedUi(Path.GetFullPath(args[1]));
                    if(args.Length==2&&args[0]=="--second-impact-ui-check")return form.CheckSecondImpactUi(Path.GetFullPath(args[1]));
                    if(args.Length==2&&args[0]=="--first-impact-ui-check")return form.CheckFirstImpactUi(Path.GetFullPath(args[1]));
                    if(args.Length==2&&args[0]=="--expanded-volley-ui-check")return form.CheckExpandedVolleyUi(Path.GetFullPath(args[1]));
                    if(args.Length==2&&args[0]=="--first-flight-ui-check")return form.CheckFirstFlightUi(Path.GetFullPath(args[1]));
                    if(args.Length==2&&args[0]=="--first-consumer-ui-check")return form.CheckFirstConsumerUi(Path.GetFullPath(args[1]));
                    if(args.Length==2&&args[0]=="--owner-requests-ui-check")return form.CheckOwnerRequestsUi(Path.GetFullPath(args[1]));
                    if(args.Length==2&&args[0]=="--visible-owner-ui-check")return form.CheckVisibleOwnerUi(Path.GetFullPath(args[1]));
                    if(args.Length==2&&args[0]=="--ui-check")return form.CheckUi(Path.GetFullPath(args[1]));
                    if(args.Length==2&&(args[0]=="--render-intro-preview"||args[0]=="--render-intro-small-preview"||args[0]=="--render-startup-logo-preview"||args[0]=="--render-quit-preview"||args[0]=="--render-quit-small-preview"||args[0]=="--render-archive-preview"||args[0]=="--render-archive-small-preview"||args[0]=="--render-credits-preview"||args[0]=="--render-credits-small-preview"||args[0]=="--render-preferences-preview"||args[0]=="--render-preferences-small-preview"||args[0]=="--render-navigation-title-preview"||args[0]=="--render-navigation-preview"||args[0]=="--render-navigation-small-preview"||args[0]=="--render-pause-preview"||args[0]=="--render-pause-small-preview"||args[0]=="--render-message-preview"||args[0]=="--render-message-small-preview"||args[0]=="--render-entry-preview"||args[0]=="--render-entry-small-preview"||args[0]=="--render-fleet-config-preview"||args[0]=="--render-fleet-config-small-preview"||args[0]=="--render-solo-preview"||args[0]=="--render-solo-small-preview"||args[0]=="--render-title-preview"||args[0]=="--render-title-small-preview"||args[0]=="--render-victory-preview"||args[0]=="--render-defeat-preview"||args[0]=="--render-ending-small-preview"||args[0]=="--render-result-card-preview"||args[0]=="--render-result-movie-preview"||args[0]=="--render-preview"||args[0]=="--render-battle-preview"||args[0]=="--render-map-preview"||args[0]=="--render-legacy-preview"||args[0]=="--render-small-preview"||args[0]=="--render-fleet-preview"||args[0]=="--render-damage-preview"||args[0]=="--render-recovered-colors-preview"||args[0]=="--render-firing-preview"||args[0]=="--render-clip-preview"||args[0]=="--render-clip-small-preview"||args[0]=="--render-library-preview"||args[0]=="--render-shot-preview"||args[0]=="--render-shot-small-preview"||args[0]=="--render-impact-preview"||args[0]=="--render-impact-small-preview"||args[0]=="--render-miss-preview"||args[0]=="--render-sink-preview"||args[0]=="--render-backdrop-preview"||args[0]=="--render-backdrop-small-preview"||args[0]=="--render-high-preview"||args[0]=="--render-high-small-preview")) {
                        form.SavePreview(Path.GetFullPath(args[1]),args[0]=="--render-intro-preview"?"intro":args[0]=="--render-intro-small-preview"?"intro-small":args[0]=="--render-startup-logo-preview"?"startup-logo":args[0]=="--render-quit-preview"?"quit":args[0]=="--render-quit-small-preview"?"quit-small":args[0]=="--render-archive-preview"?"archive":args[0]=="--render-archive-small-preview"?"archive-small":args[0]=="--render-credits-preview"?"credits":args[0]=="--render-credits-small-preview"?"credits-small":args[0]=="--render-preferences-preview"?"preferences":args[0]=="--render-preferences-small-preview"?"preferences-small":args[0]=="--render-navigation-title-preview"?"navigation-title":args[0]=="--render-navigation-preview"?"navigation":args[0]=="--render-navigation-small-preview"?"navigation-small":args[0]=="--render-pause-preview"?"pause":args[0]=="--render-pause-small-preview"?"pause-small":args[0]=="--render-message-preview"?"message":args[0]=="--render-message-small-preview"?"message-small":args[0]=="--render-entry-preview"?"entry":args[0]=="--render-entry-small-preview"?"entry-small":args[0]=="--render-fleet-config-preview"?"fleet-config":args[0]=="--render-fleet-config-small-preview"?"fleet-config-small":args[0]=="--render-solo-preview"?"solo":args[0]=="--render-solo-small-preview"?"solo-small":args[0]=="--render-title-preview"?"title":args[0]=="--render-title-small-preview"?"title-small":args[0]=="--render-victory-preview"?"victory":args[0]=="--render-defeat-preview"?"lose":args[0]=="--render-ending-small-preview"?"ending-small":args[0]=="--render-result-card-preview"?"result-card":args[0]=="--render-result-movie-preview"?"result-movie":args[0]=="--render-high-preview"?"high":args[0]=="--render-high-small-preview"?"high-small":args[0]=="--render-backdrop-preview"?"backdrop":args[0]=="--render-backdrop-small-preview"?"backdrop-small":args[0]=="--render-impact-preview"?"impact":args[0]=="--render-impact-small-preview"?"impact-small":args[0]=="--render-miss-preview"?"miss":args[0]=="--render-sink-preview"?"sink":args[0]=="--render-shot-preview"?"shot":args[0]=="--render-shot-small-preview"?"shot-small":args[0]=="--render-library-preview"?"library":args[0]=="--render-clip-preview"?"clip":args[0]=="--render-clip-small-preview"?"clip-small":args[0]=="--render-firing-preview"?"firing":args[0]=="--render-map-preview"?"map":args[0]=="--render-battle-preview"?"battle":args[0]=="--render-legacy-preview"?"legacy":args[0]=="--render-small-preview"?"small":args[0]=="--render-fleet-preview"?"fleet":args[0]=="--render-damage-preview"?"damage":args[0]=="--render-recovered-colors-preview"?"recovered":"placement");
                        return 0;
                    }
                    if(args.Length!=0)throw new ArgumentException("Unknown or malformed diagnostic arguments");
                    Application.Run(form);
                }
                return 0;
            }
            catch(Exception e) {
                try {
                    string dir=Path.Combine(root,"UserData");
                    Directory.CreateDirectory(dir);
                    File.WriteAllText(Path.Combine(dir,"last-error.txt"),e.ToString());
                }
                catch {
                }
                if(args.Length==0)MessageBox.Show("Fleet Lab could not start: "+e.Message,"Battleship Fleet Lab");
                return 1;
            }
        }
    }
}
