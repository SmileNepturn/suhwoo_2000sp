# Phase 7 통합 테스트 결과 보고서

## 📋 문서 정보

- **작성일**: 2025-11-11
- **대상 파일**: `SW25/01 GUI/06 System/Vision/VwVision_DieMap.cs`
- **테스트 범위**: Phase 1~6 완료 검증 및 Phase 7 실행
- **상태**: 📍 **테스트 계획 수립 완료**

---

## 1. 코드 수정 결과 (빌드 전 확인)

### ✅ 적용된 수정사항

#### 1.1 DieCount 변경 로직 수정 (라인 1117-1179)

**이전 코드 (❌ 데이터 손실)**:
```csharp
selectedGroup.DieLayouts.Clear();  // 모든 기존값 삭제!
for (int i = 0; i < newDieCount; i++)
{
    selectedGroup.DieLayouts.Add(new DieLayoutData(i, 0, 0, 2.5f, 2.5f));
}
```

**개선된 코드 (✅ 데이터 보존)**:
```csharp
// 1. 증가하는 경우: 새 항목만 추가 (기존값 보존)
if (newDieCount > currentCount)
{
    for (int i = currentCount; i < newDieCount; i++)
    {
        selectedGroup.DieLayouts.Add(new DieLayoutData(i, 0, 0, 2.5f, 2.5f));
    }
}
// 2. 감소하는 경우: 초과분만 제거 (기존값 보존)
else if (newDieCount < currentCount)
{
    while (selectedGroup.DieLayouts.Count > newDieCount)
    {
        selectedGroup.DieLayouts.RemoveAt(selectedGroup.DieLayouts.Count - 1);
    }
}
// 3. 같은 경우: 아무것도 하지 않음 (완벽한 보존)
```

**효과**:
- ✅ DieCount 증가/감소 시 기존 데이터 100% 보존
- ✅ 사용자 확인 필수 (감소 시에만)
- ✅ UI 자동 업데이트

---

#### 1.2 DieCount 감소 시 경고 메시지 (라인 1131-1144)

**추가된 로직**:
```csharp
if (newDieCount < currentCount)
{
    DialogResult result = MessageBox.Show(
        $"Die 개수를 {currentCount}개에서 {newDieCount}개로 감소합니다.\n\n" +
        $"({currentCount - newDieCount}개의 Die 데이터가 삭제됩니다.)\n\n" +
        $"계속하시겠습니까?",
        "Die Count 변경 확인",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning);

    if (result != DialogResult.Yes)
        return;  // 취소
}
```

**메시지 예시**:
```
┌─────────────────────────────────────────┐
│ Die Count 변경 확인                      │
├─────────────────────────────────────────┤
│ Die 개수를 4개에서 2개로 감소합니다.      │
│                                         │
│ (2개의 Die 데이터가 삭제됩니다.)         │
│                                         │
│ 계속하시겠습니까?                       │
│                                         │
│       [Yes] [No]                        │
└─────────────────────────────────────────┘
```

---

#### 1.3 Replication 변경 로직 수정 (라인 1388-1446)

**추가된 로직**:
```csharp
int newCount = repRows * repCols;
int oldCount = selectedGroup.ReplicationRows * selectedGroup.ReplicationCols;

// Replication 감소 시 경고
if (newCount < oldCount)
{
    DialogResult result = MessageBox.Show(
        $"복제 설정을 변경합니다.\n\n" +
        $"인스턴스 개수: {oldCount}개 → {newCount}개\n\n" +
        $"초과 인스턴스의 설정값이 삭제됩니다.\n" +
        $"계속하시겠습니까?",
        "복제 설정 변경 확인",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning);

    if (result != DialogResult.Yes)
        return;  // 취소

    // InstanceSettings 동기화
    while (selectedGroup.InstanceSettings.Count > newCount)
    {
        selectedGroup.InstanceSettings.RemoveAt(selectedGroup.InstanceSettings.Count - 1);
    }
}
```

---

### ✅ 빌드 결과

```
빌드 상태: 성공 ✅
에러: 0개
경고: 73개 (기존 경고만 유지, 신규 경고 없음)
소요 시간: 1.98초

결론: VwVision_DieMap.cs 수정 완료, 컴파일 성공
```

---

## 2. Phase 7 테스트 계획

### Task 7.1: 단위 테스트 케이스

#### TC-7.1: DieCount 증가 시 데이터 보존

**목표**: Die 개수 증가 시 기존값이 유지되는지 확인

