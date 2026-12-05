# 주문 수명주기

규칙서 BR-040~BR-046을 옮긴 명세(`tests/OrderFlow.Tests/Specs/LifecycleSpec.cs`)에서 `Mermaid()`로 그린 상태도입니다. `LifecycleSpecTests.Lifecycle_document_shows_the_current_state_graph`가 이 그림과 명세를 대조합니다. 명세를 바꾸면 그 테스트가 출력에 찍은 그림으로 이 블록을 바꿉니다.

```mermaid
flowchart LR
  classDef initial stroke:#495057,stroke-width:2px,stroke-dasharray: 3 3;
  classDef terminal stroke:#0b7285,stroke-width:4px;
  classDef deadlock stroke:#c92a2a,stroke-width:4px;
  classDef truncated stroke:#f08c00,stroke-width:4px,stroke-dasharray: 5 5;
  classDef note stroke:#868e96,stroke-dasharray: 3 3;
  start((start));
  start --> n0;
  class start initial;
  n0 -->|"RequestPayment"| n1;
  n0 -->|"Cancel"| n2;
  n0["Created"];
  n1 -->|"CompletePayment(True)"| n3;
  n1 -->|"CompletePayment(False)"| n4;
  n1["PaymentPending"];
  n2["Cancelled"];
  class n2 terminal;
  n3 -->|"Ship"| n5;
  n3 -->|"Cancel"| n6;
  n3["Paid"];
  n4 -->|"Cancel"| n2;
  n4["PaymentFailed"];
  n5 -->|"Complete"| n7;
  n5["Shipped"];
  n6 -->|"Refund"| n8;
  n6["Cancelled (paid)"];
  n7["Completed"];
  class n7 terminal;
  n8["Refunded"];
  class n8 terminal;
  info["states: 9<br/>transitions: 9<br/>depth: 4<br/>terminal: 3<br/>deadlock: 0"];
  class info note;
  subgraph legend["Legend"]
    legendTerminal["terminal"];
    legendDeadlock["deadlock"];
    legendTruncated["truncated"];
  end
  class legendTerminal terminal;
  class legendDeadlock deadlock;
  class legendTruncated truncated;
```
