# DieMap Grid, 저장/로드 기능 개선 계획서

## 📋 문서 정보

- **작성일**: 2025-11-11
- **대상 파일**: `SW25/01 GUI/06 System/Vision/VwVision_DieMap.cs`
- **목표**: Grid 데이터 보존 및 다중 파일 저장/로드 시스템 구현
- **상태**: 📍 작업 준비 중

---

## 1. 프로젝트 개요

### 1.1 현재 문제점

| 문제 | 심각도 | 영향 |
|------|--------|------|
| Grid 입력값 변경 시 Save 필수 안내 부족 | 낮음 | UX 혼란 |
| Die Count 변경 시 기존값 초기화 | 높음 | **데이터 손실** |
| 저장 폴더 고정 (SaveFileDialog 매번 표시) | 중간 | UX 번거로움 |
| 단일 파일만 지원 (New, SaveAs 없음) | 중간 | 다중 프로젝트 관리 불가 |
| 파일 목록 UI 없음 | 중간 | 파일 검색 어려움 |

### 1.2 솔루션 개요

**목표**: 완벽한 다중 파일 관리 시스템 구축

```
Grid 입력 → 자동 메모리 저장 → 명시적 파일 저장
    ↓                              ↓
데이터 보존                    D:\Suhwoo\SG2000SP\DieMap\
(Count 변경 시)                 ├── DieMap_v1.dmr
                                 ├── DieMap_v2.dmr
                                 ├── Prototype_A.dmr
                                 └── ...
                                    ↓
                            파일 목록 UI → 선택 로드
```

---

## 2. Phase별 상세 작업 계획

### 📍 Phase 1: 데이터 보존 기능 (DieCount/Row/Col 변경)

**소요시간**: 약 1.5시간
**우선순위**: 🔴 **필수 (1순위)**

#### Task 1.1: DieCount 변경 로직 수정

**파일**: `VwVision_DieMap.cs` - `Btn_UpdateDieCount_Click()` 메서드

**현재 문제 코드** (라인 1164):
```csharp
selectedGroup.DieLayouts.Clear();  // ❌ 모든 기존값 삭제!
```

**개선 방안**:
```csharp
int newDieCount = (int)nud_DieCount.Value;
int currentCount = selectedGroup.DieLayouts.Count;

// 1. 증가하는 경우: 새 항목만 추가
if (newDieCount > currentCount)
{
    for (int i = currentCount; i < newDieCount; i++)
    {
        selectedGroup.DieLayouts.Add(
            new DieLayoutData(i, 0, 0, 2.5f, 2.5f));
    }
}
// 2. 감소하는 경우: 초과분만 제거
else if (newDieCount < currentCount)
{
    // 경고 메시지 표시 (별도 Task에서 추가)
    while (selectedGroup.DieLayouts.Count > newDieCount)
    {
        selectedGroup.DieLayouts.RemoveAt(
            selectedGroup.DieLayouts.Count - 1);
    }
}
// 3. 같은 경우: 아무것도 하지 않음
```

**예상 결과**:
```
[변경 전]
- Die 0: Pos(5, 10), Size(3.0, 2.5)
- Die 1: Pos(10, 10), Size(3.0, 2.5)

[DieCount: 1→3으로 변경 후]
- Die 0: Pos(5, 10), Size(3.0, 2.5)  ✅ 유지됨
- Die 1: Pos(10, 10), Size(3.0, 2.5) ✅ 유지됨
- Die 2: Pos(0, 0), Size(2.5, 2.5)    ✨ 새로 추가됨
```

**체크리스트**:
- [ ] 코드 수정 (Clear() → 증감 로직)
- [ ] 빌드 및 컴파일 확인
- [ ] UI 테스트 (DieCount 1→3→2 변경 시 데이터 보존 확인)

---

#### Task 1.2: Replication Row/Col 변경 시 데이터 보존

**파일**: `VwVision_DieMap.cs` - `UpdateGroupSettingsGrid()` 메서드

**현재 문제 코드** (라인 1485-1497):
```csharp
while (group.InstanceSettings.Count > expectedInstanceCount)
{
    group.InstanceSettings.RemoveAt(
        group.InstanceSettings.Count - 1);  // ❌ 기존 설정값 손실
}
```

**개선 방안**: 감소 전에 경고 메시지 표시 (Task 2에서 구현)

**체크리스트**:
- [ ] 코드 분석 및 문제점 확인
- [ ] 경고 메시지 추가 (별도 Task)
- [ ] 필요 시 데이터 백업 기능 추가 검토

---

#### Task 1.3: 전체 빌드 및 통합 테스트

**테스트 케이스**:

