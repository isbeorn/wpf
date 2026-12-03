---
status: validated
updated: 2026-12-03
source_head: 66c599ba1c3fdb723f5c8a0306fb9edc55cb19bd
baseline: 65d15adece1df9a73e3d1abc11f8bbf99e9fc7a9
---
# 06.03 - Branch commit index

**fact**: This index contains 261 commits after the pinned baseline through the recorded source HEAD.
It was extracted from local Git objects on 3 December 2026.
The count and complete commit IDs were checked against the extraction.
This validates the index data, not the behavior described by each commit.

Commit subjects below are exact historical source material.
Dates are author dates with their recorded offsets. They are not user approval timestamps.
Use [[06 - Sources/01 - Conversation decision register]] for human decisions.
Use [[06 - Sources/02 - Branch history and reconstruction]] for selected milestones.

## Extraction boundary

`git log --reverse --format="%H %aI %s" 65d15adece1df9a73e3d1abc11f8bbf99e9fc7a9..66c599ba1c3fdb723f5c8a0306fb9edc55cb19bd`

This snapshot excludes the later knowledge migration commits.
Expand a selected local commit with `git show` when its actual change is relevant.

## Commits

| Commit | Author date | Recorded subject |
| --- | --- | --- |
| `d923baacc556dc93cf3763632634a48d82d67776` | 2026-10-18T09:41:01+02:00 | docs: record accepted NINA-first cross-platform roadmap |
| `f93957041c259a3635ba7ad0e54262b11ea5301a` | 2026-10-18T09:55:36+02:00 | chore: collect pinned NINA compatibility evidence |
| `99ff508754fb1699b4e8ac9ba84d24a670eba4c6` | 2026-10-18T09:56:02+02:00 | test: add isolated WPF identity and source XAML probes |
| `90fa980950895757b5b9dc23b6b2b31f6fde9a52` | 2026-10-18T09:56:05+02:00 | test: probe portable rendering text and native window hosting |
| `335f87a0241797706d16bafdab83d3345776f14e` | 2026-10-18T09:57:42+02:00 | docs: report cross-platform feasibility results and remaining gates |
| `75fa22a1c7a90029727e57b48a27eec73a8ac654` | 2026-10-18T10:24:04+02:00 | docs: establish Windows source and portable runtime baselines |
| `c399691380083a9ef86790bf1c06370ae45d4ce7` | 2026-10-18T10:30:37+02:00 | feat: run the source-built WPF foundation across platforms |
| `befd687c7a3dd0b8098901e2e7d18ecd4ec3f11e` | 2026-10-18T10:48:10+02:00 | chore: audit pinned NINA control binaries and startup resources |
| `fedf4a4a140f8b7dc0da54b8c6b52bba076951a1` | 2026-10-18T10:50:05+02:00 | feat: render retained WPF drawings and text through portable Core |
| `823b6227a171012f337e9b8d47322d9750b392dc` | 2026-10-18T11:15:27+02:00 | feat: remove native text metadata from portable formatting paths |
| `bfb20a2469ffbccd32c604b5ac26a2bb224f21ec` | 2026-10-18T11:16:12+02:00 | feat: integrate the WPF dispatcher with native Linux X11 events |
| `861df92568c0bba8fc3441e0d72664ccc884fe78` | 2026-10-18T11:17:37+02:00 | test: establish pinned NINA Windows view baselines |
| `40b0b592d1b32c0ecb6a90693cf8d41498251d5a` | 2026-10-18T11:27:11+02:00 | feat: compile genuine WPF markup with an app-local portable toolset |
| `d8a4fc8c1bb83a3b8d169cbd7fb7a3ccff64ee8e` | 2026-10-18T11:27:34+02:00 | feat: render real WPF element layout at portable display scales |
| `ef8f8dc4af2fc4493c37f6be696c52812aade854` | 2026-10-18T11:31:51+02:00 | fix: preserve WPF caret bounds for empty text and line endings |
| `be38935e89e24d0bb1c567b7bccfacdaea99353f` | 2026-10-18T11:50:52+02:00 | feat: preserve scientific bitmap samples in portable WPF imaging |
| `dad475b775cac1d4089118c6c67e4816254bb062` | 2026-10-18T12:04:42+02:00 | feat: support genuine WPF geometry hit testing in the portable renderer |
| `dee00c08475e94b86d368fb4345e57680140bf9c` | 2026-10-18T12:07:41+02:00 | feat: pin a bounded Unicode 17 analysis dependency for WPF text |
| `09c6c4f3d7dd70aa78203badc5f694d8a72eeaf0` | 2026-10-18T12:22:32+02:00 | feat: support portable WPF outline topology and geometry bounds |
| `a331a589c3d8b36b98655462a71b4386ac22b5b6` | 2026-10-18T12:36:09+02:00 | docs: adopt Unicode 17 bidi behavior for portable WPF text |
| `9de8d42ed10311f9bc97f843923b667bc386b575` | 2026-10-18T12:51:24+02:00 | feat: compute retained WPF content bounds without native graphics |
| `ed97e8604d3f2b5f42b6237e82447e17f769891b` | 2026-10-18T12:54:15+02:00 | feat: apply native-derived WPF guidelines during retained rendering |
| `4289a4d08deca751eb286e2f9162760f31b3f430` | 2026-10-18T13:02:37+02:00 | feat: format Unicode paragraphs through the portable WPF text pipeline |
| `dd62f1432d9ef17c4a07897422b2baf76df7e689` | 2026-10-18T13:05:26+02:00 | feat: connect portable presentation sources to real WPF input devices |
| `d3962709ea457970a7eb51cfd6427f3a3a8a8e7a` | 2026-10-18T13:28:02+02:00 | feat: run source-built PresentationFramework windows and controls portably |
| `29597713395bf33691cd7d3eed819bf1efabaa4b` | 2026-10-18T13:33:57+02:00 | test: cover native dispatcher Send and disabled processing boundaries |
| `171c1dde7d4a0bd72284f1468857d8827c6dfd40` | 2026-10-18T13:54:08+02:00 | fix: send every newly pending portable Window bounds intent |
| `cf4a52c96b7570cdff6d9ab71d5547cfd979ae6d` | 2026-10-18T14:12:42+02:00 | feat: host genuine WPF windows on Linux X11 |
| `7874ee35628d6ba9d338754dae2d3c0a8e274fce` | 2026-10-18T14:13:39+02:00 | feat: package an app-local portable WPF SDK and Linux runtime |
| `acd10632ddd60cf7843f570ada1fc27c24878d09` | 2026-10-18T14:22:55+02:00 | docs: record the bounded Linux WPF feasibility results |
| `22479f00b9809a07f13ee65b2fa6f899ef6a85ef` | 2026-10-18T14:52:41+02:00 | fix: prevent portable animation ticks from starving background work |
| `e01fc4e2053425e4a9ab9315539c99b0666e19b5` | 2026-10-18T15:17:54+02:00 | fix: use Unicode 17 classification for portable word selection |
| `6386176e3715243bf279d5dffdc5633376a8cc21` | 2026-10-18T15:18:57+02:00 | test: exercise a complete unchanged WPF view from portable packages |
| `b3126d3a3d0c135a872cea680fc26a6e0d72d6b5` | 2026-10-18T15:20:41+02:00 | test: add a stock Windows reference for the complete view workflow |
| `0f1baa44d42a90ccf3f737e31768f841a50998b1` | 2026-10-18T15:32:02+02:00 | test: wait for server-observed native window disappearance |
| `479ba971e6a9117646464024d3fc60a6d686ad0c` | 2026-10-18T15:32:34+02:00 | test: diagnose unchanged NINA view construction and default layout |
| `a684bf6af77f0182bada54cf7ef4ef70124a16f6` | 2026-10-18T15:42:24+02:00 | docs: record the complete-view comparison and remaining portability gates |
| `360e1f601b3d0edb146734b0ec3b34d6c26a837e` | 2026-10-18T15:43:08+02:00 | fix: enable the genuine portable Application.Run lifecycle |
| `9b346efddb88341e49dcbbbf25154aefed1ef9f4` | 2026-10-18T16:17:12+02:00 | docs: record portable startup and measured image workload gaps |
| `f2363124d7a9070a382c9f8144bfaa2708360288` | 2026-10-18T16:23:50+02:00 | feat: build the genuine Classic theme with portable scrollbar metrics |
| `db753499b46050601c951822d991a76aa8a3758e` | 2026-10-18T16:40:46+02:00 | feat: select the source-built Classic portable theme profile |
| `000afc7a2589c88a8e1304a7710cc9e0510662a9` | 2026-10-18T16:42:02+02:00 | build: include the genuine Classic theme in portable packages |
| `f7129edc8b0b1ed6038cee88000c091918f3f9d2` | 2026-10-18T16:46:47+02:00 | docs: record Classic controls and the approved GNOME pointer policy |
| `c0b2b469a115a4476e58e13c20cdee2a0493763f` | 2026-10-18T16:59:19+02:00 | fix: preserve parent assets for isolated WPF markup projects |
| `0f57b2d737205241833d117bf21157d50967c1fd` | 2026-10-18T17:00:39+02:00 | perf: hoist invariant bitmap display conversion metadata |
| `06bac0b52ad1f1338ca2d5ced47c2d9905de75f4` | 2026-10-18T17:08:34+02:00 | fix: resolve absent XSETTINGS click distance with a validated portable fallback |
| `4040e77fdd781f983c43c86224612b6e92f796fd` | 2026-10-18T17:18:49+02:00 | docs: record bounded rendering policy and validated native settings repair |
| `a790c7299ed60f485def554d7d07799b3de4a141` | 2026-10-18T17:24:48+02:00 | test: separate managed Windows templates from Linux text layout |
| `add6873e182c326c18b10ab38e0c6aaf036b20f4` | 2026-10-18T17:54:41+02:00 | docs: prefer native desktop behavior and record Classic package qualification |
| `dc621a155dd0ba23f29bb7c714268500c930d10f` | 2026-10-18T18:04:03+02:00 | feat: honor portable retained bitmap scaling modes |
| `3db204fb1d2debc6abe4a1dcd6d484b52dee65fb` | 2026-10-18T18:04:03+02:00 | fix: preserve BAML lookup with absent optional namespace assemblies |
| `d76a12ce9f56c315ab774357ab4d5809639f36cd` | 2026-10-18T18:04:03+02:00 | build: compile the original Windows Core helper as portable IL |
| `3bd7258347aacc967bdee5e2d16f665e981d65ad` | 2026-10-18T18:16:22+02:00 | docs: record reviewed sampling, BAML and portable helper proofs |
| `c21e514bb35b74513bef784236818d0025671833` | 2026-10-18T18:19:36+02:00 | feat: render disconnected stroked geometry runs |
| `13b3b14badca898c2f1eef9950f4f2faea4e77ca` | 2026-10-18T18:35:43+02:00 | feat: package the original managed Windows Core data store |
| `804d13bc3e58b3a979eaffc156bfff1338612082` | 2026-10-18T19:12:55+02:00 | feat: connect native text clipboard and portal file dialogs |
| `c7902d7d1428c459fe73606461bbdd8620c1765a` | 2026-10-18T19:15:18+02:00 | feat: render portable high-quality images with native mipmaps |
| `55287c20138f09e71ee0757c0451fca964ad5ee0` | 2026-10-18T19:29:19+02:00 | feat: preserve complete native Unicode text commits |
| `2cf305d6554d1b0770da1189d0597e1d67c584f2` | 2026-10-18T19:40:51+02:00 | feat: enable genuine managed automation peers in portable WPF |
| `b16fca1062bca2be466a8fb8bed7e133afba6995` | 2026-10-18T19:43:46+02:00 | docs: record NINA editor and desktop feasibility results |
| `b497800266917efc5b1fdd645da4bdbe3543e16d` | 2026-10-18T19:58:04+02:00 | fix: normalize visual guideline copies before portable rendering |
| `f7dcb2312164de7fdbbca592dd4b3892927cd3ed` | 2026-10-18T20:07:23+02:00 | fix: use portable font policy for Classic control resources |
| `9bd249881fe68fc2d423ad532f77d1084c704a66` | 2026-10-18T20:27:40+02:00 | feat: expose WPF Window and Button peers through native AT-SPI |
| `9a90ed9b21666ebad953219655bcd4fac0628724` | 2026-10-18T20:29:05+02:00 | fix: reuse device translation for uniform guideline offsets |
| `06e8216f779d284b118ce04427d03fa48f89ea76` | 2026-10-18T20:42:12+02:00 | docs: record font, guideline and native desktop feasibility checkpoints |
| `d23d8a661052b22382fad91304b6ee39fd2ffadd` | 2026-10-18T20:52:33+02:00 | feat: add managed portable TextBox preedit sessions |
| `d85b4fc748e154ad36b200b051101fb321834dea` | 2026-10-18T21:19:59+02:00 | feat: support retained non-tiled VisualBrush fills |
| `a18122207e81faef96dbe2e6a87cced9e8000af6` | 2026-10-18T21:54:54+02:00 | feat: expose observed primary-screen metrics and Classic control defaults |
| `8fbb2a7a3f544637d7413950529ac03c4a9223e2` | 2026-10-18T22:16:44+02:00 | feat: preserve TextBox composition ownership while preedit is hidden |
| `458f0b5a90eea111bce29304ace3b6b96241b9a5` | 2026-10-18T22:21:03+02:00 | docs: record screen, composition and NINA feasibility results |
| `db31625278649ec78ab757c4d7b044fd53ce8d33` | 2026-10-18T22:28:31+02:00 | feat: retain IBus preedit visibility and synchronize client handover |
| `15c7c697c301aa4b2b22c3090a53a2c5834c520b` | 2026-10-18T23:17:39+02:00 | feat: support portable geometry combination through Skia |
| `b81c905aa402a48f25809952f66e7c5d6b54442e` | 2026-10-18T23:17:54+02:00 | fix: skip invisible retained visual subtrees |
| `81ad28a6de9cd18db45328e434bb0714d928d38a` | 2026-10-18T23:41:21+02:00 | feat: render bounded portable WPF dashed pens |
| `54dff5b0c8ab10da226cb52e225276bda43ff55a` | 2026-10-18T23:49:18+02:00 | docs: record transport and rendering feasibility milestones |
| `cc728889b62dbed70553e815766d868cac6742d4` | 2026-10-18T23:53:01+02:00 | fix: reuse WPF cubic paths for nonuniform rounded fills |
| `f6b152ca146bcd1cda7c265ca976dcf7fb30ea38` | 2026-10-19T00:16:26+02:00 | feat: honor portable WPF taskbar visibility |
| `d18213a4a1747087ba068dddd9bc54af4940bf65` | 2026-10-19T01:01:10+02:00 | feat: compute portable WPF bounds for supported dashed strokes |
| `b6569d9a43ae29dc881af8a168c1ab5a4346eb0f` | 2026-10-19T01:02:40+02:00 | feat: support bounds for isolated hollow dashed runs |
| `d1a5145adda2f3309a8a2181b5bc9e642fe2a467` | 2026-10-19T01:15:09+02:00 | docs: record NINA image-view and geometry feasibility results |
| `c5c0fe8746dd0fc13ec9f4b84509b0fa3252cb6d` | 2026-10-19T01:28:05+02:00 | feat: host genuine WPF popups through the portable native backend |
| `fb38f5f455aa86130a47f32364362be36d24d70a` | 2026-10-19T02:12:39+02:00 | fix: render empty ImageBrush sources transparently |
| `2114907fc60a931da7bd34db397f41d46ca05d19` | 2026-10-19T02:17:49+02:00 | feat: support managed AvalonDock floating windows on Linux |
| `d4073e3e3e692365d643acccdb0876c01c1231a9` | 2026-10-19T02:52:10+02:00 | fix: use XI2 capture for held native mouse clicks |
| `27cb8861574eb0c72cc4d20969190f38841b139d` | 2026-10-19T03:22:42+02:00 | fix: retain line extrema in portable mixed-path bounds |
| `916b5bf6c938ee1a515180e3a0062bd20607566c` | 2026-10-19T03:49:11+02:00 | docs: record native capture and NINA imaging checkpoints |
| `0f41ca95eb5ed0b6095432cf899e98e595c2bd87` | 2026-10-19T16:18:12+02:00 | docs: record accepted RGB48 timing and native imaging progress |
| `0b49e8134744ecaf8254544fc9913490559f9bf8` | 2026-10-19T16:56:05+02:00 | feat: build the original NINA application against portable WPF |
| `5b3055b6c9da05634ea0e8dd0fb20247d7c7d80d` | 2026-10-19T17:02:50+02:00 | feat: support portable Window decorations transparency and topmost |
| `926de2b831a860206bd9097fbd4a72ac13bacae1` | 2026-10-19T17:15:03+02:00 | docs: record functional imaging and bounded NINA workflow evidence |
| `66984503da99872af955a4fb35a49121a665177d` | 2026-10-19T17:20:46+02:00 | feat: initialize the native host before NINA startup |
| `0944d158652c87639a5c98ac889951923543a206` | 2026-10-19T17:41:55+02:00 | fix: retain portable process rendering preferences |
| `e10c292bd241c61c2ef7ee172fd66a89bffe5bad` | 2026-10-19T17:43:10+02:00 | build: include pinned graphics and text redistribution notices |
| `85866eaadbe449e278fd61fdfb3bc87dcce97587` | 2026-10-19T17:47:05+02:00 | feat: support portable Center and Right paragraph alignment |
| `9af3897087063c762981bd40a3ce63ef16eb6a49` | 2026-10-19T17:49:01+02:00 | docs: record the approved owned Linux backend direction |
| `bf772aa910b6f0437a968b808f056a60497ee116` | 2026-10-19T17:57:45+02:00 | feat: decode local PNG BitmapImage resources and deferred clones |
| `057a94fed1e9784a5db7e21d73daa59063121765` | 2026-10-19T17:59:14+02:00 | refactor: compile attributed Unicode algorithms as maintained sources |
| `27a8d14759113b71b50583d1fe2224079111ae49` | 2026-10-19T18:00:02+02:00 | build: select the qualified Linux Skia native asset consistently |
| `9ed87a4bca2976dc0937fec8f8fbe608294ab7a3` | 2026-10-19T18:07:24+02:00 | feat: add the owned Linux X11 connection and GLib event pump |
| `fed24ae154d47053cc1183d12a925d58ae30b611` | 2026-10-19T18:32:02+02:00 | feat: implement session-only X11 clipboard selections |
| `b4094634892e605ceeeb4ed86e9fe0679cba01d1` | 2026-10-19T18:32:07+02:00 | feat: add owned GIO desktop portal transport and file dialogs |
| `05fdd11bb5b2c3490b98fd6ee19c24ccf7ba09a0` | 2026-10-19T18:34:20+02:00 | feat: source-build PresentationUI and preserve document viewer resources |
| `63a6d52c4aeb1e21a31c38eaa9006b63616c4cb3` | 2026-10-19T18:38:33+02:00 | docs: record the approved managed FlowDocument layout design |
| `b1b3bc92b7083d1d31313fd408daefd18669855e` | 2026-10-19T18:42:28+02:00 | build: retire the superseded Avalonia host feasibility probe |
| `e60440faf31f43de026123f2aa7e1fbdda799d40` | 2026-10-19T18:49:19+02:00 | feat: implement owned X11 windows and retained framebuffer presentation |
| `91360c2472c44ee9db9cc9b4311d59a39bdeeb56` | 2026-10-19T18:54:58+02:00 | feat: add simulator-only original NINA qualification builds |
| `608607b124182bd363e153bf07a8d6941db7f357` | 2026-10-19T18:58:25+02:00 | feat: port genuine NINA astronomy and nighttime data paths to Linux |
| `7ed4528561492cecbd3c969188c37fd0e1c4837f` | 2026-10-19T18:59:19+02:00 | docs: record sealed managed and PresentationUI compatibility proofs |
| `0c51569a9537533a4469d1fba4e407b46e7b5bbd` | 2026-10-19T19:09:45+02:00 | fix: observe native D-Bus closure before queued notifications |
| `49ecb1deae5c9e29b5b003ee27e01b450410e6d7` | 2026-10-19T19:12:00+02:00 | feat: preserve hidden document symbols in portable text formatting |
| `8972f808645ee05c283cce250bf6577bb4514ec6` | 2026-10-19T19:18:39+02:00 | feat: lay out genuine FlowDocument paragraphs without native PTS |
| `9eb8a6525ed63e6ce25326f5797570fac4b6457a` | 2026-10-19T19:23:43+02:00 | fix: accept automatic NaN line height in portable text metrics |
| `2e3e2174e2b2fde0a7f9ea0195024aa94c158124` | 2026-10-19T19:27:06+02:00 | feat: replace Avalonia native host dependencies with owned X11 integration |
| `4e79a8d2ad84230dfb598735cd046670f18e5ebb` | 2026-10-19T19:44:25+02:00 | build: validate pinned owned framework families for NINA |
| `44de8ccb30f4f23298f5a7875510c77ead7d8828` | 2026-10-19T19:49:03+02:00 | fix: validate NINA SystemEvents delivery against runtime manifest |
| `bb37c8c86693b0005129bbf0f0e7f18ef2f03ba3` | 2026-10-19T20:03:31+02:00 | docs: record owned backend qualification and first NINA startup boundary |
| `93e28c409695aab90079451fc192ce42b9efee80` | 2026-10-19T20:09:39+02:00 | fix: restore portable Window readiness and derived theme templates |
| `986c7d2d561643c8972fa1f583812f2dac635767` | 2026-10-19T20:11:19+02:00 | feat: format portable document modifiers and embedded objects |
| `ce7f7ad769492bec4c606ee7f7656ac395d33824` | 2026-10-19T20:12:45+02:00 | feat: lay out and navigate genuine FlowDocument child controls |
| `9ec2b2572c12991a5a15ec9acc43925c48597c3b` | 2026-10-19T20:15:51+02:00 | feat: render genuine RenderTargetBitmap through the portable raster target |
| `66eaebc4cb61145c88ef4021b661c4b768cc9682` | 2026-10-19T20:24:52+02:00 | feat: publish bitmap-backed Window icons through the owned X11 adapter |
| `bc9f04df9690da1f182404a0dcfbb9f1b0711fee` | 2026-10-19T20:36:21+02:00 | feat: decode genuine PNG and ICO frames in portable WPF |
| `45ff16261434778fe63092a973279ea2dd4e0148` | 2026-10-19T21:00:33+02:00 | fix: align portable RTL document navigation with retained text |
| `074aa3bab465ae26d59dc3b66b93db2d56236349` | 2026-10-19T21:09:01+02:00 | fix: refresh portable paragraph continuations for recreated text sources |
| `749128b590324822d138449efa578fa1b06ce33c` | 2026-10-19T21:09:35+02:00 | fix: validate portable Window icons before property mutation |
| `3551c9a7268fc79342b852833d62b7fa9641c479` | 2026-10-19T21:20:06+02:00 | docs: record owned WPF qualification and NINA startup boundary |
| `2509ce2b84f08be36e2db48ba465a0151921c05f` | 2026-10-19T21:41:38+02:00 | docs: record Linux window manager compatibility policy |
| `9f7638c85aefc9f783705e89388783aa931fbe49` | 2026-10-19T22:07:09+02:00 | feat: support source-backed frames and portable PNG encoding |
| `6b6aa808544723299fc5a75d22479adb382a2a3e` | 2026-10-19T22:18:24+02:00 | docs: record scoped PNG frame and encoding milestone |
| `704636e6e9dd77a788c4c60d1e0fa3ee4646e5b8` | 2026-10-19T22:59:17+02:00 | feat: add WindowChrome support to the owned X11 host |
| `86eed87652f4c179bf8d2057ff10e30899154356` | 2026-10-20T00:13:58+02:00 | feat: support styled inlines in portable FlowDocument layout |
| `e3417489702b7f41ac51cdb8ff26b4636099ef11` | 2026-10-20T00:17:37+02:00 | fix: preserve NINA documentation file paths on Linux |
| `821f6fcc4ba664e4dcddc96a68554e1bf3f3ad75` | 2026-10-20T00:48:31+02:00 | test: observe closed native windows without aborting the fixture |
| `2852615bb5f899a1db02dba46064b2bfbdb860ef` | 2026-10-20T00:54:41+02:00 | build: reuse one portable framework graph with disk preflight |
| `b79ed6e19c3b2bd76a7938ca435f2736cf4c6c99` | 2026-10-20T00:54:42+02:00 | fix: read portable mouse hover settings from the startup profile |
| `8e28709be3e20d558af6d3efd2a8b9b2e99ec667` | 2026-10-20T00:54:53+02:00 | build: pin the recovered NINA application component inputs |
| `0263f8a7345d59c3724464d84250900107c808a3` | 2026-10-20T01:11:23+02:00 | build: label Stage outputs without duplicating framework producers |
| `ed1196b6e8d1d8889d74d8b6c232937b28c1d6a3` | 2026-10-20T01:11:39+02:00 | feat: enumerate portable system fonts from the physical font catalog |
| `c38bfd97de35d094b4fc42b63e2a4994b28a814d` | 2026-10-20T01:32:45+02:00 | test: capture cached window metrics on restore failures |
| `99d397615d3d159aeeca8905c810b400619826d6` | 2026-10-20T01:37:42+02:00 | feat: lay out FlowDocument sections and lists with the managed formatter |
| `273c59dc4a8f5db7605d9783c885501310e91d3e` | 2026-10-20T01:43:58+02:00 | feat: adapt pinned AvalonEdit caret and cursor behavior for portable WPF |
| `83a6f264ad1e7ad51608b01239f382358e9f54ae` | 2026-10-20T02:00:01+02:00 | test: preserve the native NINA scientific imaging qualification recipe |
| `0180ffc96f6b63829b81043459e7e348ed1f401e` | 2026-10-20T02:01:25+02:00 | build: align Windows.Core notices with the selected runtime origin |
| `db79b67cea60623d14dc422f66f9891f68c01bba` | 2026-10-20T02:06:19+02:00 | docs: record current NINA startup and owned WPF qualification boundaries |
| `80ddf3e2d785360f84eceaa0cc7c92c85a06ff0d` | 2026-10-20T02:10:25+02:00 | build: bind NINA qualification to reviewed portable editor components |
| `b797a40e5f84472a86c515c14845ca6c3cf6d222` | 2026-10-20T02:23:43+02:00 | docs: identify deferred NINA imaging and survey drawing boundaries |
| `2ca0f4f7af520f41243b17bd5a9b6a04c8712492` | 2026-10-20T02:29:49+02:00 | test: preserve and qualify NINA rich-text editor workflows |
| `324eb4bf6140d18a9a53a1b91cff7c65be4f6b51` | 2026-10-20T02:51:53+02:00 | fix: support portable text drawing axis inversion |
| `7ff3b0a2361d697d56eb1d759e173cc09578a1e1` | 2026-10-20T03:13:58+02:00 | fix: synchronize portable pointer coordinates after window moves |
| `f2dea198f861fb57e0a3106f632a219dc196ee95` | 2026-10-20T03:14:43+02:00 | test: make native X11 title searches atomic |
| `cdc392e949ef86c3b414b0712b602d4875d6e3fa` | 2026-10-20T03:16:22+02:00 | feat: support portable managed MessageBox dialogs |
| `f03fc3311a4fa01055a70ca6389858a7a4197b2d` | 2026-10-20T03:48:40+02:00 | feat: support managed FlowDocument tables and inline children |
| `7e82b4bd3810ca9417348cc6a9e0a35b9756637d` | 2026-10-20T04:33:15+02:00 | build: produce portable packages from the owned build graph |
| `43636edc41bbb41926ac190cd2ef99800a3f8d21` | 2026-10-20T04:54:32+02:00 | test: trace native origins across window state restores |
| `b7b4855f9484458917b73a5a12cc41d8b681f506` | 2026-10-20T04:59:37+02:00 | test: qualify clean portable packages with named Microsoft references |
| `264e3f75beedbf9070d50be037b4f201923767a5` | 2026-10-20T05:29:11+02:00 | test: declare the complete-view virtual desktop size |
| `d7fde54e100179bd105dddbfa5f4fc2bfc8086d4` | 2026-10-20T05:31:24+02:00 | docs: record the local WPF and NINA end-of-day handover |
| `81a49e5705b0e479f7adc6abc467b3daa5576fa9` | 2026-10-20T18:51:12+02:00 | docs: finalize the October 20 WPF and NINA handover |
| `c30eb2b182fb3373ed672ab5b7c9f71dfb57530f` | 2026-10-20T20:22:55+02:00 | test: add the qualified original NINA Markdown replay |
| `edff8eec0f6de089d6795acb916117554c56baf9` | 2026-10-20T21:03:05+02:00 | fix: report portable desktop work areas from native screen metrics |
| `147fbb45a04ba724abe0255bfbd23bf08150dfe5` | 2026-10-20T21:04:12+02:00 | feat: center portable windows on their initial show |
| `f20c722fa633b4518d1c1287a865d9162d539674` | 2026-10-20T21:04:58+02:00 | fix: support empty portable Window client sizes |
| `0ddf6d10d21018942a697b509ab8ae59f6a602d3` | 2026-10-20T21:07:20+02:00 | feat: add a private native window bridge for portable docking |
| `b011d65e71de231fb92d4642b19ca831bfedb72b` | 2026-10-20T21:34:24+02:00 | feat: enable original AvalonDock pointer docking on Linux |
| `adddb9367780989d889ed3bd9c0734cb63ef9cd7` | 2026-10-20T21:38:58+02:00 | test: preserve generated Linux package consumer sources |
| `5fd1439f278c263a6fe756cc4c4af5567f10ef66` | 2026-10-20T21:47:47+02:00 | test: retain generated complete-view sources for verification |
| `7fe667c5fe1a61236e9174bef18d4e58586834a6` | 2026-10-20T21:51:25+02:00 | fix: guard Windows display events in portable NINA views |
| `5cab8e46d823fdc1b4089fd70dc1bcbf537f1dd1` | 2026-10-20T22:07:10+02:00 | test: add a standalone packaged WPF desktop probe |
| `cc7156151f372c16efcfed75a264a8c543e90ac2` | 2026-10-20T22:12:47+02:00 | docs: prioritize NINA startup and its image dependencies |
| `f2ccca0c6b359648cf10ba89b6850d7e76c039ab` | 2026-10-20T22:20:07+02:00 | feat: render NINA star annotations through portable WPF |
| `52f15744910dcefae9b8fe6a6d384dd0d5a15084` | 2026-10-20T22:31:46+02:00 | feat: port NINA stretching and star detection to owned buffers |
| `26717b2e913126e8c38fe51d04e51841e882c4a7` | 2026-10-20T22:44:00+02:00 | docs: record Linux NINA launch and simulator preparation milestone |
| `ec8a250a0d34b1229d95fd5b9c2d94711e54e662` | 2026-10-20T23:02:45+02:00 | fix: render combined geometry clips through the existing path conversion |
| `463edd89a87dc3d5712081f9613cdcc7bcce968f` | 2026-10-20T23:12:51+02:00 | docs: record NINA simulator connection and accepted cache filters |
| `02be9602066c6f1d17fb1f5e9396f7be83884858` | 2026-10-20T23:32:58+02:00 | feat: render retained DrawingImage sources on the portable backend |
| `9b4fea5aa51311cab291085611490db664b338df` | 2026-10-20T23:33:12+02:00 | feat: support NINA JPEG caches and portable bitmap transforms |
| `73efdfb23856cda1c7fd5a8415d906799211d230` | 2026-10-20T23:36:00+02:00 | fix: support hollow dashed bounds used by NINA plots |
| `bb88f03be5a0af7dc892fdeaac6af2316918c0f3` | 2026-10-20T23:40:46+02:00 | docs: record native NINA Imaging initialization and next tooltip boundary |
| `03edd88ba6491cd5418964ad92580ae32d71ed10` | 2026-10-20T23:49:11+02:00 | fix: disable native tooltip animation queries on the portable backend |
| `16e092972fc989978f18f5a4b37b1dae2733c505` | 2026-10-20T23:54:24+02:00 | feat: render NINA sky maps through the owned WPF backend |
| `25011534bda7a49a1f1a7a5d9db73cfc82282535` | 2026-10-20T23:55:34+02:00 | docs: record NINA tooltip replay and isolated Framing rendering fault |
| `f0a179f5e33f11db243f7b264c3144132722b551` | 2026-10-21T00:07:41+02:00 | fix: skip transform conversion for empty portable geometry |
| `cc34a3290149010f33a7fbf3c3dde274d589e09b` | 2026-10-21T00:14:20+02:00 | feat: support mouse-relative popups on the owned Linux backend |
| `9d9422eb6adf6d71efa2ca98af1f301fea74b859` | 2026-10-21T00:27:50+02:00 | docs: record NINA simulator imaging and Framing milestones |
| `7e961a07fd7934e71c9b390284de13a3a4478157` | 2026-10-21T00:38:27+02:00 | docs: record NINA cache workflow and preserved fault shutdown |
| `138cb5f3c72f3beb27fa040af0ff3099c01aa1a5` | 2026-10-21T00:57:11+02:00 | feat: provide portable virtual desktop metrics for saved layouts |
| `953c2be4a05a4fe7807dbfd87f8a07110c9f4c36` | 2026-10-21T00:57:17+02:00 | feat: render retained DrawingBrush shape fills on the portable backend |
| `aeb11e6aff88445b670c3415db5409acc4222391` | 2026-10-21T01:16:15+02:00 | test: preserve reproducible NINA framing and cache qualification |
| `8a498fd154e304e40398e191b577a2fbefbe0802` | 2026-10-21T01:18:08+02:00 | docs: record native NINA capture lifecycle and remaining workflow repairs |
| `1923fe2d0f56e5e5333c94c83a3af4e0f8c68fdf` | 2026-10-21T02:00:13+02:00 | feat: support managed Gray256 palettes for NINA offline sky maps |
| `6866ac92e03a0e43aef3214377e4169d9071f071` | 2026-10-21T02:00:19+02:00 | feat: render NINA sequence drag with bounded Gaussian blur |
| `3c84dd9508f016fcdc598b0ae74bed0428791523` | 2026-10-21T02:00:35+02:00 | fix: preserve WPF outer sizing when native window frames change |
| `425a842a4c829ab3a1744ee421c13a8a0f111c19` | 2026-10-21T02:00:42+02:00 | feat: provide portable menu animation and hover delay settings |
| `3363744379f97d67e6014b044a5c8516159f11b7` | 2026-10-21T02:01:38+02:00 | docs: record qualified NINA palette blur menu and frame runtime |
| `c1ec9ef7d6ab8e80add1b41a1ef17fd3c1871274` | 2026-10-21T02:23:03+02:00 | docs: record native NINA framing progress and remaining focus and file gates |
| `d032f6798306926e082f0d74a75deac9d016cd26` | 2026-10-21T02:43:46+02:00 | docs: record hidden placement diagnosis and CFITSIO native feasibility |
| `723e5860aaf62ed026d34ac70e20835af9d9d060` | 2026-10-21T02:49:51+02:00 | fix: support rounded dashed WPF focus bounds and painting |
| `c898bed42153d1f85cedb85d6ac64de739f7c08e` | 2026-10-21T02:51:15+02:00 | fix: preserve hidden WPF window placement across native unmap |
| `b09c297ebcd266f5c6d31126388f16c5a3454e7c` | 2026-10-21T03:04:53+02:00 | feat: enable opt-in WPF diagnostics for portable NINA startup |
| `ae0644dbe2c507d20f900645b246fa685c89f0c4` | 2026-10-21T03:05:44+02:00 | fix: normalize NINA image pattern separators before substitution |
| `08e480b93725e60eb3695f388e291f96f44b17e9` | 2026-10-21T03:14:09+02:00 | docs: record native NINA Framing gains and targetless popup blocker |
| `f092c7e8b1b78928095741ef0423c2c87f4c8299` | 2026-10-21T03:23:08+02:00 | feat: support Linux CFITSIO in NINA image loading and saving |
| `0b12eb77258759b08388fde0f5e050ebe480ce80` | 2026-10-21T03:46:14+02:00 | fix: open unanchored WPF context menus from active input source |
| `5967f51cbd88cb67792cf99db578cdb62c5f5e43` | 2026-10-21T03:56:57+02:00 | docs: record qualified popup runtime and integrated NINA launch |
| `4d7ef9efeae4e9fbe9e5420acc81ea457df17de1` | 2026-10-21T04:11:26+02:00 | docs: record Linux sequence progress and contended wait blocker |
| `b71565e0183c0fe6a0938815d7977ed85a0c6298` | 2026-10-21T04:35:25+02:00 | fix: use CLR waits for portable weak-event locks |
| `5aaa06b9186fe2e37a528ef1d1a03a275b751183` | 2026-10-21T04:48:57+02:00 | docs: record repaired portable package qualification |
| `76c50496743de9c584f90223ba8fa33baeeeb49f` | 2026-10-21T05:02:55+02:00 | docs: record NINA build through portable WPF packages |
| `3cd57ca1d4710c6077b99d68ec9a9734194dbc34` | 2026-10-21T05:07:39+02:00 | docs: explain NINA App-only portable package builds |
| `351d5d7645987b8f5d2f40a20469d496d9ed9090` | 2026-10-21T05:12:52+02:00 | docs: record native NINA sequence restart recovery |
| `165565b34e168461741ca93bd2be6787b9199d51` | 2026-10-21T05:41:40+02:00 | docs: record native NINA palette drag and cancellation |
| `4fde1b80368ece042e91b8b01485a78c41113729` | 2026-10-21T05:49:04+02:00 | docs: preserve packaged NINA image failure and restart state |
| `c31df8c277689684f6c9e6d30e50a2723eeb8548` | 2026-10-21T05:53:44+02:00 | fix: isolate Windows bitmap code in NINA image methods |
| `6884fc89982b4bd0aa0ece2360119ef57e77ec75` | 2026-10-21T05:56:29+02:00 | docs: record Accord metadata proposal and docking diagnostics |
| `98040e581d0784f88f64b1f30424793ab971ee17` | 2026-10-21T05:58:48+02:00 | docs: explain portable components and approve Accord adaptation |
| `ec2761707516af86b13bcdd14610f250b556b2e4` | 2026-10-21T06:14:36+02:00 | fix: remove GDI metadata calls from NINA's Accord image path |
| `94f78b70c6db25a23ca948a925c24784dd1c38e0` | 2026-10-21T06:22:48+02:00 | docs: record qualified Accord payload and fresh NINA launch |
| `6336014c681f643aee86157ef217c5f8ce41e737` | 2026-10-21T06:29:16+02:00 | docs: record NINA FITS save and ImageBrush display blocker |
| `97c1da741fa0e854425605e75ee859ca95e1d64a` | 2026-10-21T07:30:22+02:00 | fix: support bitmap ImageBrush fills in the portable renderer |
| `1e5f9ba86ea4fd60ec3b0b047838ee286d6654af` | 2026-10-21T08:02:10+02:00 | docs: record qualified ImageBrush packages and NINA gradient blocker |
| `49107f3e1e1dcb2394ab5eccbb0ad6385b3388de` | 2026-10-21T08:25:23+02:00 | fix: support linear gradient fills in the portable renderer |
| `b57ff8a3fda5c29e53bea29cbc478cc791648dd8` | 2026-10-21T09:06:32+02:00 | docs: record packaged NINA capture display and FITS reload blocker |
| `f25d9ef509bc65531be5fbd8d578f912305b73a6` | 2026-10-21T09:18:50+02:00 | fix: defer Linux LibRaw loading until raw conversion |
| `4f3861791e427fdc5aaa86a7ef41571f49afd519` | 2026-10-21T09:30:16+02:00 | docs: record successful NINA FITS reload and imaging recovery |
| `b6b30ebc68f184144f46fcad2c650ed2cf094491` | 2026-10-21T10:14:21+02:00 | fix: include AvalonDock notices in portable NINA output |
| `71e9f0f8f945326d3f12b368f5e8659cbad41c64` | 2026-10-21T10:18:48+02:00 | fix: restore logical focus after portable native activation |
| `3dc9ca52efdadaed0ebcaf359eb7e8909cd3e926` | 2026-10-21T11:35:09+02:00 | docs: record final5 package qualification and staged NINA |
| `e3a4cc7340044bf97bdab021773707357fe33ee2` | 2026-10-21T11:54:12+02:00 | docs: record final5 NINA launch and imaging replay |
| `f2e8d68f9a79e4b0d504371d489e1fef3a3dbaeb` | 2026-10-21T12:24:12+02:00 | docs: record final5 simulator resource pilot results |
| `d1b4e2967d57618972518bbca8153d3452e12cfe` | 2026-10-21T12:25:46+02:00 | docs: clarify original NINA histogram background |
| `4a6cea11c10984f812b1387040ee5b73b980f2fa` | 2026-10-21T12:28:37+02:00 | docs: reconcile feasibility report with final5 NINA evidence |
| `1ebfb4b08e57c53ed608e8492720ceb846191713` | 2026-10-21T12:40:14+02:00 | docs: document Linux package prerequisites and scope |
| `6b78e5b32b650ed6151631a6b7c72f53970744da` | 2026-10-21T12:53:14+02:00 | docs: record final5 self-contained package verification |
| `623167b39e4faff8e0ed9ce2a53f40b2887a27a5` | 2026-10-21T16:37:18+02:00 | docs: record NINA view collection and docking observations |
| `d2d9dc632a96b095a67b2b7ad777645b6a550eb9` | 2026-10-21T16:43:18+02:00 | fix: restore manager ancestry for portable floating tabs |
| `b08446cecc44d19adf6ac794fa04e0b9fe02c398` | 2026-10-21T16:59:15+02:00 | docs: qualify final5 SDK compilation on Ubuntu 22 |
| `2b714fab11a974aa5105b3a4a0b44c81f7b03a95` | 2026-10-21T17:04:34+02:00 | docs: qualify NINA clipboard and sequence file dialogs |
| `1a8c9b6d07d656a860053482bcaa734bd2e84ec0` | 2026-10-21T17:21:24+02:00 | docs: distinguish profiler failure from normal NINA startup |
| `e216990059864d3eda194645faf223c9a88a031c` | 2026-10-21T17:28:35+02:00 | fix: align portable docking guides with native client geometry |
| `0ff1e0e780883328f195c82c68b46ca39cef1bad` | 2026-10-21T21:45:14+02:00 | docs: record Windows incident audit and restrict testing to Ubuntu |
| `5977846788232acfdf4087d4939894a20f6b0422` | 2026-10-21T22:57:19+02:00 | docs: identify SDK PATH accumulation and record verified cleanup |
| `fee80950bfbef515fbd01abb64659b65f75a7ee1` | 2026-10-21T23:06:34+02:00 | build: guard portability SDK calls against persistent PATH changes |
| `7ef09e47c222c071d988d7f78c17ab9b85130f3a` | 2026-10-21T23:32:10+02:00 | fix: keep portable docking drags anchored to native coordinates |
| `913a8a82a28427dcbac7f25e004075d9239a845e` | 2026-10-22T00:09:51+02:00 | docs: record current package and desktop qualification evidence |
| `87e4b29bcbf2653228f9b9624b81594f09703d0f` | 2026-10-22T00:15:56+02:00 | fix: decode indexed PNG assets used by docking guides |
| `71925c221710dc6f0969843b2bbec38fb8ae7109` | 2026-10-22T00:43:19+02:00 | docs: qualify repaired packages and native docking replay |
| `bcf5e877f6af41a431391b8d66d53e70a520256d` | 2026-10-22T00:52:40+02:00 | docs: scope initial Linux qualification to one monitor |
| `dcdc5328df687dec3739b57691308ea65aa8125f` | 2026-10-22T01:09:22+02:00 | docs: record compositor scaling and diagnostic limits |
| `ae6373d33c1e912c5f98e690d1a77a2bc0448bcc` | 2026-10-22T01:16:35+02:00 | docs: record completed Windows resource reference |
| `d73212b80d437243468b44e7e3b50c91911a6fa8` | 2026-10-22T01:25:17+02:00 | docs: align current plan with desktop qualification results |
| `a19fe9a7e74e42592d24b809c65bd8051a5e27ef` | 2026-10-22T01:46:35+02:00 | docs: qualify native Xorg DPI and keyboard focus |
| `950b604c93cfb0ff01a43dcfc5cfc302448d61b9` | 2026-10-22T02:14:52+02:00 | docs: record Linux resource collector compatibility fixes |
| `f7df4499ff75ca14242c1539101102556fd24f6e` | 2026-10-22T03:30:36+02:00 | docs: prioritize NINA functional gaps before endurance |
| `629112d315d9fd2d62be7c90ef549518e0d78ebc` | 2026-10-22T03:37:11+02:00 | fix: avoid Windows TSF discovery for portable text input |
| `c720a01101cd7551ba15237a9050154d903bf39d` | 2026-10-22T20:09:27+02:00 | docs: hand over NINA functional readiness and Linux resume steps |
| `d5ed7800abb80d2d7dcc7e956dca85df2f6aa3b3` | 2026-10-22T22:54:31+02:00 | Record native final8 packages and original NINA input replay |
| `55ce1c08df01b154a128536d075ca4db46b5ce08` | 2026-10-23T00:58:27+02:00 | Isolate NINA raster Windows resources from Linux JIT |
| `4b0da75c8ad5fe3ebe546e439d8cfb90fee362fa` | 2026-10-23T01:45:25+02:00 | Support native Linux OpenFolderDialog through shared item dialog lifecycle |
| `bafb5915c1b1ec7938a482df4c6e847dd8ad7079` | 2026-10-23T01:46:04+02:00 | Preserve native directory separators in NINA folder settings |
| `2a9c0e11cbf0086ebd908350e70f613067955aa9` | 2026-10-23T01:46:05+02:00 | Keep render-only border pens from mentoring live bound brushes |
| `66c599ba1c3fdb723f5c8a0306fb9edc55cb19bd` | 2026-10-27T16:56:32+01:00 | docs: provide complete WPF and NINA onboarding handover |

## Sources

- Local Git history at the exact baseline and source HEAD above.
- [[06 - Sources/01 - Conversation decision register#C25 - Historical reconstruction request]]
