# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 프로젝트 개요
SG2000SP는 산업용 그라인딩/드레싱 장비 제어용 WinForms 애플리케이션입니다. .NET Framework 4.7.2 기반의 C# 프로젝트로, 복잡한 하드웨어 제어와 실시간 모니터링 기능을 제공합니다.

## 빌드 및 개발 명령어

### Visual Studio를 통한 빌드
```bash
# 솔루션 빌드 (Visual Studio 필요)
devenv SG2000SP.sln /build "Debug|Any CPU"
devenv SG2000SP.sln /build "Release|Any CPU"

# MSBuild를 통한 빌드
msbuild SG2000SP.sln /p:Configuration=Debug /p:Platform="Any CPU"
msbuild SG2000SP.sln /p:Configuration=Release /p:Platform="Any CPU"

# x64 타겟 빌드 (권장)
msbuild SG2000SP.sln /p:Configuration=Debug /p:Platform=x64
msbuild SG2000SP.sln /p:Configuration=Release /p:Platform=x64
```

### 실행
Debug 빌드 출력 경로: `D:\Suhwoo\SG2000SP\Program\SG2000SP.exe`

### 참고사항
- 이 프로젝트는 전통적인 .NET Framework 프로젝트이므로 `dotnet` CLI 명령어 사용 불가
- NuGet 패키지는 Visual Studio의 Package Manager 또는 packages.config를 통해 관리
- 테스트 프레임워크는 별도로 설정되지 않음

## 프로젝트 구조

### 솔루션 아키텍처
```
SG2000SP.sln
├── SW25/                    # 메인 애플리케이션 (출력: SG2000SP.exe)
└── SwLibrary/               # 공유 라이브러리들
    ├── SwComponent/         # 커스텀 UI 컴포넌트
    ├── SwData/             # 데이터베이스/데이터 처리
    ├── SwTools/            # 하드웨어 제어 도구
    └── SwUtil/             # 유틸리티 함수
```

### 주요 디렉토리 (SW25 내)
- `00 Running/`: 런타임 관리자들 (SeqManager, EtcManager, SwitchManager, LampManager)
- `01 GUI/`: 모든 사용자 인터페이스 컴포넌트
- `02 Files/`: 설정 파일 관리 (Recipe, Master, Option 등)
- `03 Tools/`: 하드웨어 제어 래퍼 클래스들
- `04 Sequence/`: 자동화 시퀀스 로직
- `05 Data/`: 데이터 모델 및 상수 정의
- `06 Position/`: 위치 관리 시스템

## 핵심 아키텍처 패턴

### 1. 시퀀스 시스템
- **SeqBase**: 모든 시퀀스의 기본 클래스, 상태머신 패턴 구현
- **SeqManager**: 시퀀스 인스턴스들을 관리, 멀티스레드 실행
- **ESequence enum**: INCONV, INRAIL, PICKER1, STAGE1, STAGE2, PICKER2, DRYER, OUTCONV

### 2. 하드웨어 추상화 (SwTools)
모든 하드웨어는 인터페이스/추상클래스로 추상화되어 Virtual과 실제 구현으로 나뉨:
- **Motion**: IAxisManager, IAxis (Wmx3/Virtual 구현)
- **IO**: IIoManager (Wmx3/Virtual 구현)
- **Laser**: ILaserManager, ILaser (Keyence/Virtual 구현)
- **Probe**: IPrbManager, IProbe (Keyence/Virtual 구현)
- **Spindle**: ISplManager, ISpl (Wmx3/Virtual 구현)

### 3. GUI 시스템
- **ViewManager<T>**: 화면 전환 관리
- **FmMain**: 메인 폼, 싱글톤 패턴
- **UserControl 기반**: 모든 화면은 UserControl로 구현
- **커스텀 컨트롤**: ExButton, ExLabel, ExTextBox 등 (SwComponent)

### 4. 데이터 관리
- **파일 기반**: JSON/XML 직렬화를 통한 설정 저장
- **SQLite DB**: 에러 로그, Pad 이력 관리
- **Paths 클래스**: 모든 파일 경로 중앙 관리

## 중요 개발 가이드라인

### C# 특성 고려사항 (MFC/C++ 개발자용)
1. **메모리 관리**: 가비지 컬렉터 자동 관리, using 구문으로 리소스 해제
2. **이벤트 시스템**: 델리게이트/이벤트 패턴 활용
3. **예외 처리**: try-catch-finally 구문 사용
4. **UI 스레드**: Control.Invoke() 사용하여 크로스 스레드 UI 업데이트
5. **LINQ**: 컬렉션 쿼리를 위한 언어 통합 쿼리 활용

### 하드웨어 의존성 관리
- Virtual 구현체를 통해 하드웨어 없이 개발/테스트 가능
- 실제 하드웨어는 Wmx3 모션컨트롤러, Keyence 레이저/프로브 사용
- IO, Motion, Laser, Probe, Spindle 모두 팩토리 패턴으로 구현체 선택

### 파일 경로 주의사항
- 하드코딩된 기본 경로: `D:\Suhwoo\SG2000SP\`
- Debug 출력: `D:\Suhwoo\SG2000SP\Program\`
- 모든 경로는 `Paths.cs`에서 중앙 관리
- 빌드후 DLL들은 `_dll` 폴더로 이동됨

### 시퀀스 개발
- SeqBase 상속하여 구현
- 상태 상수 사용 (STEP_START=10, STEP_READY=30, STEP_ACTION1=100, ...)
- Function Pointer (_work) 기반 상태머신
- 타임아웃 상수 활용 (TIMEOUT=10초, TIMEOUT_HOME=60초, TIMEOUT_MOVE=30초)

### UI 개발
- ViewManager를 통한 화면 전환
- EView enum으로 화면 식별
- 커스텀 컨트롤(Ex* 시리즈) 적극 활용
- 메시지 시스템(Message 폴더) 통일성 유지

## 주요 외부 의존성
- **EntityFramework 6.4.4**: 데이터베이스 ORM
- **ScottPlot 4.1.74**: 데이터 시각화용 차트
- **System.Drawing.Common**: 이미지/그래픽 처리
- **System.Numerics.Vectors**: 수치 연산

## 디버깅 및 로깅
- **SwUtil.LogManager**: 중앙 로깅 시스템 사용
- **ErrorDB**: SQLite 기반 에러 로깅
- Virtual 구현체 활용하여 하드웨어 없이 디버깅 가능

## 개발시 주의사항
1. **멀티스레딩**: 시퀀스는 별도 스레드, UI 업데이트시 Invoke 필수
2. **하드웨어 초기화 순서**: Motion → IO → Laser → Probe → Spindle
3. **예외 처리**: 모든 하드웨어 통신에 예외 처리 필수
4. **메모리 누수**: IDisposable 객체는 using 구문 또는 명시적 Dispose
5. **설정 파일**: 변경시 백업 생성 권장

이 문서는 SG2000SP 프로젝트의 효율적인 개발을 위한 핵심 정보를 담고 있습니다. 상세 구조는 `docs/프로젝트구조.md`를 참조하세요.