```
TC-1.1: DieCount 증가 시 기존값 보존
├─ Initial: Die 0(Pos: 5,10, Size: 3,2.5), Die 1(Pos: 10,10, Size: 3,2.5)
├─ Action: DieCount 2→4 변경
└─ Expected: Die 0,1 데이터 유지, Die 2,3 추가됨

TC-1.2: DieCount 감소 시 기존값 보존
├─ Initial: Die 0~3 입력됨
├─ Action: DieCount 4→2 변경
└─ Expected: Die 0,1 유지, Die 2,3 제거됨

TC-1.3: DieCount 동일 시 변경 없음
├─ Initial: Die 0,1 입력됨
├─ Action: DieCount 2→2 변경
└─ Expected: 모든 데이터 유지

TC-1.4: ReplicationRows 변경 시 경고
├─ Initial: Rep Rows=2, Cols=2 (4개 인스턴스)
├─ Action: Rep Rows=1 변경
└─ Expected: 경고 메시지 표시, 2개 인스턴스 유지
```

**체크리스트**:
- [ ] 컴파일 성공
- [ ] 모든 TC 통과
- [ ] 메모리 누수 없음 확인
- [ ] 렌더링 정상 작동

---

### 📍 Phase 2: 사용자 피드백 및 경고 메시지

**소요시간**: 약 1시간
**우선순위**: 🟠 **높음 (2순위)**

#### Task 2.1: DieCount 변경 전 경고 메시지

**파일**: `VwVision_DieMap.cs` - `Btn_UpdateDieCount_Click()`

**경고 메시지 시나리오**:

```csharp
int newDieCount = (int)nud_DieCount.Value;
int currentCount = selectedGroup.DieLayouts.Count;

// Case 1: 증가하는 경우 → 경고 없음
if (newDieCount > currentCount)
{
    // 진행
}
// Case 2: 감소하는 경우 → 경고
else if (newDieCount < currentCount)
{
    DialogResult result = MessageBox.Show(
        $"Die 개수를 {currentCount}개에서 {newDieCount}개로 감소합니다.\n" +
        $"({currentCount - newDieCount}개의 Die 데이터가 삭제됩니다.)\n\n" +
        "계속하시겠습니까?",
        "DieCount 변경 확인",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning);

    if (result != DialogResult.Yes)
        return;  // 취소
}
```

**체크리스트**:
- [ ] MessageBox 추가 (감소 시)
- [ ] 테스트 (확인/취소 동작)
- [ ] 로깈 기록 (선택사항)

---

#### Task 2.2: Save 성공 메시지

**파일**: `VwVision_DieMap.cs` - `Btn_SaveMap_Click()`

**기능**:
```csharp
// Save 완료 후
MessageBox.Show(
    $"저장 완료!\n\n" +
    $"파일: {Path.GetFileName(saveDialog.FileName)}\n" +
    $"경로: {Path.GetDirectoryName(saveDialog.FileName)}",
    "저장 성공",
    MessageBoxButtons.OK,
    MessageBoxIcon.Information);
```

**체크리스트**:
- [ ] 메시지 추가
- [ ] 파일명 표시 확인
- [ ] 경로 표시 확인

---

#### Task 2.3: ReplicationRows/Cols 변경 경고

**파일**: `VwVision_DieMap.cs` - `Btn_UpdateGroupCount_Click()`

**기능**:
```csharp
int newRows = (int)nud_RepRows.Value;
int newCols = (int)nud_RepCols.Value;
int newCount = newRows * newCols;
int oldCount = group.ReplicationRows * group.ReplicationCols;

if (newCount < oldCount)
{
    DialogResult result = MessageBox.Show(
        $"복제 설정을 변경합니다.\n" +
        $"인스턴스 개수: {oldCount}개 → {newCount}개\n\n" +
        "초과 인스턴스의 설정값이 삭제됩니다.\n" +
        "계속하시겠습니까?",
        "복제 설정 변경 확인",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning);

    if (result != DialogResult.Yes)
        return;
}
```

**체크리스트**:
- [ ] 메시지 추가 (감소 시)
- [ ] 테스트 (확인/취소 동작)

---

### 📍 Phase 3: DieMap 파일 저장 폴더 구조 구축

**소요시간**: 약 2시간
**우선순위**: 🟠 **높음 (3순위)**

#### Task 3.1: DieMap 폴더 구조 설계 및 생성

**목표 폴더 구조**:
```
D:\Suhwoo\SG2000SP\DieMap\
├── (자동 생성) 비어있음 또는 기존 파일들
├── DieMap_v1.dmr
├── DieMap_v2.dmr
├── Prototype_A.dmr
├── Prototype_B.dmr
└── Backup/ (선택적)
    ├── DieMap_v1_20251110.dmr
    └── DieMap_v2_20251110.dmr
```

**파일**: `VwVision_DieMap.cs` - 클래스 멤버 변수 추가