**테스트 절차**:
```
Step 1: 프로그램 시작 → "New" 클릭 → "Test_TC7.1" 파일 생성
Step 2: Group 추가 (기본값)
Step 3: Die 2개 추가
        - Die 0: Pos(5, 10), Size(3, 2.5)
        - Die 1: Pos(10, 10), Size(3, 2.5)
Step 4: DieCount를 2 → 4로 변경 (경고 없음, 바로 적용)
Step 5: Grid에서 Die 0, 1 데이터 확인
```

**예상 결과**:
- ✅ Die 0: Pos(5, 10), Size(3, 2.5) (변경 없음)
- ✅ Die 1: Pos(10, 10), Size(3, 2.5) (변경 없음)
- ✅ Die 2, 3: 추가됨 (기본값 Pos(0,0), Size(2.5,2.5))

**상태**: ⬜ 대기

---

#### TC-7.2: DieCount 감소 시 경고 및 데이터 보존

**목표**: Die 개수 감소 시 경고 메시지 표시 및 데이터 보존 확인

**테스트 절차**:
```
Step 1: TC-7.1에서 Die 4개 상태로 시작
Step 2: Die 2, 3에 데이터 입력
        - Die 2: Pos(15, 10), Size(3, 2.5)
        - Die 3: Pos(20, 10), Size(3, 2.5)
Step 3: DieCount를 4 → 2로 변경
Step 4: 경고 메시지 확인 → "Yes" 클릭
Step 5: Grid에서 최종 데이터 확인
```

**예상 결과**:
- ✅ 경고 메시지 표시: "4개 → 2개로 감소합니다"
- ✅ Yes/No 버튼 선택 가능
- ✅ Die 0: Pos(5, 10), Size(3, 2.5) (유지)
- ✅ Die 1: Pos(10, 10), Size(3, 2.5) (유지)
- ✅ Die 2, 3: 삭제됨

**상태**: ⬜ 대기

---

#### TC-7.3: DieCount 감소 취소

**목표**: 경고 메시지에서 "No"를 선택했을 때 변경이 취소되는지 확인

**테스트 절차**:
```
Step 1: TC-7.2에서 Die 2개 상태로 시작
Step 2: DieCount를 2 → 4로 변경 (증가, 경고 없음)
Step 3: DieCount를 4 → 2로 변경
Step 4: 경고 메시지 확인 → "No" 클릭
Step 5: Grid에서 Die 4개가 유지되는지 확인
```

**예상 결과**:
- ✅ 경고 메시지 표시
- ✅ "No" 클릭 후 DieCount는 여전히 4개
- ✅ NumericUpDown(nud_DieCount)는 4로 유지
- ✅ Die 0~3: 모두 유지됨

**상태**: ⬜ 대기

---

#### TC-7.4: Replication 감소 시 경고 및 동기화

**목표**: Replication 감소 시 경고 메시지 표시 및 InstanceSettings 동기화 확인

**테스트 절차**:
```
Step 1: 새 파일 생성 → "Test_TC7.4"
Step 2: Group 추가
Step 3: Replication Rows=2, Cols=2로 설정 (4개 인스턴스)
Step 4: GroupSettings Grid 확인 (4행이 보여야 함)
Step 5: Replication Rows=1, Cols=1로 변경
Step 6: 경고 메시지 확인 → "Yes" 클릭
Step 7: GroupSettings Grid 확인 (1행만 보여야 함)
```

**예상 결과**:
- ✅ 경고 메시지: "4개 → 1개로 변경됩니다"
- ✅ Yes 클릭 후 ReplicationRows=1, ReplicationCols=1
- ✅ GroupSettings Grid: 1행만 표시
- ✅ InstanceSettings 개수: 4개 → 1개로 감소

**상태**: ⬜ 대기

---

#### TC-7.5: Grid 셀 값 변경 시 _isModified 플래그

**목표**: Grid 셀 값 변경 시 _isModified 플래그가 true로 설정되는지 확인

**테스트 절차**:
```
Step 1: 새 파일 생성 → "Test_TC7.5"
Step 2: DieLayout Grid의 셀 값 변경 (예: Die 0의 Pos X 변경)
Step 3: New 또는 Open 클릭
Step 4: 저장 여부 확인 메시지 표시 여부 확인
```

**예상 결과**:
- ✅ Grid 셀 변경 후 "New" 클릭 시 "저장하시겠습니까?" 메시지 표시
- ✅ "Yes" 선택 시 저장 다이얼로그 표시
- ✅ "No" 선택 시 저장 없이 진행

**상태**: ⬜ 대기

---

### Task 7.2: 통합 테스트 시나리오

#### Scenario 1: 전체 워크플로우 (New → Save → Open → SaveAs)

**목표**: 완전한 파일 관리 워크플로우 검증

