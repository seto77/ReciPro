# ReciPro

[![Latest Release](https://img.shields.io/github/v/release/seto77/ReciPro?logo=github)](https://github.com/seto77/ReciPro/releases/latest)
[![Documentation](https://img.shields.io/badge/%F0%9F%93%96_Manual-11_languages-blue)](https://seto77.github.io/ReciPro/ko/)
[![License: MIT](https://img.shields.io/badge/License-MIT-green)](https://github.com/seto77/ReciPro/blob/master/LICENSE.md)
[![GitHub Stars](https://img.shields.io/github/stars/seto77/ReciPro?style=social)](https://github.com/seto77/ReciPro/stargazers)

<!-- 260804Cl: ../../README.md (英語) の翻訳版。英語版を更新したら本ファイルも追随させること。 -->
[English](../../README.md) | [日本語](README.ja.md) | [Deutsch](README.de.md) | [Français](README.fr.md) | [Español](README.es.md) | [Italiano](README.it.md) | [Русский](README.ru.md) | [简体中文](README.zh-Hans.md) | [繁體中文](README.zh-Hant.md) | **한국어** | [Português](README.pt.md)

**결정학과 전자현미경학을 위한 무료 오픈소스 Windows 소프트웨어입니다.**

결정을 고르고 마우스로 돌리면 3D 구조, 스테레오넷, 회절 패턴이 실시간으로 함께 움직입니다. 같은 결정에 대해 SAED, CBED, HRTEM, STEM, STEM-EDX, EBSD를 동역학 이론(블로흐파 방법)으로 시뮬레이션할 수 있습니다. 직접 측정한 SAED와 EBSD 패턴의 지수 매기기도 지원합니다.

### [⬇ 다운로드](https://github.com/seto77/ReciPro/releases/latest) &nbsp;·&nbsp; [📖 매뉴얼](https://seto77.github.io/ReciPro/ko/) &nbsp;·&nbsp; [🆕 릴리스 노트](https://seto77.github.io/ReciPro/ko/release-notes/) &nbsp;·&nbsp; [📝 인용](#인용)

https://github.com/user-attachments/assets/6b0234dd-f2d6-49db-b146-bb74cf6021b6

| [<img src="../src/assets/readme/structure.png" width="270" alt="3D 구조">](https://seto77.github.io/ReciPro/ko/5-structure-viewer/) | [<img src="../src/assets/readme/saed-kikuchi.png" width="270" alt="SAED + 키쿠치 밴드">](https://seto77.github.io/ReciPro/ko/7-diffraction-simulator/) | [<img src="../src/assets/readme/cbed.png" width="270" alt="CBED">](https://seto77.github.io/ReciPro/ko/7-diffraction-simulator/3-cbed-simulation/) |
|:---:|:---:|:---:|
| **3D 구조**<br>스피넬 | **SAED + 키쿠치 밴드**<br>스피넬 [111] | **CBED**<br>실리콘 [111] |
| [<img src="../src/assets/readme/stem-edx.png" width="270" alt="STEM-EDX 원소 맵">](https://seto77.github.io/ReciPro/ko/9-hrtem-stem-simulator/2-stem-simulation/) | [<img src="../src/assets/readme/ebsd.png" width="270" alt="EBSD">](https://seto77.github.io/ReciPro/ko/12-ebsd-simulation/) | [<img src="../src/assets/readme/symmetry.png" width="270" alt="공간군 그림">](https://seto77.github.io/ReciPro/ko/2-symmetry-information/) |
| **STEM-EDX 원소 맵**<br>Al-K, 스피넬 [110] | **EBSD**<br>스피넬, 20 kV | **공간군 그림**<br>*P*4₂/*mnm* |

## 2026년의 새로운 기능

* **AI 어시스턴트로 ReciPro 사용하기** (미리 보기). ReciPro를 Claude, ChatGPT (Codex) 또는 Google Antigravity에 등록하고 평소 쓰는 말로 요청하세요. *“석영의 [0001] 방향 동역학 SAED 패턴을 200 kV, 두께 10~200 nm에서 계산해 줘.”* 계산은 사용자의 PC에서 실행됩니다. [설정 방법](https://seto77.github.io/ReciPro/ko/20-macro/4-ai-mcp/)
* **직접 측정한 EBSD 패턴의 지수 매기기.** 실험 패턴을 불러와 방위를 찾고, 검출기 기하를 자동으로 보정하고, 동역학 시뮬레이션과 비교합니다. [EBSD](https://seto77.github.io/ReciPro/ko/12-ebsd-simulation/)
* **STEM-EDX 원소 맵.** K, L, M 껍질의 맵을 STEM 이미지와 함께 계산합니다. 저지수 정대축에서는 새로운 STEM 계산 방법(*행렬 공유*)을 사용해 입사 방향 사이의 보간이 필요 없습니다. [STEM](https://seto77.github.io/ReciPro/ko/9-hrtem-stem-simulator/2-stem-simulation/)
* **ALCHEMI** (미리 보기). 결정을 기울일 때 각 원자 자리의 X선 수율이 어떻게 변하는지 계산하여 도판트가 어느 자리를 차지하는지 알아봅니다. [ALCHEMI](https://seto77.github.io/ReciPro/ko/7-diffraction-simulator/4-alchemi-simulation/)
* **공간군 그림과 군–부분군 관계.** 대칭 요소를 *International Tables* Vol. A 형식으로 그리거나 3D 구조 위에 직접 표시하고, Bärnighausen 트리로 부분군과 초군을 따라갈 수 있습니다. [대칭](https://seto77.github.io/ReciPro/ko/2-symmetry-information/)
* **더 쉬운 사용, 더 편한 논문 작성.** 11개 언어, 다크 모드, Windows on Arm용 네이티브 패키지, SVG·PDF 그림 출력, 3MF·STL·GLB 3D 모델 출력을 지원합니다.

모든 변경 사항은 [릴리스 노트](https://seto77.github.io/ReciPro/ko/release-notes/)를 참조하세요.

## ReciPro로 할 수 있는 일

| 목적 | ReciPro의 기능 |
|---|---|
| **결정 찾기** | 21,000개가 넘는 구조(AMCSD)를 내장하여 오프라인으로 검색; 약 535,000개의 구조(COD)를 선택하여 다운로드; CIF·AMC 가져오기. [결정 데이터베이스](https://seto77.github.io/ReciPro/ko/1-crystal-database/) |
| **구조 보기** | 원자, 결합, 다면체, 격자면, 결정 외형, 대칭 요소를 3D로 표시; 회전 동영상 저장. [구조 뷰어](https://seto77.github.io/ReciPro/ko/5-structure-viewer/) |
| **대칭 다루기** | 230개 공간군의 530가지 설정 모두 지원: 와이코프 위치, 소멸 규칙, 설정 간 변환, 부분군과 초군. [대칭](https://seto77.github.io/ReciPro/ko/2-symmetry-information/) |
| **방향과 면 그리기** | 대원을 포함한 울프 네트와 슈미트 네트, 벡터 그래픽 출력. [스테레오넷](https://seto77.github.io/ReciPro/ko/6-stereonet/) |
| **회절 시뮬레이션** | 전자: SAED, 세차 전자회절(PED), CBED, LACBED, 키쿠치 밴드. X선과 중성자: 단결정 패턴과 디바이 고리; X선 프리세션 카메라와 후방 반사 라우에. [회절 시뮬레이터](https://seto77.github.io/ReciPro/ko/7-diffraction-simulator/) |
| **TEM·STEM 이미지 시뮬레이션** | 선형 또는 비선형(TCC) 결상의 HRTEM; BF, ABF, LAADF, HAADF STEM; STEM-EDX; 두께 및 디포커스 시리즈. [HRTEM](https://seto77.github.io/ReciPro/ko/9-hrtem-stem-simulator/1-hrtem-simulation/), [STEM](https://seto77.github.io/ReciPro/ko/9-hrtem-stem-simulator/2-stem-simulation/) |
| **SEM 신호 시뮬레이션** | 몬테카를로법으로 구한 후방산란 전자 분포를 가중치로 적용한 EBSD 패턴; 전자 궤적. [EBSD](https://seto77.github.io/ReciPro/ko/12-ebsd-simulation/), [전자 궤적](https://seto77.github.io/ReciPro/ko/8-electron-trajectory/) |
| **실험 패턴의 지수 매기기** | SAED 이미지(TIFF, DM3/DM4 등)의 스폿 자동 검출과 피팅; EBSD 패턴의 라돈 방식 또는 사전 방식 검색. [Spot ID](https://seto77.github.io/ReciPro/ko/11-spot-id-v2/), [EBSD](https://seto77.github.io/ReciPro/ko/12-ebsd-simulation/) |
| **기울임 계획하기** | 정대축을 빔과 나란하게 맞추는 고니오미터 또는 이중 기울임 홀더의 각도 계산. [회전 기하학](https://seto77.github.io/ReciPro/ko/4-rotation-geometry/) |
| **산란 데이터 찾아보기** | X선, 전자, 중성자의 산란 인자, 흡수, 형광, 저지능. [빔 상호작용](https://seto77.github.io/ReciPro/ko/3-beam-interaction/) |
| **자동화** | Python 문법의 매크로를 편집기, 명령줄 또는 다른 프로그램에서 실행. [매크로](https://seto77.github.io/ReciPro/ko/20-macro/) |

ReciPro가 처음이라면 [매뉴얼](https://seto77.github.io/ReciPro/ko/)부터 보세요. 시뮬레이션에 사용하는 식은 [블로흐파 방법 부록](https://seto77.github.io/ReciPro/ko/appendix/a3-bloch-wave/)에 있습니다. ReciPro는 오른손 [좌표계](https://seto77.github.io/ReciPro/ko/appendix/a1-coordinate-system/1-orientation/)를 사용하며, Thermo Fisher Scientific의 EBSD 소프트웨어와 호환됩니다.

## 설치

| 패키지 | 대상 | 필요한 환경 |
|---|---|---|
| [**ReciPro-setup.msi**](https://github.com/seto77/ReciPro/releases/latest/download/ReciPro-setup.msi) | 대부분의 사용자 | Windows와 [.NET Desktop Runtime 11.0](https://dotnet.microsoft.com/download/dotnet/11.0) |
| [**ReciPro-v.X.XXX.zip**](https://github.com/seto77/ReciPro/releases/latest) (포터블) | 소프트웨어를 설치할 수 없는 PC: 압축을 풀고 바로 실행 | Windows만 필요 |
| [**arm64**: MSI와 ZIP](https://github.com/seto77/ReciPro/releases/latest) (실험적) | Windows on Arm | MSI: .NET Desktop Runtime 11.0 (Arm64); ZIP: Windows만 필요 |

* **Windows에서 경고가 표시되나요?** SmartScreen이나 Smart App Control은 아직 다운로드한 사람이 적은 소프트웨어에 경고를 표시할 수 있습니다. ReciPro는 반드시 [공식 릴리스 페이지](https://github.com/seto77/ReciPro/releases/latest)에서 다운로드하세요. x64 버전은 디지털 서명되어 있으며, 확인 방법은 [코드 서명 정책](../../CODE_SIGNING.md)에 있습니다.
* **macOS**는 공식 지원 대상이 아니지만, x64 포터블 ZIP이 Wine을 통해 Apple Silicon에서 작동한다는 보고가 있습니다. Ryo Fukushima (JAMSTEC)의 [안내](https://github.com/Ryo-fkushima/ReciPro_macOS_memo)와 [문제 해결](https://seto77.github.io/ReciPro/ko/troubleshooting/)을 참조하세요.

## 코드 서명 정책

[<img src="https://signpath.org/assets/favicon-50x50.png" alt="SignPath" height="20">](https://about.signpath.io/) Windows용 무료 코드 서명은 [SignPath.io](https://about.signpath.io/)가 제공하며, 인증서는 [SignPath Foundation](https://signpath.org/)에서 발급합니다.

v.4.942 부터 릴리스 산출물(*ReciPro-setup.msi* 설치 파일과 포터블 *ReciPro.exe*)은 자동화된 릴리스 파이프라인의 일부로 Windows Authenticode 서명이 적용되며, 각 서명 요청은 공개 전에 메인테이너가 검토하고 수동으로 승인합니다. 서명 범위, 설치 파일 검증 방법, 의심스러운 산출물 신고 방법을 포함한 전체 정책은 [CODE_SIGNING.md](../../CODE_SIGNING.md)를 참고하세요.

## 인용

연구에 ReciPro를 사용했다면 다음 논문을 인용해 주세요.

> Seto, Y. & Ohtsuka, M. (2022). *J. Appl. Cryst.* **55**, 397–410. [doi:10.1107/S1600576722000139](https://doi.org/10.1107/S1600576722000139) ([PDF](https://github.com/seto77/ReciPro/blob/master/docs/ReciProSetoOhtsuka2022.pdf))

STEM-EDX 또는 ALCHEMI 결과를 사용했다면 이온화 데이터셋([doi:10.5281/zenodo.22643468](https://doi.org/10.5281/zenodo.22643468))도 함께 인용해 주세요. 사이드바의 **Cite this repository**에서 논문의 BibTeX와 APA 형식을 얻을 수 있습니다.

ReciPro는 2002년부터 개발되어 2020년부터 GitHub에 공개되어 있습니다. 37,000회 이상 다운로드되었고, 논문은 200회 이상 인용되었습니다(Dimensions, 2026년 12월).

## 개인정보 보호

ReciPro는 사용자의 PC에서 실행됩니다. 원격 측정 기능이 없으며 사용자의 데이터를 업로드하지 않습니다. 인터넷에는 업데이트를 확인하거나 COD 데이터베이스를 불러올 때만 연결합니다. 데이터베이스가 없거나 변경된 경우에는 다운로드합니다.

AI 연동은 사용자가 등록하기 전까지 작동하지 않습니다. 사용할 때는 대화 내용과 ReciPro가 돌려준 결과가 일반적으로 AI 어시스턴트 제공업체로 전송됩니다. 사용자가 직접 가져온 CIF 파일의 경우, 기본 설정에서는 원자 좌표와 그로부터 계산한 그림·강도를 돌려주지 않습니다. [자세히](https://seto77.github.io/ReciPro/ko/20-macro/4-ai-mcp/#own-crystals)

## 저자, 라이선스, 데이터 출처

* [Yusuke Seto](https://yseto.net/en/home-e)와 [Masahiro Ohtsuka](https://researchmap.jp/7000002999?lang=en)가 개발합니다. 질문과 버그 신고는 [Issues](https://github.com/seto77/ReciPro/issues)에 남겨 주세요.
* ReciPro는 [MIT 라이선스](../../LICENSE.md)로 배포됩니다.
* 이온화 데이터 표와 원자 산란 인자 세트 중 하나는 [Temari](https://github.com/seto77/Temari)에서 가져온 것으로, 별도로 CC BY 4.0 라이선스를 따릅니다([doi:10.5281/zenodo.22643468](https://doi.org/10.5281/zenodo.22643468), [doi:10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415)). ReciPro에는 수정한(다시 묶고 다시 양자화한) 사본이 들어 있습니다. [제3자 고지](../../THIRD-PARTY-NOTICES.md)를 참조하세요.
* 결정 데이터: AMCSD (Downs & Hall-Wallace, 2003, *Am. Mineral.* **88**, 247–250), COD ([Gražulis et al., 2009](https://doi.org/10.1107/S0021889809016690); [2012](https://doi.org/10.1093/nar/gkr900)).