```csharp
// 멤버 변수 추가
private string _dieMapFolderPath = @"D:\Suhwoo\SG2000SP\DieMap";
private string _currentFilePath = "";  // 현재 열려있는 파일 경로
private bool _isModified = false;      // 수정 여부 플래그

// 상수 정의
private const string DIEMAP_FOLDER = @"D:\Suhwoo\SG2000SP\DieMap";
private const string FILE_EXTENSION = ".dmr";
private const string FILE_FILTER = "DieMap Recipe (*.dmr)|*.dmr|All Files (*.*)|*.*";
```

**체크리스트**:
- [ ] 멤버 변수 추가
- [ ] 상수 정의 추가
- [ ] 폴더 경로 하드코딩 확인 (나중에 설정화 검토)

---

#### Task 3.2: DieMap 폴더 자동 생성 기능

**파일**: `VwVision_DieMap.cs` - `InitializeDieMapSystem()`

**기능**:
```csharp
private void EnsureDieMapFolderExists()
{
    try
    {
        if (!Directory.Exists(_dieMapFolderPath))
        {
            Directory.CreateDirectory(_dieMapFolderPath);
            MessageBox.Show(
                $"DieMap 폴더 생성 완료:\n{_dieMapFolderPath}",
                "폴더 생성",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show(
            $"폴더 생성 실패:\n{ex.Message}",
            "오류",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
```

**호출 위치**: `UserControl_Load()` 또는 생성자

**체크리스트**:
- [ ] 폴더 생성 함수 작성
- [ ] 예외 처리 추가
- [ ] 초기화 시점 결정 및 호출

---

#### Task 3.3: 저장 방식 변경 (SaveFileDialog → 직접 경로)

**파일**: `VwVision_DieMap.cs` - `Btn_SaveMap_Click()`

**기존 방식** (매번 SaveFileDialog 표시):
```csharp
SaveFileDialog saveDialog = new SaveFileDialog
{
    Filter = "DieMap Recipe (*.dmr)|*.dmr",
    InitialDirectory = _dieMapFolderPath  // 이전 폴더에서 시작
};

if (saveDialog.ShowDialog() == DialogResult.OK)
{
    // 저장
}
```

**개선 방안**:
- **New 파일**: SaveFileDialog 표시 → 폴더 내에서 파일명만 입력
- **기존 파일**: 확인 없이 현재 경로에 바로 저장
- **SaveAs**: SaveFileDialog 표시

**체크리스트**:
- [ ] 저장 방식 구조 설계
- [ ] SaveFileDialog 초기 디렉토리 설정
- [ ] _currentFilePath 유지 로직

---

### 📍 Phase 4: New, Open, SaveAs 기능 구현

**소요시간**: 약 2.5시간
**우선순위**: 🟠 **높음 (3순위)**

#### Task 4.1: New 기능 구현

**파일**: `VwVision_DieMap.cs` - 새 메서드 `Btn_NewMap_Click()`

**기능**:
```csharp
private void Btn_NewMap_Click(object sender, EventArgs e)
{
    // 1. 현재 파일 수정 여부 확인
    if (_isModified)
    {
        DialogResult result = MessageBox.Show(
            "저장되지 않은 변경사항이 있습니다.\n저장하시겠습니까?",
            "저장 확인",
            MessageBoxButtons.YesNoCancel,
            MessageBoxIcon.Question);

        if (result == DialogResult.Yes)
            Btn_SaveMap_Click(null, null);
        else if (result == DialogResult.Cancel)
            return;
    }

    // 2. 새 파일명 입력 받기
    string fileName = PromptForFileName("새 DieMap 파일명 입력");
    if (string.IsNullOrWhiteSpace(fileName))
        return;

    // 3. 메모리 초기화
    _dieGroups.Clear();
    _selectedGroupIndex = -1;
    _currentRecipe = new DieMapRecipe { Name = fileName };
    _currentFilePath = Path.Combine(_dieMapFolderPath, fileName + ".dmr");
    _isModified = false;

    // 4. UI 초기화
    RefreshGroupListBox();
    UpdateDieLayoutGrid(null);
    UpdateGroupSettingsGrid();
    panel_DieMap.Invalidate();

    // 5. 타이틀 업데이트
    UpdateWindowTitle(fileName);
}

private string PromptForFileName(string prompt)
{
    // InputBox 또는 간단한 Dialog 표시
    // 예: "New DieMap", "v1", "Prototype_A" 등
}

private void UpdateWindowTitle(string fileName)
{
    // 부모 Form의 타이틀 업데이트
    // 예: "DieMap Editor - Prototype_A.dmr"
}
```

**체크리스트**:
- [ ] Btn_NewMap_Click 메서드 작성
- [ ] PromptForFileName 구현 (또는 간단한 InputBox)
- [ ] UpdateWindowTitle 메서드 작성
- [ ] 테스트 (New → 메모리 초기화 확인)