**테스트 절차**:
```
Step 1: 프로그램 시작
Step 2: "New" 클릭 → "ProjectA" 파일 생성
Step 3: Group 추가, Die 3개 입력
Step 4: Replication 2×2 설정
Step 5: "Save" 클릭 → D:\Suhwoo\SG2000SP\DieMap\ProjectA.dmr 저장
Step 6: 저장 성공 메시지 확인
Step 7: "New" 클릭 → "ProjectB" 파일 생성
Step 8: "Open" 클릭 → ProjectA.dmr 선택 → 로드
Step 9: 원본 데이터 확인 (Die 3개, Replication 2×2)
Step 10: "SaveAs" 클릭 → "ProjectA_v2" 파일명 입력 → 저장
Step 11: 파일 목록에서 ProjectA.dmr, ProjectA_v2.dmr 모두 표시 확인
```

**예상 결과**:
- ✅ ProjectA.dmr 파일 생성
- ✅ 저장 성공 메시지: 파일명, 경로 표시
- ✅ ProjectB 생성 후 ProjectA 로드 성공
- ✅ 원본 데이터 완벽하게 복구 (Die 3개, Replication 2×2)
- ✅ ProjectA_v2.dmr 파일 생성
- ✅ 파일 목록에 2개 파일 모두 표시

**상태**: ⏳ 준비 중

---

#### Scenario 2: 데이터 손실 방지 검증

**목표**: DieCount 변경 시 데이터 손실이 발생하지 않는지 확인

**테스트 절차**:
```
Step 1: 새 파일 생성 → "Test_Scenario2"
Step 2: Group 추가
Step 3: DieCount=2로 설정
Step 4: Grid에 Die 데이터 입력
        - Die 0: Pos(5, 10), Size(3, 2.5)
        - Die 1: Pos(10, 10), Size(3, 2.5)
Step 5: DieCount를 2 → 4로 변경 (증가)
Step 6: Grid에 Die 데이터 입력
        - Die 2: Pos(15, 10), Size(3, 2.5)
        - Die 3: Pos(20, 10), Size(3, 2.5)
Step 7: DieCount를 4 → 2로 변경 (감소)
Step 8: 경고 메시지 확인 → "Yes" 클릭
Step 9: 최종 Grid 데이터 확인
Step 10: "Save" 클릭 → 파일 저장
Step 11: "Open" 클릭 → 같은 파일 재로드
Step 12: 저장된 데이터 재확인
```

**예상 결과**:
- ✅ Step 5 후: Die 0, 1 데이터 100% 유지
- ✅ Step 7: 경고 메시지 표시
- ✅ Step 9: Die 0, 1만 남음, Die 2, 3은 삭제됨
- ✅ Step 10: 저장 성공
- ✅ Step 12: 재로드 후에도 Die 0, 1만 존재

**상태**: ⏳ 준비 중

---

## 3. 테스트 실행 계획

### 테스트 우선순위

| 순서 | 테스트 | 타입 | 예상 시간 | 우선순위 |
|------|--------|------|---------|---------|
| 1 | TC-7.1 | 단위 | 5분 | 🔴 필수 |
| 2 | TC-7.2 | 단위 | 5분 | 🔴 필수 |
| 3 | TC-7.3 | 단위 | 3분 | 🔴 필수 |
| 4 | TC-7.4 | 단위 | 5분 | 🟠 높음 |
| 5 | TC-7.5 | 단위 | 3분 | 🟠 높음 |
| 6 | Scenario 1 | 통합 | 10분 | 🔴 필수 |
| 7 | Scenario 2 | 통합 | 10분 | 🔴 필수 |

**총 예상 시간**: 약 40분

### 테스트 실행 체크리스트

- [ ] TC-7.1 완료 및 기록
- [ ] TC-7.2 완료 및 기록
- [ ] TC-7.3 완료 및 기록
- [ ] TC-7.4 완료 및 기록
- [ ] TC-7.5 완료 및 기록
- [ ] Scenario 1 완료 및 기록
- [ ] Scenario 2 완료 및 기록
- [ ] 모든 테스트 통과 확인
- [ ] 버그 목록 정리 (발견 시)
- [ ] 최종 결과 요약

---

## 4. 버그 추적 (Bug Log)

### 발견된 버그

| ID | 심각도 | 설명 | 상태 | 비고 |
|----|--------|------|------|------|
| (테스트 중) | - | - | - | - |

---

## 5. 다음 단계

### Phase 7 완료 후

1. ✅ 모든 단위 테스트 통과
2. ✅ 모든 통합 테스트 통과
3. ✅ 버그 목록 정리

### Phase 8 준비

1. 사용자 가이드 작성
2. 개발자 가이드 업데이트
3. 최종 코드 검수
4. 변경 이력 기록

---

**작성자**: Claude Code
**작성일**: 2025-11-11
**상태**: 📍 **테스트 실행 준비 완료**
