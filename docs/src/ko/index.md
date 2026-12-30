# ReciPro 매뉴얼

<div class="rp-demo-video" markdown="0">
  <video controls autoplay muted playsinline preload="metadata" aria-label="ReciPro demo movie">
    <source src="../assets/Recipro_Demo.mp4" type="video/mp4">
  </video>
</div>

## 간단한 소개
* ReciPro는 다양한 결정학 계산과 전자현미경 시뮬레이션을 제공하는 MIT 라이선스 무료 소프트웨어입니다.
* ReciPro는 GitHub에 공개된 이래(2020년 3월) 누적 37,000회 이상 다운로드되었으며, 많은 결정학자와 전자현미경 연구자가 사용하고 있습니다.

## 목표별로 찾기

| 목표 | 여기서 시작 | 주요 다음 단계 |
|------|------------|-----------------|
| 결정을 불러오고 방위를 설정 | [메인 창](0-main-window.md) | [회전 기하학](4-rotation-geometry.md), [부록 A1. 좌표계](appendix/a1-coordinate-system/1-orientation.md) |
| 결정 구조를 3D로 살펴보기 | [구조 뷰어](5-structure-viewer.md) | [대칭 정보](2-symmetry-information.md) |
| SAED / XRD / PED / CBED 패턴 계산 | [회절 시뮬레이터](7-diffraction-simulator/index.md) | [SAED](7-diffraction-simulator/1-saed-simulation.md), [X선 회절](7-diffraction-simulator/5-x-ray-neutron-diffraction.md), [PED](7-diffraction-simulator/2-ped-simulation.md), [CBED](7-diffraction-simulator/3-cbed-simulation.md) |
| HRTEM / STEM 이미지 계산 | [HRTEM/STEM 시뮬레이터](9-hrtem-stem-simulator/index.md) | [HRTEM](9-hrtem-stem-simulator/1-hrtem-simulation.md), [STEM](9-hrtem-stem-simulator/2-stem-simulation.md) |
| EBSD 패턴 시뮬레이션 | [EBSD 시뮬레이션](12-ebsd-simulation.md) | [전자 궤적](8-electron-trajectory.md), [부록 A3. EBSD 계산](appendix/a3-bloch-wave/ebsd.md) |
| 실험 회절 스폿 지수화 | [Spot ID v1](10-spot-id.md), [Spot ID v2](11-spot-id-v2.md) | [회절 시뮬레이터](7-diffraction-simulator/index.md) |
| 동역학적 회절 방정식 이해 | [부록 A3. 블로흐파 방법](appendix/a3-bloch-wave/index.md) | [동역학적 계산](appendix/a3-bloch-wave/calculation.md), [CBED](appendix/a3-bloch-wave/cbed.md), [STEM](appendix/a3-bloch-wave/stem.md), [EBSD](appendix/a3-bloch-wave/ebsd.md) |
| 공간군 기호와 군–부분군 관계 이해 | [2. 대칭 정보](2-symmetry-information.md) | [부록 A4. 대칭과 공간군](appendix/a4-symmetry-space-groups/index.md), [공간군 기호와 대칭 다이어그램](appendix/a4-symmetry-space-groups/symbols-and-diagrams.md), [군–부분군 관계](appendix/a4-symmetry-space-groups/group-subgroup-relations.md) |

## 기능
* **그래픽 사용자 인터페이스** : 메뉴와 화면의 컨트롤로 ReciPro를 조작합니다. 결정 파일은 끌어다 놓아 불러올 수도 있습니다.
* **결정 목록** : 여러 결정을 한꺼번에 다룹니다.
* **공간군 데이터베이스** : International Tables Volume A의 230개 공간군과 530개 Hall 기호를 대칭 요소, 와이코프 위치, 소광 규칙과 함께 수록합니다. 대칭 요소와 일반 위치의 모식도를 그릴 수 있습니다(참조: [2. 대칭 정보](2-symmetry-information.md)).
* **원자 정보** : 원소 H (1) – Cf (98)에 대한 산란 인자(X선, 전자, 중성자), 특성 X선 에너지, 동위원소 비율 등.
* **유연한 결정 회전** : 정대축/결정면 지수 또는 마우스 드래그로 방위를 설정하며, 모든 시뮬레이션 창이 이를 따릅니다. 육방정계 결정과 육방축으로 나타낸 삼방정계 결정에는 밀러-브라베(4지수 *hkil*) 표기가 지원됩니다.
* **회절 시뮬레이션** : 운동학적 및 동역학적(블로흐파) 전자 회절, X선 회절(세차 및 백라우에 카메라 포함), 세차 전자 회절(PED), 수렴빔 전자 회절(CBED). 패턴을 TEM 홀더의 기울기 각도와 연결할 수도 있습니다.
* **HRTEM / STEM 시뮬레이션** : 부분 가간섭성 모델을 사용한 고분해능 TEM 이미지, 열 확산 산란을 포함한 STEM 이미지.
* **EBSD 시뮬레이션** : 전체 구면의 마스터 패턴(블로흐파)을 후방산란 전자의 몬테카를로 분포로 가중하여 검출기에 투영합니다. 실험 패턴은 라돈 탐색 또는 사전 탐색으로 지수를 부여할 수 있으며, 검출기 기하의 자동 보정도 지원합니다(참조: [12. EBSD 시뮬레이션](12-ebsd-simulation.md)).
* **전자 궤적** : 시료 내 전자 궤적의 몬테카를로 시뮬레이션(참조: [8. 전자 궤적](8-electron-trajectory.md)).
* **스폿 지수화** : 실험 이미지에서의 스폿 검출과 지수화([Spot ID v2](11-spot-id-v2.md)), 직접 입력한 스폿 간 거리와 각도로부터의 정대축 검색([Spot ID v1](10-spot-id.md)).
* **매크로** : 작업 자동화를 위한 Python 구문 매크로(참조: [20. 매크로](20-macro/index.md)).
* **밝은 / 어두운 테마**