---

#### Task 4.2: Open 기능 개선 (파일 목록 UI 통합)

**파일**: `VwVision_DieMap.cs` - `Btn_LoadMap_Click()` 개선

**기능**:
```csharp
private void Btn_LoadMap_Click(object sender, EventArgs e)
{
    // 1. DieMap 폴더의 모든 *.dmr 파일 검색
    string[] files = Directory.GetFiles(_dieMapFolderPath, "*.dmr");

    if (files.Length == 0)
    {
        MessageBox.Show(
            $"DieMap 폴더에 저장된 파일이 없습니다.\n\n" +
            $"경로: {_dieMapFolderPath}",
            "파일 없음",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
        return;
    }

    // 2. 파일 목록 UI에 표시 (별도 Dialog 또는 ListBox)
    string selectedFile = ShowFileListDialog(files);
    if (string.IsNullOrEmpty(selectedFile))
        return;  // 취소

    // 3. 저장되지 않은 변경사항 확인
    if (_isModified)
    {
        DialogResult result = MessageBox.Show(
            "저장되지 않은 변경사항이 있습니다.\n저장하시겠습니까?",
            "저장 확인",
            MessageBoxButtons.YesNoCancel,
            MessageBoxIcon.Question);

        if (result == DialogResult.Yes)
            Btn_SaveMap_Click(null, null);
        else if (result == DialogResult.Cancel)
            return;
    }

    // 4. 파일 로드
    LoadDieMapFile(selectedFile);
}

private string ShowFileListDialog(string[] files)
{
    // 방법 1: 간단한 ListBox Dialog 창
    // 방법 2: OpenFileDialog 사용 (폴더로 미리 설정)
}

private void LoadDieMapFile(string filePath)
{
    try
    {
        string json = File.ReadAllText(filePath);
        var recipe = DeserializeFromJson(json);

        _dieGroups.Clear();
        foreach (var group in recipe.Groups)
        {
            _dieGroups.Add(group);
        }

        _currentRecipe = recipe;
        _currentFilePath = filePath;
        _isModified = false;
        _selectedGroupIndex = -1;

        RefreshGroupListBox();
        UpdateDieLayoutGrid(null);
        UpdateGroupSettingsGrid();
        panel_DieMap.Invalidate();
        UpdateWindowTitle(Path.GetFileNameWithoutExtension(filePath));

        MessageBox.Show(
            $"파일 로드 완료!\n\n" +
            $"파일: {Path.GetFileName(filePath)}",
            "로드 성공",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }
    catch (Exception ex)
    {
        MessageBox.Show(
            $"파일 로드 실패:\n{ex.Message}",
            "오류",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
```

**체크리스트**:
- [ ] 폴더 내 모든 *.dmr 파일 검색
- [ ] 파일 목록 Dialog 구현
- [ ] LoadDieMapFile 메서드 작성
- [ ] 예외 처리 추가
- [ ] 테스트 (파일 로드 성공/실패)

---

#### Task 4.3: SaveAs 기능 구현

**파일**: `VwVision_DieMap.cs` - 새 메서드 `Btn_SaveAsMap_Click()`

**기능**:
```csharp
private void Btn_SaveAsMap_Click(object sender, EventArgs e)
{
    string newFileName = PromptForFileName("새 파일명 입력");
    if (string.IsNullOrWhiteSpace(newFileName))
        return;

    string newFilePath = Path.Combine(
        _dieMapFolderPath,
        newFileName.EndsWith(".dmr") ? newFileName : newFileName + ".dmr");

    // 파일 중복 확인
    if (File.Exists(newFilePath))
    {
        DialogResult result = MessageBox.Show(
            $"'{Path.GetFileName(newFilePath)}' 파일이 이미 존재합니다.\n" +
            "덮어쓰시겠습니까?",
            "파일 존재",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result != DialogResult.Yes)
            return;
    }

    // 저장
    _currentFilePath = newFilePath;
    SaveCurrentMap();

    // UI 업데이트
    UpdateWindowTitle(newFileName);
    _isModified = false;
}

private void SaveCurrentMap()
{
    try
    {
        _currentRecipe.Name = Path.GetFileNameWithoutExtension(_currentFilePath);
        _currentRecipe.CreatedDate = DateTime.Now;

        // 메모리 → Recipe 복사 (기존 로직 사용)
        _currentRecipe.Groups.Clear();
        foreach (var group in _dieGroups)
        {
            // 기존 복사 로직...
        }

        string json = SerializeToJson(_currentRecipe);
        File.WriteAllText(_currentFilePath, json, Encoding.UTF8);

        MessageBox.Show(
            $"저장 완료!\n\n" +
            $"파일: {Path.GetFileName(_currentFilePath)}",
            "저장 성공",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }
    catch (Exception ex)
    {
        MessageBox.Show(
            $"저장 실패:\n{ex.Message}",
            "오류",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
```

