# ME:Room — 3D Point-and-Click Escape Room

> Unity URP 기반 1인칭 포인트앤클릭 방탈출 게임.  
> 5인 팀 프로젝트 (1개월). 공통 시스템 설계 및 핵심 게임플레이 시스템 구현 담당.

---

## Preview

<img width="40%" alt="MysteryRoom 4_30_2026 2_31_39 PM" src="https://github.com/user-attachments/assets/fdabad14-8ecd-4169-b922-226ae1a22ec9" />
<img width="40%" alt="MysteryRoom 4_30_2026 2_34_59 PM" src="https://github.com/user-attachments/assets/f5bfe312-6b24-40e1-812d-082c31f07535" />

---

## Gameplay

- **장르**: 3D 포인트앤클릭 방탈출
- **배경**: 원룸 공간
- **구성**: 12개 퍼즐을 단계적으로 해결하며 3가지 비밀번호를 수집
- **엔딩**: 비밀번호 3개를 모두 입력하면 현관문이 열리며 엔딩 씬 진행

---

## What I Built

### 1. InteractableObject — 공통 상호작용 베이스 클래스 설계

모든 상호작용 오브젝트의 공통 구조를 통일하기 위해 `InteractableObject` 부모 클래스를 설계했다.

```
InteractableObject
├── GUID
├── List<ConditionActionBundle>   // Condition 에셋 + Action 에셋 쌍
└── Interact()                    // 조건 검사 → 액션 실행
```

- **Condition / Action을 ScriptableObject 에셋으로 분리** — 코드 수정 없이 인스펙터에서 조건과 액션을 바꿔끼우는 것만으로 새로운 퍼즐 동작을 정의할 수 있도록 설계
- 팀원들이 각자 퍼즐을 제작할 때 이 클래스를 상속받아 필요한 기능만 추가하는 방식으로 작업 분리
- 확장에 열려 있고 기존 로직 수정 없이 퍼즐 추가 가능한 구조 (OCP)

---

### 2. InputManager — 입력 처리 단일화

Unity Input System 기반으로 마우스 클릭 이벤트를 `InputManager` 한 곳에서 수신한다.  
클릭 발생 시 마우스 포인터 위치에서 Ray를 발사해 레이어 마스크에 걸리는 오브젝트의 `Interact()`를 호출한다.

```
Mouse Click Event
    └── InputManager.OnClick()
            └── Physics.Raycast() → hit.collider
                    └── InteractableObject.Interact()
```

- 입력 진입점을 단일화하여 오브젝트별 입력 분기 제거
- 새로운 상호작용 오브젝트 추가 시 InputManager 수정 불필요

---

### 3. Inventory System — 데이터/UI 분리 설계

아이템 데이터와 UI를 분리하고 `ItemManager`가 양쪽을 모두 관리하는 구조로 설계했다.

```
ItemManager
├── List<ItemData>    // 실제 아이템 데이터 (ScriptableObject)
├── List<ItemSlotUI>  // UI 슬롯 리스트
├── AddItem() / RemoveItem()   // public API
└── (데이터 변경 시 UI 리프레시)

ItemSlotUI
└── OnClick() → Action<ItemData> → ItemManager
```

- **데이터 변경 → UI 자동 리프레시**: 아이템 데이터 리스트에 변화가 생길 때마다 UI 슬롯 전체를 갱신
- **슬롯 → ItemManager 통신은 직접 참조 대신 `Action` 델리게이트 사용** — 슬롯이 매니저에 직접 의존하지 않도록 결합도 낮춤
- 현재 선택된 아이템 GUID를 외부에서 조회 가능하도록 노출 → InteractableObject의 Condition에서 참조

---

### 4. Save / Load System — GUID 기반 범용 상태 저장

씬/인벤토리를 구분하지 않고 **모든 오브젝트와 아이템의 상태를 GUID 키로 단일 저장소에 기록**하는 구조로 설계했다.

```
Dictionary<GUID, StateData>
    └── JSON 직렬화 → Application.persistentDataPath
```

- 저장 시: 상태가 변화하는 모든 오브젝트가 자신의 GUID를 키로 상태를 저장소에 기록
- 로드 시: 각 오브젝트가 자신의 GUID로 저장소를 조회해 상태를 복원
- 씬 구조나 인벤토리 구조에 종속되지 않아 오브젝트 추가/삭제 시 저장 시스템 수정 불필요

> 팀원들이 퍼즐을 각자 제작하는 구조였기 때문에, 중앙 집중식으로 처리할 수 있는 부분을 사전에 설계하고 공유하는 방식으로 팀 전체의 구현 일관성을 유지했다.

---

## Gameplay Video

🎬 **플레이 영상**: https://youtu.be/IqWNi_LSCuw

---

## Note on Repository

외부 에셋 라이선스 및 용량 문제로 원본 레포는 삭제했다.  
본 레포는 외부 에셋 추가 이전 프로토타입 커밋까지만 포함한다.  
전체 게임 동작은 위 플레이 영상에서 확인 가능하다.

---

### 5. PR 리뷰 프로세스 운영

- PR 템플릿 및 리뷰 기준 직접 수립
- Reviewer 전담 — 포맷 미준수 및 기준 미달 PR에 대해 보완 요구 및 반려 이력 있음
- 업무 분배 및 마일스톤 관리로 1개월 내 게임 완성

---

## Team Structure

| 담당 | 내용 |
|------|------|
| 본인 | 공통 시스템 설계 (InteractableObject, InputManager, Inventory, Save/Load), PR 리뷰, 업무 분배 |
| 팀원 A | 메인 씬 관리, 카메라 전환 (CameraManager) |
| 팀원 B | GameManager, SoundManager, 인트로 씬 |
| 팀원 C | UI 디자인, 엔딩 씬 |
| 팀원 D | UI 다지인, 기획 |
| 전원 | 퍼즐 2~4개씩 개별 구현 |

---

## Tech Stack

- **Engine**: Unity 6000.3.10f1 (URP)
- **Language**: C#
- **UI**: UGUI
- **Data**: ScriptableObject
- **Save**: JSON + Application.persistentDataPath
- **Input**: Unity Input System
- **Version Control**: Git / GitHub (PR 리뷰 기반 협업)
