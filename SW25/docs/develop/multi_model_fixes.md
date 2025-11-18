# 다중 모델 시스템 버그 수정 및 색상 팔레트 개선

**작업 기간**: 2025-11-18
**브랜치**: wssong/DieVision
**커밋**: 6 commits

---

## 📋 목차

1. [개요](#개요)
2. [작업 내용](#작업-내용)
   - [1. 모델 색상 팔레트 추가](#1-모델-색상-팔레트-추가)
   - [2. 다중 모델 버그 수정](#2-다중-모델-버그-수정)
3. [상세 변경 사항](#상세-변경-사항)
4. [문제 분석](#문제-분석)
5. [코드 위치](#코드-위치)
6. [커밋 히스토리](#커밋-히스토리)

---

## 개요

### 목표

1. ✅ **모델별 고정 색상 지정** - 최대 8개 모델을 위한 파스텔톤 색상 팔레트
2. ✅ **다중 모델 데이터 일관성 보장** - 로드, 편집, 저장 시 모든 모델 동기화
3. ✅ **파일 저장 신뢰성 향상** - Model 2+ 데이터 손실 방지

### 최종 상태

- ✅ 8개 색상 팔레트 적용 (파스텔톤)
- ✅ 로드 후 모든 모델의 절대 좌표 계산
- ✅ 저장 전 모든 모델의 데이터 동기화
- ✅ Model Count 변경 후 즉시 계산
- ✅ 빈 Groups 배열 자동 생성

---

## 작업 내용

### 1. 모델 색상 팔레트 추가

#### 1.1 색상 팔레트 정의 (VwVision_DieMap.cs:25-37)

**초기 버전 (강한 색상)**:
```csharp
Color.FromArgb(255, 100, 100),    // 빨강
Color.FromArgb(100, 200, 255),    // 파랑
// ... (강한 톤)
```

**최종 버전 (파스텔톤)**:
```csharp
Color.FromArgb(255, 179, 179),    // 연한 빨강
Color.FromArgb(179, 218, 255),    // 연한 파랑
Color.FromArgb(179, 255, 179),    // 연한 초록
Color.FromArgb(255, 255, 179),    // 연한 노랑
Color.FromArgb(255, 204, 179),    // 연한 주황
Color.FromArgb(220, 179, 255),    // 연한 보라
Color.FromArgb(179, 255, 230),    // 연한 청록
Color.FromArgb(255, 220, 220)     // 연한 핑크
```

#### 1.2 DieModel에 ModelColor 속성 추가 (VwVision_DieMap.cs:164-173)

```csharp
public Color ModelColor
{
    get
    {
        int colorIndex = ModelIndex % MODEL_COLORS.Length;
        return MODEL_COLORS[colorIndex];
    }
}
```

**특징:**
- ModelIndex에 따라 자동으로 색상 할당
- 8개 모델을 넘어가면 modulo 연산으로 순환
- 같은 모델은 항상 같은 색상 (랜덤 X)

#### 1.3 Panel_DieMap_Paint 수정 (VwVision_DieMap.cs:744-775)

**변경 전:**
```csharp
Color groupColor = group.Color;  // ← 그룹의 색상 사용
// Brush 캐시에 저장
```

**변경 후:**
```csharp
Color modelColor = model.ModelColor;  // ← 모델의 색상 사용
// Model 레벨에서 Brush 캐시 (더 효율적)
```

---

### 2. 다중 모델 버그 수정

#### 2.1 버그 #1: 파일 로드 후 모든 모델 미계산

**문제 위치**: `LoadDieMapFile()` (Line 2872-2884)

**문제:**
- 파일 로드 후 `ValidateAndSyncDieBoundingBoxes()`만 호출
- 실제로 절대 좌표를 **계산하는** `ComputeAndStoreDieBoundingBoxes()` 미호출
- Model 2+ Groups가 비어있으면 데이터 손실

**영향:**
```
파일 로드 → Model 2 데이터 로드됨 → ❌ 좌표 미계산 → ❌ 렌더링 안 됨
```

**해결책** (Line 2895-2899):
```csharp
// 모든 모델의 절대 좌표 캐시 재계산
foreach (var model in _dieModels)
{
    ComputeAndStoreDieBoundingBoxes(model);
}
```

#### 2.2 버그 #2: 저장 전 비선택 모델 미계산

**문제 위치**: `SaveCurrentMap()` (Line 3031-3048)

**문제:**
- `if (_selectedModelIndex >= 0 && _selectedModelIndex < _dieModels.Count)` 조건
- **선택된 모델만** Groups를 _dieGroups와 동기화
- Model 2+ 는 동기화되지 않고 이전 상태로 저장됨

**흐름:**
```
Model 0 선택 → Model 0만 Groups 동기화 → Model 2는? → ❌ 이전 상태로 저장
```

**해결책** (Line 3050-3054):
```csharp
// 모든 모델의 절대 좌표 캐시 재계산 (저장 전)
foreach (var model in _dieModels)
{
    ComputeAndStoreDieBoundingBoxes(model);
}
```

#### 2.3 버그 #3: Groups 비어있을 때 미생성

**문제 위치**: `LoadDieMapFile()` (Line 2872-2889)

**문제:**
- JSON에 `"Groups": []` (비어있는 배열)로 저장된 모델이 있을 경우
- 로드 후에도 Groups가 빈 상태로 유지
- DieBoundingBoxes를 계산할 Group이 없음

**해결책** (Line 2880-2887):
```csharp
// 만약 Groups가 비어있으면 기본 Group 1개 생성
if (model.Groups == null || model.Groups.Count == 0)
{
    model.Groups = new List<DieGroup>();
    DieGroup defaultGroup = new DieGroup(0, "Group1");
    model.Groups.Add(defaultGroup);
}
```

#### 2.4 버그 #4: Model Count 변경 후 미계산

**문제 위치**: `Btn_UpdateModelCount_Click()` (Line 2490-2550)

**문제 시나리오:**
```
1. 1개 모델 파일 로드 (Model 0 선택)
2. Model Count 1 → 2로 변경 (Model 2 생성)
3. Model 0의 Die size만 변경
4. Save As → ❌ Model 2 저장 안 됨
```

**원인:**
- Model 2 생성 직후 절대 좌표 미계산
- Model 0만 선택되어 있어서 Model 0의 Groups만 _dieGroups와 동기화
- Model 2는 아예 동기화 대상이 아님

**해결책** (Line 2546-2551):
```csharp
// 새로 추가된 모든 모델의 절대 좌표 계산
foreach (var model in _dieModels)
{
    ComputeAndStoreDieBoundingBoxes(model);
}
```

---

## 상세 변경 사항

### 커밋 1: 모델 색상 팔레트 추가

**파일**: `SW25/01 GUI/06 System/Vision/VwVision_DieMap.cs`

**변경:**
- 8개 색상 팔레트 추가 (강한 색상)
- DieModel에 ModelColor 속성 추가
- Panel_DieMap_Paint에서 group.Color → model.ModelColor 변경

**라인:**
- 25-37: 색상 팔레트 정의
- 164-173: ModelColor 속성
- 744-750: Paint 함수 수정

### 커밋 2: 색상을 파스텔톤으로 변경

**파일**: `SW25/01 GUI/06 System/Vision/VwVision_DieMap.cs`

**변경:**
- 모든 색상을 RGB 값 조정
- 강한 톤 (예: RGB(255, 100, 100)) → 연한 톤 (예: RGB(255, 179, 179))

### 커밋 3: 파일 로드 시 모든 모델 계산

**파일**: `SW25/01 GUI/06 System/Vision/VwVision_DieMap.cs`

**라인**: 2895-2899

**변경:** LoadDieMapFile에 모든 모델의 DieBoundingBoxes 계산 로직 추가

### 커밋 4: 저장 전 모든 모델 계산

**파일**: `SW25/01 GUI/06 System/Vision/VwVision_DieMap.cs`

**라인**: 3050-3054

**변경:** SaveCurrentMap에 모든 모델의 DieBoundingBoxes 계산 로직 추가

### 커밋 5: 빈 Groups 배열 자동 생성

**파일**: `SW25/01 GUI/06 System/Vision/VwVision_DieMap.cs`

**라인**: 2880-2887

**변경:** LoadDieMapFile에 Groups 자동 생성 로직 추가

### 커밋 6: Model Count 변경 후 모든 모델 계산

**파일**: `SW25/01 GUI/06 System/Vision/VwVision_DieMap.cs`

**라인**: 2546-2551

**변경:** Btn_UpdateModelCount_Click에 모든 모델의 DieBoundingBoxes 계산 로직 추가

---

## 문제 분석

### 근본 원인: UI vs 데이터 모델의 불일치

**UI 구조:**
- `_dieGroups`: 현재 선택된 모델의 Groups (편집용)
- `_selectedModelIndex`: 선택된 모델 인덱스
- **한 번에 하나의 모델만 표시**

**데이터 구조:**
- `_dieModels`: 모든 모델의 리스트
- `_currentRecipe.Models`: JSON 저장용 모든 모델
- **모든 모델을 저장해야 함**

**불일치 발생 지점:**
1. 로드: 모든 모델 로드 → 선택된 모델만 UI에 표시 → 나머지 모델 좌표 미계산
2. 편집: 선택된 모델의 Groups만 _dieGroups에 동기화
3. 저장: 모든 모델 저장 → 선택되지 않은 모델은 이전 상태 유지

### 해결 원칙

**핵심 아이디어:**
> **모든 모델의 절대 좌표(DieBoundingBoxes)는 항상 유지되어야 한다**

**3가지 시점에서 재계산:**

1. **로드 후** (LoadDieMapFile)
   ```
   파일 로드 → 모든 모델 로드 → 모든 모델 계산
   ```

2. **저장 전** (SaveCurrentMap)
   ```
   편집 완료 → 모든 모델 재계산 → JSON 저장
   ```

3. **Model Count 변경 후** (Btn_UpdateModelCount_Click)
   ```
   Model 추가/제거 → 모든 모델 계산
   ```

---

## 코드 위치

### VwVision_DieMap.cs

#### 모델 색상 팔레트

| 항목 | 라인 | 설명 |
|------|------|------|
| MODEL_COLORS 정의 | 27-37 | 8개 파스텔톤 색상 배열 |
| ModelColor 속성 | 165-173 | ModelIndex에 따른 자동 색상 할당 |

#### 다중 모델 버그 수정

| 함수 | 라인 | 변경 사항 |
|------|------|---------|
| LoadDieMapFile | 2880-2887 | Groups 자동 생성 |
| LoadDieMapFile | 2921-2962 | RowSettings/ColSettings 정규화 |
| LoadDieMapFile | 2895-2899 | 모든 모델 계산 |
| SaveCurrentMap | 3118-3155 | RowSettings/ColSettings 정규화 |
| SaveCurrentMap | 3050-3054 | 모든 모델 계산 |
| Btn_UpdateModelCount_Click | 2546-2551 | 모든 모델 계산 |
| Panel_DieMap_Paint | 744-750 | 모델 색상 사용 |

#### ComputeAndStoreDieBoundingBoxes 호출 위치

| 함수 | 라인 | 용도 |
|------|------|------|
| LoadDieMapFile | 2896-2899 | 로드 후 모든 모델 계산 |
| SaveCurrentMap | 3051-3054 | 저장 전 모든 모델 계산 |
| SaveCurrentMap | 3061 | 각 모델 저장 직전 계산 (기존) |
| Btn_UpdateModelCount_Click | 2548-2551 | Model Count 변경 후 계산 |
| Btn_UpdateDieCount_Click | 1914 | Die Count 변경 후 계산 (기존) |
| Dgv_DieLayout_CellValueChanged | 2070 | Die 레이아웃 편집 후 계산 (기존) |
| Dgv_GroupSettings_CellValueChanged | 2154 | Row/Col 설정 변경 후 계산 (기존) |
| Btn_ApplyReplication_Click | 2233 | Replication 설정 후 계산 (기존) |
| Btn_UpdateGroupCount_Click | 2598 | Group Count 변경 후 계산 (기존) |

---

## 색상 팔레트

### 8개 모델 색상 매핑

| 모델 인덱스 | 색상명 | RGB 값 | 16진수 |
|-----------|--------|--------|--------|
| 0 | 연한 빨강 | (255, 179, 179) | #FFB3B3 |
| 1 | 연한 파랑 | (179, 218, 255) | #B3DAFF |
| 2 | 연한 초록 | (179, 255, 179) | #B3FFB3 |
| 3 | 연한 노랑 | (255, 255, 179) | #FFFFB3 |
| 4 | 연한 주황 | (255, 204, 179) | #FFCCB3 |
| 5 | 연한 보라 | (220, 179, 255) | #DCB3FF |
| 6 | 연한 청록 | (179, 255, 230) | #B3FFE6 |
| 7 | 연한 핑크 | (255, 220, 220) | #FFDCDC |
| 8+ | 순환 | (index % 8) | - |

---

## 버그 #5: RowSettings/ColSettings 정규화 오류

**문제 위치**: `LoadDieMapFile()`, `SaveCurrentMap()` (Line 2921-2962, 3118-3155)

**문제:**
- 파일 로드 후 Model 1+의 Row/Col distance 값이 정상이 아님
- 모든 Groups의 DieBoundingBoxes가 동일한 값으로 계산됨
- 저장 후 다시 로드하면 RowSettings/ColSettings가 미동기화

**흐름:**
```
파일 로드 → Row/Col 설정 로드 → Replication 변경 → 저장
    ↓
미동기화: RowSettings.Count ≠ ReplicationRows
         ColSettings.Count ≠ ReplicationCols
    ↓
DieBoundingBoxes: 모두 같은 값 (offset 미적용)
```

**원인:**
- Replication (RepRows, RepCols)을 변경해도 RowSettings/ColSettings는 자동 조정 안 됨
- SaveCurrentMap에서 Groups/DieLayouts는 정규화하지만 RowSettings/ColSettings는 미처리

**해결책** (Line 2921-2962, 3118-3155):

**LoadDieMapFile에서:**
```csharp
// RowSettings/ColSettings 정규화
if (model.RowSettings.Count < model.ReplicationRows)
{
    for (int i = model.RowSettings.Count; i < model.ReplicationRows; i++)
    {
        model.RowSettings.Add(new RowInstanceSettings(i, i == 0 ? 0f : 10f));
    }
}
else if (model.RowSettings.Count > model.ReplicationRows)
{
    model.RowSettings.RemoveRange(model.ReplicationRows, ...);
}
// ColSettings도 동일하게 처리
```

**SaveCurrentMap에서 (Step 2에):**
- 동일한 로직으로 RowSettings/ColSettings 정규화
- Groups/DieLayouts 정규화와 동시에 수행

---

## 커밋 히스토리

```
cf158fd fix: Normalize RowSettings and ColSettings during load and save
cba4fc5 fix: Compute DieBoundingBoxes immediately after model count change
02da7e8 fix: Ensure all models recalculate DieBoundingBoxes before save
c76e26e fix: Create default Group for models with empty Groups on file load
7965e8c fix: Compute DieBoundingBoxes for all models when loading file
fde4194 fix: Update model color palette to soft pastel tones
6be88f7 feat: Add predefined model color palette for Die visualization
```

---

## 테스트 시나리오

### 시나리오 1: 새 파일에서 다중 모델 생성

```
1. 새 파일 생성
2. Model Count: 1 → 3 (Model 0, 1, 2 생성)
3. 각 모델의 Die size 변경
4. 저장 → 모든 모델이 저장됨 ✅
5. 파일 다시 로드 → 모든 모델이 렌더링됨 ✅
```

### 시나리오 2: 기존 파일에서 모델 추가

```
1. 1개 모델 파일 로드
2. Model Count: 1 → 2
3. Model 1의 Die size 변경 (Model 0 선택된 상태)
4. Save As → Model 1이 저장됨 ✅
```

### 시나리오 3: 파일 편집 후 저장

```
1. 2개 모델 파일 로드
2. Model 0 선택
3. Model 0의 설정 변경
4. 저장 → 모든 모델이 유지됨 ✅
```

### 시나리오 4: 색상 확인

```
1. 3개 모델 파일 로드
2. Die Map Paint 창 확인
3. Model 0: 빨강 / Model 1: 파랑 / Model 2: 초록 ✅
```

---

## 주의 사항

### 절대 좌표 계산의 비용

`ComputeAndStoreDieBoundingBoxes()`는:
- 모든 Group 순회
- DieMapCalculator.CalculateGroupDieBoundingBoxes() 호출
- 각 Die의 절대 좌표 계산

**성능 영향:**
- 모델이 많고 Die/Replication이 많으면 계산 비용 증가
- 하지만 필수적 (렌더링을 위해서)
- 캐싱되므로 반복 호출 시에는 괜찮음

### _dieGroups와 model.Groups의 동기화

**중요:** 항상 다음 순서를 지킬 것

```
1. _dieGroups 수정
2. SaveCurrentMap() 호출
   ↓
3. _dieGroups → currentModel.Groups 복사
4. 모든 모델의 절대 좌표 계산
5. JSON 저장
```

만약 SaveCurrentMap()을 부르지 않고 직접 저장하면:
- _dieGroups의 변경사항이 model.Groups에 반영 안 됨
- 데이터 손실 가능

---

## 향후 개선 사항

1. **성능 최적화**
   - 변경된 모델만 재계산 (현재는 모든 모델 계산)
   - Caching 메커니즘 강화

2. **UI 개선**
   - Model 선택 드롭다운 추가
   - 동시에 여러 모델 선택/편집

3. **데이터 유효성 검증**
   - 로드 후 Groups 개수 검증
   - DieBoundingBoxes 개수 검증

4. **색상 커스터마이제이션**
   - 사용자가 색상 선택 가능
   - 색상 저장 (사용자 설정 보존)

---

**작성일**: 2025-11-18
**작성자**: Claude Code
**상태**: 완료 ✅