**체크리스트**:
- [ ] Btn_SaveAsMap_Click 메서드 작성
- [ ] SaveCurrentMap 메서드 추출
- [ ] 파일 중복 확인 로직
- [ ] 테스트 (SaveAs → 새 파일 생성 확인)

---

### 📍 Phase 5: 파일 목록 UI 통합 (ListBox)

**소요시간**: 약 1.5시간
**우선순위**: 🟡 **중간 (4순위)**

#### Task 5.1: Designer에 파일 목록 ListBox 추가

**파일**: `VwVision_DieMap.Designer.cs`

**추가할 컨트롤**:
```csharp
// GroupBox: File Management
groupBox_FileManagement = new GroupBox();
listBox_DieMapFiles = new ListBox();
btn_OpenFile = new Button();
btn_DeleteFile = new Button();
btn_RefreshList = new Button();

// 속성 설정
listBox_DieMapFiles.Name = "listBox_DieMapFiles";
listBox_DieMapFiles.SelectionMode = SelectionMode.One;
listBox_DieMapFiles.DoubleClick += ListBox_DieMapFiles_DoubleClick;

btn_OpenFile.Text = "Open";
btn_OpenFile.Click += Btn_OpenFile_Click;

btn_DeleteFile.Text = "Delete";
btn_DeleteFile.Click += Btn_DeleteFile_Click;

btn_RefreshList.Text = "Refresh";
btn_RefreshList.Click += Btn_RefreshList_Click;
```

**레이아웃**:
```
┌─────────────────────────────────────┐
│ File Management                     │
├─────────────────────────────────────┤
│ Available DieMap Files:             │
│ ┌─────────────────────────────────┐ │
│ │ DieMap_v1.dmr                   │ │
│ │ DieMap_v2.dmr                   │ │
│ │ Prototype_A.dmr                 │ │
│ │ Prototype_B.dmr                 │ │
│ │                                 │ │
│ └─────────────────────────────────┘ │
│ [Open] [Delete] [Refresh]           │
└─────────────────────────────────────┘
```

**체크리스트**:
- [ ] ListBox 추가
- [ ] 버튼 추가 (Open, Delete, Refresh)
- [ ] 레이아웃 배치
- [ ] 초기 파일 목록 로드

---

#### Task 5.2: 파일 목록 이벤트 핸들러 구현

**파일**: `VwVision_DieMap.cs`

**메서드들**:

```csharp
// 1. ListBox 더블클릭 → 파일 열기
private void ListBox_DieMapFiles_DoubleClick(object sender, EventArgs e)
{
    if (listBox_DieMapFiles.SelectedIndex < 0)
        return;

    string selectedFile = Path.Combine(
        _dieMapFolderPath,
        listBox_DieMapFiles.SelectedItem.ToString());

    LoadDieMapFile(selectedFile);
}

// 2. Open 버튼 클릭
private void Btn_OpenFile_Click(object sender, EventArgs e)
{
    if (listBox_DieMapFiles.SelectedIndex < 0)
    {
        MessageBox.Show(
            "열 파일을 선택하세요.",
            "파일 선택",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
        return;
    }

    ListBox_DieMapFiles_DoubleClick(null, null);
}

// 3. Delete 버튼 클릭
private void Btn_DeleteFile_Click(object sender, EventArgs e)
{
    if (listBox_DieMapFiles.SelectedIndex < 0)
    {
        MessageBox.Show(
            "삭제할 파일을 선택하세요.",
            "파일 선택",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
        return;
    }

    string fileName = listBox_DieMapFiles.SelectedItem.ToString();
    string filePath = Path.Combine(_dieMapFolderPath, fileName);

    DialogResult result = MessageBox.Show(
        $"'{fileName}' 파일을 삭제하시겠습니까?\n\n" +
        "(이 작업은 되돌릴 수 없습니다.)",
        "파일 삭제 확인",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

    if (result == DialogResult.Yes)
    {
        try
        {
            File.Delete(filePath);
            RefreshFileList();
            MessageBox.Show(
                $"'{fileName}' 파일이 삭제되었습니다.",
                "삭제 완료",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"파일 삭제 실패:\n{ex.Message}",
                "오류",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}

// 4. Refresh 버튼 클릭
private void Btn_RefreshList_Click(object sender, EventArgs e)
{
    RefreshFileList();
    MessageBox.Show(
        "파일 목록을 새로고침했습니다.",
        "새로고침",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information);
}

// 5. 파일 목록 새로고침
private void RefreshFileList()
{
    listBox_DieMapFiles.Items.Clear();

    try
    {
        if (Directory.Exists(_dieMapFolderPath))
        {
            string[] files = Directory.GetFiles(
                _dieMapFolderPath,
                "*.dmr");

            foreach (string file in files)
            {
                listBox_DieMapFiles.Items.Add(
                    Path.GetFileName(file));
            }
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show(
            $"파일 목록 로드 실패:\n{ex.Message}",
            "오류",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
```