## 시스템 요구 사항

| 항목 | 최소 | 권장 |
|------|---------|-------------|
| 운영체제 | [.NET Desktop Runtime 11.0](https://dotnet.microsoft.com/download/dotnet/11.0)가 설치된 Windows (Windows on ARM64 지원) | Windows 11 |
| GPU | OpenGL 1.3 | OpenGL 4.3을 지원하는 외장 GPU |
| 메모리 | - | 16 GB 이상 |
| CPU | - | 8코어 이상 (동역학적 계산용) |

**Windows on ARM** : 실험적인 네이티브 ARM64 포터블 패키지(`ReciPro-v.X_arm64.zip`)가 [릴리스 페이지](https://github.com/seto77/ReciPro/releases/latest)에서 제공됩니다. 일반 x64 패키지도 에뮬레이션으로 실행됩니다. 설정 방법과 제한 사항은 [문제 해결](troubleshooting.md#windows-on-arm)을 참조하세요.

**macOS (비공식)** : ReciPro는 공식적으로 Windows만 지원하지만, **win-x64** 포터블 ZIP이 Wine 래퍼를 통해 macOS(Apple Silicon)에서 실행되었다는 보고가 있습니다. 절차와 제한 사항은 [문제 해결](troubleshooting.md#mac-linux)을 참조하세요.

## 이 매뉴얼 사용법

이 GitHub Pages 매뉴얼이 현재의 매뉴얼입니다. 왼쪽 탐색 메뉴로 장별로 둘러보거나, 헤더의 검색을 사용하여 함수 이름이나 UI 라벨을 찾으세요. 기존 PDF 매뉴얼은 참고용으로 유지됩니다.

* **보관 PDF (영어):** <https://raw.githubusercontent.com/seto77/ReciPro/master/ReciPro/doc/ReciProManual(en).pdf>
* **보관 PDF (일본어):** <https://raw.githubusercontent.com/seto77/ReciPro/master/ReciPro/doc/ReciProManual(ja).pdf>

## 빠른 시작
1. [Releases](https://github.com/seto77/ReciPro/releases/latest)에서 다운로드하여 설치합니다.
2. 내장 목록(66개 결정)에서 결정을 선택합니다. CIF 파일을 가져오거나 [CSManager](https://github.com/seto77/CSManager)를 사용할 수도 있습니다.
3. 오른쪽 패널에서 기능을 호출합니다: 구조 뷰어, 스테레오넷, 회절 시뮬레이터, HRTEM/STEM 시뮬레이터 등.
4. 마우스 드래그 또는 정대축/결정면 지수 입력으로 결정을 회전합니다.

## 인용
> Y. Seto and M. Ohtsuka, "ReciPro: free and open-source multipurpose crystallographic software integrating a crystal model database and viewer, diffraction and microscopy simulators, and diffraction data analysis tools," *J. Appl. Cryst.* **55**, 397–410 (2022). <https://doi.org/10.1107/S1600576722000139>

## 라이선스
ReciPro는 [MIT 라이선스](https://github.com/seto77/ReciPro/blob/master/LICENSE.md)에 따라 배포됩니다.

동봉된 내각 이온화 테이블 ([DOI 10.5281/zenodo.22643468](https://doi.org/10.5281/zenodo.22643468)) 과 빔 상호작용 창에서 출처 Temari 로 쓰는 원자 산란 인자 테이블 ([DOI 10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415)) 은 이 라이선스의 대상이 **아닙니다**. CC BY 4.0 으로 공개된 데이터셋을 다시 패킹한 것입니다. 전체 저작자 표시와 그 밖의 동봉 구성 요소는 [THIRD-PARTY-NOTICES.md](https://github.com/seto77/ReciPro/blob/master/THIRD-PARTY-NOTICES.md) 에 있습니다.
