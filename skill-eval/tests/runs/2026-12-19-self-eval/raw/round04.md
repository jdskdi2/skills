## 의도 (Intent)
- 환불 기간을 90일로 늘린다는 설명과 달리 코드에 30일 제한이 남아 있음
- 이번 환불 금액만 처리한다는 설명과 달리 이미 환불한 금액을 빼고 처리함

## 구조 (Structure)
- 규칙 준수: 규칙 ID 없음. "Total refunded for an order must never exceed the order total." 규칙을 동시 요청에서 어김
- 오래된 규칙 질문: 없음
- 구조 관련 의견: 없음

## 지적 항목
| 심각도 | 위치 | 문제 | 실패 시나리오 | 수정 |
|---|---|---|---|---|
| 🔴 Blocker | `src/Payments/RefundService.cs:37` | 환불 기간이 30일로 남아 있음 | 주문 후 31~90일 환불이 모두 거절됨 | 제한을 90일로 변경 필요 |
| 🔴 Blocker | `src/Payments/RefundService.cs:41` | 요청 금액에서 이미 환불한 금액을 뺌 | 두 번째 부분 환불이 줄거나 거절됨 | 요청 금액을 그대로 환불 필요 |
| 🔴 Blocker | `src/Payments/RefundService.cs:40` | 총액 확인과 저장이 원자적이지 않음 | 동시 요청 둘이 주문 총액을 넘어 환불됨 | 잠금이나 원자적 저장 필요 |
| 🟠 Warning | `tests/RefundServiceTests.cs:35` | 두 번째 부분 환불과 31~90일 테스트 없음 | 위 결함이 테스트를 통과해 배포됨 | 두 경우의 테스트 추가 필요 |