**체크리스트**:
- [ ] 이벤트 핸들러 메서드 작성
- [ ] RefreshFileList 메서드 작성
- [ ] 테스트 (파일 열기, 삭제, 새로고침)

---

### 📍 Phase 6: _isModified 플래그 관리

**소요시간**: 약 1시간
**우선순위**: 🟡 **중간 (5순위)**

#### Task 6.1: 수정 플래그 적용

**파일**: `VwVision_DieMap.cs`

**수정이 발생하는 위치**:
1. Grid 셀 값 변경
2. Group 추가/삭제
3. Die Count 변경
4. Replication 설정 변경
5. 그룹 설정 변경 (DistX, DistY, OffsetX, OffsetY)

**코드 예시**:

```csharp
// CellValueChanged 이벤트에 추가
private void Dgv_DieLayout_CellValueChanged(object sender, DataGridViewCellEventArgs e)
{
    // 기존 로직...

    _isModified = true;  // ← 추가
    panel_DieMap.Invalidate();
}

// Btn_UpdateDieCount_Click에 추가
private void Btn_UpdateDieCount_Click(object sender, EventArgs e)
{
    // 기존 로직...

    _isModified = true;  // ← 추가
    panel_DieMap.Invalidate();
}

// SaveCurrentMap 완료 후
private void SaveCurrentMap()
{
    // 저장 로직...

    _isModified = false;  // ← 추가
}
```

**체크리스트**:
- [ ] _isModified = true 추가 (모든 수정 위치)
- [ ] _isModified = false 추가 (저장 완료 후)
- [ ] _isModified = false 추가 (새 파일/파일 로드)
- [ ] 테스트 (수정 여부 정확히 감지)

---

### 📍 Phase 7: 통합 테스트 및 버그 수정

**소요시간**: 약 2시간
**우선순위**: 🔴 **필수 (6순위)**

#### Task 7.1: 단위 테스트

**테스트 케이스**:

| TC | 기능 | 입력 | 예상 결과 | 상태 |
|----|------|------|---------|------|
| TC-7.1 | New 파일 | 파일명 "Test1" | DieMap 초기화, 경로 설정 | ⬜ |
| TC-7.2 | New 파일 (저장 확인) | 기존 파일 수정 후 New | 저장 여부 묻기 | ⬜ |
| TC-7.3 | Open 파일 | 목록에서 파일 선택 | 파일 로드, UI 업데이트 | ⬜ |
| TC-7.4 | Save | DieMap 수정 후 Save | 현재 경로에 저장 | ⬜ |
| TC-7.5 | SaveAs | 새 파일명 입력 | 새 파일로 저장, 경로 변경 | ⬜ |
| TC-7.6 | Delete | 파일 목록 선택 후 Delete | 파일 삭제, 목록 업데이트 | ⬜ |
| TC-7.7 | DieCount 증가 | 2→4 | 기존값 유지, 새 행 추가 | ⬜ |
| TC-7.8 | DieCount 감소 | 4→2 | 경고 표시, 기존값 유지 | ⬜ |
| TC-7.9 | Replication 감소 | Rows:2,Cols:2 → Rows:1,Cols:1 | 경고 표시 | ⬜ |

---

#### Task 7.2: 통합 테스트 시나리오

**Scenario 1: 전체 워크플로우**
```
1. New → "Project_A" 생성
2. Group 추가 → "Group1"
3. Die 3개 추가: 위치/크기 입력
4. Replication 2×2 설정
5. Save → "Project_A.dmr" 저장
6. New → "Project_B" 생성
7. Group 추가 → "Group2"
8. Open → "Project_A.dmr" 로드
9. 기존 데이터 확인
10. SaveAs → "Project_A_v2.dmr" 저장
```

**기대 결과**:
- ✅ Project_A, Project_B, Project_A_v2 파일 생성
- ✅ Project_A 로드 시 원본 데이터 복구
- ✅ 모든 데이터 무결성 유지

**Scenario 2: 데이터 손실 방지**
```
1. New → "Test" 생성
2. Die 0: Pos(5,10), Size(3,2.5) 입력
3. Die 1: Pos(10,10), Size(3,2.5) 입력
4. DieCount 2→4 변경
5. Die 2: Pos(15,10), Size(3,2.5) 입력
6. DieCount 4→2 변경 → 경고 표시
7. 확인 → Die 0,1만 남음
```

