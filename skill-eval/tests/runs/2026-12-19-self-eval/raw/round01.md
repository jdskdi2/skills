## 의도 (Intent)
- 등급 할인 적용 의도와 달리 할인율이 실제 계산에서 1/100로 줄어듦
- 할인 후 금액을 클라이언트에 보여주려는 의도와 달리 서버와 클라이언트 필드명이 서로 다름

## 구조 (Structure)
- 규칙 준수: 규칙 ID 없음. DTO와 클라이언트 동기화, 입력 검증, 새 계산 분기 테스트 규칙 위반 있음
- 오래된 규칙 질문: 없음
- 구조 관련 의견: 없음

## 지적 항목
| 심각도 | 위치 | 문제 | 실패 시나리오 | 수정 |
|---|---|---|---|---|
| 🔴 Blocker | `src/Checkout/DiscountService.cs:41` | 분수 할인율에 다시 100으로 나눔 | gold 10% 할인이 0.1%만 적용됨 | `/ 100m` 제거 필요 |
| 🔴 Blocker | `client/src/checkout.ts:3` | 서버 `discountedTotalCents`와 필드명 불일치 | 할인 후 금액이 `undefined`가 되어 요약에 NaN 표시됨 | `discountedTotalCents`로 변경 필요 |
| 🟠 Warning | `src/Checkout/DiscountService.cs:43` | 반올림 대신 버림 사용 | 할인 후 금액이 1센트 적게 계산됨 | `MidpointRounding.AwayFromZero` 반올림 필요 |
| 🟠 Warning | `src/Checkout/DiscountService.cs:15` | `discountRate` 범위 검증 없음 | 음수나 1 초과 할인율에서 총액 증가 또는 음수 됨 | 0 이상 1 이하 검증 필요 |
| 🟠 Warning | `tests/DiscountServiceTests.cs:13` | 0이 아닌 할인 계산 테스트 없음 | 잘못된 할인율과 버림이 테스트를 통과함 | 비영 할인·반올림 테스트 추가 필요 |
