# Tech-Cosmos Core

> **版本**: 1.0.0 | **程序集**: `TechCosmos.Core.Runtime` | **Unity**: 2022.3+

---

## 1. 概述

`Tech-Cosmos.Framework.Core` 是 **Tech-Cosmos 生态唯一允许被多包共享的基础层**。

它不包含任何 gameplay 逻辑，也不引用 Input、Skill、Combat 等系统。  
仅提供跨框架契约层通用的 **无引擎依赖** 原语。

### 设计原则

| 原则 | 说明 |
|------|------|
| 无业务 | 只有数据类型，没有 Hub/Manager |
| 无引擎 | `noEngineReferences: true` |
| 无横向依赖 | 不引用其它 Tech-Cosmos 包 |

---

## 2. 类型一览

| 类型 | 用途 |
|------|------|
| `Float3` | 引擎无关三维向量，项目层与 `Vector3` 互转 |
| `EntityHandle` |  opaque 实体 ID，框架不解析含义 |
| `Blackboard` | 键值扩展参数，Adapter 写入/读取 |
| `OperationStatus` | Success / Failed / Cancelled / Pending |
| `OperationResult` | 通用操作结果包装 |

---

## 3. 使用示例

```csharp
using TechCosmos.Core.Runtime;

var handle = new EntityHandle(42, generation: 1);
var pos = new Float3(1f, 0f, 3f);

var board = new Blackboard();
board.Set("slot", 0);
board.Set("aimDir", pos);

if (board.TryGet<int>("slot", out var slot))
    Debug.Log(slot);
```

### Unity 互转（项目 Adapter 中）

```csharp
static Float3 ToFloat3(Vector3 v) => new Float3(v.x, v.y, v.z);
static Vector3 ToVector3(Float3 v) => new Vector3(v.x, v.y, v.z);
```

---

## 4. 依赖关系

```
Core ← InputSystem
Core ← TargetingSystem
Core ← EventBus
Core ← CombatSystem

SkillSystem（独立，不依赖 Core，保持现有 SkillBlackboard）
```

SkillSystem 与 Core 的 `Blackboard`  intentionally 分离，避免改动已有技能包。  
项目 Adapter 负责在 `Blackboard` ↔ `SkillBlackboard` 间映射。

---

## 5. 程序集引用

在 asmdef 中添加：

```json
"references": [ "TechCosmos.Core.Runtime" ]
```

---

## 6. 常见问题

### Q: 为什么 SkillSystem 不用 Core？

SkillSystem 在 Core 之前已稳定发布，保持零依赖便于单独接入旧项目。

### Q: 能否跳过 Core 只用 InputSystem？

InputSystem 的 package.json 依赖 Core；Core 极轻量，建议保留。

---

**Tech-Cosmos Core** — 共享原语，零业务，零耦合。