**기대 결과**:
- ✅ DieCount 증가 시 기존값 보존
- ✅ 감소 시 경고 메시지 표시
- ✅ 최종 데이터 정확함

---

#### Task 7.3: 버그 수정 및 성능 최적화

**일반적인 버그 항목**:
- [ ] 파일 경로 구분자 (\ vs /) 통일
- [ ] 파일 인코딩 UTF-8 확인
- [ ] 메모리 누수 없음 확인
- [ ] 스택 오버플로우 없음
- [ ] JSON 파싱 오류 처리

**성능 최적화**:
- [ ] 대용량 파일 로드 시간 측정 (< 1초)
- [ ] UI 응답성 확인
- [ ] 렌더링 성능 (FPS 확인)

**체크리스트**:
- [ ] 모든 TC 통과
- [ ] 2개 Scenario 완료
- [ ] 버그 수정
- [ ] 성능 확인

---

### 📍 Phase 8: 최종 문서 작성 및 검수

**소요시간**: 약 1.5시간
**우선순위**: 🟡 **중간 (7순위)**

#### Task 8.1: 사용자 가이드 작성

**작성할 문서**:
- `DieMap_User_Guide.md` - 사용자 가이드
  - New, Open, Save, SaveAs 사용법
  - 데이터 입력 가이드
  - 주의사항

#### Task 8.2: 개발자 가이드 업데이트

**업데이트**:
- 현재 `DieMap_Layout_Implementation_Plan.md` 업데이트
- 새 메서드 추가 내역
- 데이터 구조 변경사항

#### Task 8.3: 코드 검수 및 주석 추가

**검수 항목**:
- [ ] 모든 메서드에 XML 주석
- [ ] 복잡한 로직에 인라인 주석
- [ ] 상수 정의 확인
- [ ] 코딩 스타일 통일

---

## 3. 작업 일정 및 예상 시간

### Phase별 소요 시간 요약

| Phase | 작업 | 예상시간 | 우선순위 | 상태 |
|-------|------|---------|---------|------|
| **Phase 1** | 데이터 보존 기능 | 1.5h | 🔴 필수 | ⬜ |
| **Phase 2** | 경고 메시지 추가 | 1.0h | 🟠 높음 | ⬜ |
| **Phase 3** | 폴더 구조 & 저장 방식 | 2.0h | 🟠 높음 | ⬜ |
| **Phase 4** | New, Open, SaveAs | 2.5h | 🟠 높음 | ⬜ |
| **Phase 5** | 파일 목록 UI | 1.5h | 🟡 중간 | ⬜ |
| **Phase 6** | _isModified 플래그 | 1.0h | 🟡 중간 | ⬜ |
| **Phase 7** | 통합 테스트 | 2.0h | 🔴 필수 | ⬜ |
| **Phase 8** | 문서 & 검수 | 1.5h | 🟡 중간 | ⬜ |
| **합계** | | **13.0 시간** | | ⬜ |

### 추천 일정

```
Day 1 (약 5시간):
  - Phase 1 (1.5h) + Phase 2 (1.0h) + Phase 3 (2.5h) = 5.0h

Day 2 (약 4시간):
  - Phase 4 (2.5h) + Phase 5 (1.5h) = 4.0h

Day 3 (약 4시간):
  - Phase 6 (1.0h) + Phase 7 (2.0h) + Phase 8 (1.0h) = 4.0h
```

---

## 4. 핵심 데이터 구조 정리

### 4.1 추가/변경될 멤버 변수

```csharp
// 파일 관리 관련
private string _dieMapFolderPath = @"D:\Suhwoo\SG2000SP\DieMap";
private string _currentFilePath = "";           // 현재 열려있는 파일 경로
private bool _isModified = false;               // 수정 여부 플래그

// 상수
private const string DIEMAP_FOLDER = @"D:\Suhwoo\SG2000SP\DieMap";
private const string FILE_EXTENSION = ".dmr";
private const string FILE_FILTER = "DieMap Recipe (*.dmr)|*.dmr|All Files (*.*)|*.*";
```

### 4.2 추가/변경될 메서드

**New/Open/Save**:
- `Btn_NewMap_Click()` - 새 파일 생성
- `Btn_LoadMap_Click()` - 개선된 파일 열기
- `Btn_SaveAsMap_Click()` - 다른 이름으로 저장
- `SaveCurrentMap()` - 공통 저장 로직
- `LoadDieMapFile()` - 공통 로드 로직
- `EnsureDieMapFolderExists()` - 폴더 자동 생성

**파일 목록 관리**:
- `RefreshFileList()` - ListBox 업데이트
- `ListBox_DieMapFiles_DoubleClick()` - 더블클릭 열기
- `Btn_OpenFile_Click()` - Open 버튼
- `Btn_DeleteFile_Click()` - Delete 버튼
- `Btn_RefreshList_Click()` - Refresh 버튼

**유틸**:
- `PromptForFileName()` - 파일명 입력 대화
- `UpdateWindowTitle()` - 타이틀 업데이트

### 4.3 변경될 메서드

**데이터 보존**:
- `Btn_UpdateDieCount_Click()` - Clear() 제거, 증감 방식으로 변경
- `UpdateGroupSettingsGrid()` - 감소 시 경고 추가

**플래그 관리**:
- `Dgv_DieLayout_CellValueChanged()` - `_isModified = true` 추가
- `Btn_UpdateDieCount_Click()` - `_isModified = true` 추가
- `SaveCurrentMap()` - `_isModified = false` 추가

---

## 5. 주의사항 및 고려사항

### 5.1 경로 관리

**문제점**: 경로가 하드코딩되어 있음
```csharp
private const string DIEMAP_FOLDER = @"D:\Suhwoo\SG2000SP\DieMap";
```

**향후 개선 사항** (나중에 검토):
- 설정 파일에서 경로 읽기
- 사용자가 경로 변경 가능하게 구성

### 5.2 파일 인코딩

**확인 사항**:
- JSON 저장/로드 시 UTF-8 인코딩 사용
```csharp
File.WriteAllText(path, json, Encoding.UTF8);
File.ReadAllText(path, Encoding.UTF8);
```

### 5.3 동시성 (Concurrency)

**고려사항**:
- 프로그램 실행 중에 외부에서 파일 수정
- → RefreshFileList() 호출 권장

### 5.4 백업 기능 (향후)

**제안** (이번 작업 제외):
- Save 전에 자동 백업 생성
- Backup 폴더에 타임스탐프 추가

---

## 6. 체크리스트 (최종 검수)

### 코드 품질
- [ ] 모든 메서드에 XML 주석 추가
- [ ] 복잡한 로직에 인라인 주석 추가
- [ ] 예외 처리 (try-catch) 추가
- [ ] 유효성 검사 (null check, range check) 추가
- [ ] 메모리 누수 없음 (리소스 정리)

### 기능 완성
- [ ] New 기능 정상 작동
- [ ] Open 기능 정상 작동
- [ ] Save 기능 정상 작동
- [ ] SaveAs 기능 정상 작동
- [ ] Delete 기능 정상 작동
- [ ] Refresh 기능 정상 작동

### UI 통합
- [ ] 버튼 배치 정확함
- [ ] 메시지 박스 텍스트 명확함
- [ ] 오류 메시지 구체적임
- [ ] 성공 메시지 명확함

### 데이터 무결성
- [ ] DieCount 증가 시 기존값 보존
- [ ] DieCount 감소 시 경고 표시
- [ ] JSON 직렬화/역직렬화 정상
- [ ] 파일 로드 후 데이터 일치

### 문서화
- [ ] 사용자 가이드 작성
- [ ] 개발자 가이드 업데이트
- [ ] 변경 이력 기록
- [ ] 주의사항 명시

---

## 7. 참고 자료

### 관련 파일
- `VwVision_DieMap.cs` - 메인 파일 (1682줄)
- `DieMap_Layout_Implementation_Plan.md` - 기존 계획서
- `D:\Suhwoo\SG2000SP\DieMap\` - 저장 폴더 (생성 예정)

### 외부 API
- `System.IO.File` - 파일 읽기/쓰기
- `System.IO.Directory` - 폴더 관리
- `System.Windows.Forms.MessageBox` - 메시지 표시
- `System.Windows.Forms.ListBox` - 파일 목록

---

## 8. 최종 목표

**완성 후 사용자 경험**:

```
1. 프로그램 시작
   ↓
2. "New" 버튼 클릭 → "MyProject" 파일 생성
   ↓
3. Die Layout 입력 (3개 Die, Replication 2×2 설정)
   ↓
4. "Save" 버튼 클릭 → D:\Suhwoo\SG2000SP\DieMap\MyProject.dmr 저장
   ↓
5. "Refresh" 버튼 클릭 → 파일 목록에 "MyProject.dmr" 표시
   ↓
6. "New" 버튼 클릭 → "AnotherProject" 생성
   ↓
7. "Open" 버튼 클릭 → 파일 목록에서 "MyProject.dmr" 선택 → 로드
   ↓
8. 기존 데이터 (3개 Die, 2×2 Replication) 복구됨 ✅
   ↓
9. 약간 수정 후 "SaveAs" → "MyProject_v2.dmr" 저장
   ↓
10. 파일 목록에 "MyProject.dmr", "MyProject_v2.dmr" 모두 표시 ✅
```

---

**문서 작성일**: 2025-11-11
**마지막 수정**: -
**상태**: 📍 **작업 시작 준비 완료**
